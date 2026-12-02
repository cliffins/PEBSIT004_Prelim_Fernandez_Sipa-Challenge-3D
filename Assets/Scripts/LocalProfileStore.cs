using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

// One device-local profile. Integrity checking is not encryption or server-side anti-cheat.
// Keep this class independent of Unity so failure cases can run in an isolated test directory.
public sealed class LocalProfileStore
{
    public const int MaxNicknameLength = 20;
    public const int MaxScore = 1000000;
    private readonly string directory;
    private readonly string profilePath;
    private readonly string keyPath;
    private byte[] key;
    private bool blocked;

    public string Nickname { get; private set; } = "";
    public int BestScore { get; private set; }
    public bool HasProfile => Nickname.Length > 0;
    public string Notice { get; private set; } = "";
    public string LastStorageError { get; private set; } = "";

    public LocalProfileStore(string directory)
    {
        this.directory = directory;
        profilePath = Path.Combine(directory, "profile.dat");
        keyPath = Path.Combine(directory, "profile.key");
        Load();
    }

    public static bool ValidateNickname(string input, out string normalized, out string error)
    {
        normalized = (input ?? "").Trim();
        if (normalized.Length < 2 || normalized.Length > MaxNicknameLength)
        {
            error = "Use a nickname with 2 to 20 characters.";
            return false;
        }
        foreach (char c in normalized)
        {
            if (!char.IsLetterOrDigit(c) && c != ' ' && c != '-' && c != '_')
            {
                error = "Use letters, numbers, spaces, hyphens or underscores.";
                return false;
            }
        }
        error = "";
        return true;
    }

    public bool SaveNickname(string input, out string error)
    {
        string normalized;
        if (!ValidateNickname(input, out normalized, out error)) return false;
        return Save(normalized, BestScore, false, out error);
    }

    public bool RecordScore(int score, out string error)
    {
        error = "";
        if (score < 0 || score > MaxScore)
        {
            error = "The score is outside the supported range.";
            return false;
        }
        if (blocked) { error = Notice; return false; }
        // Guest play is deliberately not persisted.
        if (!HasProfile || score <= BestScore) return true;
        return Save(Nickname, score, false, out error);
    }

    public bool Reset(out string error)
    {
        // Replace with an empty profile; no backup containing the old nickname is retained.
        return Save("", 0, true, out error);
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(profilePath)) return;
            if (!File.Exists(keyPath) || new FileInfo(keyPath).Length != 32)
                throw new InvalidDataException();
            key = File.ReadAllBytes(keyPath);
            if (new FileInfo(profilePath).Length > 1024) throw new InvalidDataException();
            string[] parts = File.ReadAllText(profilePath, Encoding.UTF8).Split('\n');
            if (parts.Length != 5 || parts[0] != "SIPA1") throw new InvalidDataException();
            string payload = string.Join("\n", parts, 0, 4);
            byte[] signature = Convert.FromBase64String(parts[4]);
            byte[] expected = Sign(payload);
            int difference = signature.Length ^ expected.Length;
            for (int i = 0; i < expected.Length; i++)
                difference |= expected[i] ^ (i < signature.Length ? signature[i] : 0);
            if (difference != 0) throw new InvalidDataException();
            int best;
            if (!int.TryParse(parts[2], System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out best) || best > MaxScore)
                throw new InvalidDataException();
            string name = new UTF8Encoding(false, true).GetString(Convert.FromBase64String(parts[1]));
            string normalized, error;
            if (parts[3] != "local" || (name.Length == 0 ? best != 0 :
                !ValidateNickname(name, out normalized, out error) || normalized != name))
                throw new InvalidDataException();
            Nickname = name;
            BestScore = best;
        }
        catch (Exception ex) when (IsStorageError(ex))
        {
            blocked = true;
            Notice = "Your saved profile could not be read. Play as a guest, or reset it in Player profile.";
        }
    }

    private bool Save(string name, int best, bool reset, out string error)
    {
        error = "";
        if (blocked && !reset) { error = Notice; return false; }
        try
        {
            Directory.CreateDirectory(directory);
            if (key == null)
            {
                if (File.Exists(keyPath) && new FileInfo(keyPath).Length == 32)
                    key = File.ReadAllBytes(keyPath);
                else
                {
                    byte[] newKey = new byte[32];
                    using (var random = RandomNumberGenerator.Create()) random.GetBytes(newKey);
                    WriteAtomically(keyPath, newKey);
                    key = newKey;
                }
            }
            string payload = "SIPA1\n" + Convert.ToBase64String(Encoding.UTF8.GetBytes(name)) + "\n" +
                best.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\nlocal";
            WriteAtomically(profilePath, Encoding.UTF8.GetBytes(payload + "\n" + Convert.ToBase64String(Sign(payload))));
            // Only publish changes to the UI after durable storage succeeds.
            Nickname = name;
            BestScore = best;
            blocked = false;
            Notice = "";
            LastStorageError = "";
            return true;
        }
        catch (Exception ex) when (IsStorageError(ex))
        {
            LastStorageError = ex.GetType().Name + ": " + ex.Message;
            error = "Could not save on this device. Check free space and try again.";
            return false;
        }
    }

    private byte[] Sign(string payload)
    {
        using (var hmac = new HMACSHA256(key)) return hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
    }

    private static void WriteAtomically(string destination, byte[] bytes)
    {
        string temporary = destination + ".tmp";
        try
        {
            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
            if (File.Exists(destination)) ReplaceWithRetry(temporary, destination);
            else File.Move(temporary, destination);
        }
        finally
        {
            // A failed cleanup never changes the result of a committed save.
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static void ReplaceWithRetry(string temporary, string destination)
    {
        for (int attempt = 0; ; attempt++)
        {
            try { File.Replace(temporary, destination, null); return; }
            catch (IOException ex)
            {
                // Windows file scanners can briefly hold the destination after a write.
                int code = ex.HResult & 0xffff;
                bool transient = code == 32 || code == 33 || code == 1175 || code == 1176;
                if (!transient || attempt >= 3 || !File.Exists(temporary)) throw;
                System.Threading.Thread.Sleep(20 * (attempt + 1));
            }
        }
    }

    private static bool IsStorageError(Exception ex) => ex is IOException || ex is InvalidDataException ||
        ex is UnauthorizedAccessException || ex is FormatException || ex is ArgumentException ||
        ex is CryptographicException || ex is NotSupportedException || ex is System.Security.SecurityException;
}
