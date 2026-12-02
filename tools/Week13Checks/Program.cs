using System.Text.Json;

var results = new List<object>();
var root = Path.GetFullPath(args.Length > 0 ? args[0] : ".utmp/week13-tests");
Directory.CreateDirectory(root);
int failed = 0;
void Check(string name, Action<string> action)
{
    var directory = Path.Combine(root, Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(directory);
    try { action(directory); results.Add(new { test = name, status = "PASS", actual = "All assertions satisfied" }); }
    catch (Exception ex) { failed++; results.Add(new { test = name, status = "FAIL", actual = ex.Message }); }
}
void Expect(bool condition, string message) { if (!condition) throw new Exception(message); }
Check("Fresh install and guest score do not create a saved profile", d => {
    var s = new LocalProfileStore(d); Expect(!s.HasProfile && s.BestScore == 0, "Not guest");
    Expect(s.RecordScore(12, out _) && !File.Exists(Path.Combine(d, "profile.dat")), "Guest persisted");
});
Check("Nickname trimming and persistence across a new store instance", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("  SipaStar  ", out _), "Save failed");
    Expect(new LocalProfileStore(d).Nickname == "SipaStar", "Nickname not restored");
});
Check("Invalid empty, short, long, markup and path-like nicknames rejected", d => {
    var s = new LocalProfileStore(d);
    foreach (var name in new[] { "", "  ", "A", new string('a', 21), "<b>name</b>", "../data", "a\nb", "a\tb" })
        Expect(!s.SaveNickname(name, out _), "Accepted " + name);
    Expect(!s.HasProfile, "Invalid input mutated profile");
});
Check("Nickname length boundaries and Filipino letters accepted", d => {
    var s = new LocalProfileStore(d);
    foreach (var name in new[] { "Ab", new string('a', 20), "Peña_23-Player" })
        Expect(s.SaveNickname(name, out _), "Rejected valid name: " + s.LastStorageError);
});
Check("Best score increases, survives reload, and never decreases", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), "Setup save: " + s.LastStorageError);
    Expect(s.RecordScore(8, out _) && s.RecordScore(3, out _), "Record failed: " + s.LastStorageError);
    Expect(new LocalProfileStore(d).BestScore == 8, "Best score decreased or lost");
});
Check("Rename retains best score and invalid scores cannot mutate it", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), s.LastStorageError); Expect(s.RecordScore(8, out _), s.LastStorageError);
    Expect(s.SaveNickname("NewName", out _), "Rename failed");
    Expect(!s.RecordScore(-1, out _) && !s.RecordScore(LocalProfileStore.MaxScore + 1, out _), "Invalid score accepted");
    Expect(new LocalProfileStore(d).BestScore == 8, "Best changed");
});
Check("Edited payload rejected and blocked until explicit reset", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), "Setup save: " + s.LastStorageError); Expect(s.RecordScore(8, out _), "Setup score: " + s.LastStorageError);
    var path = Path.Combine(d, "profile.dat"); File.WriteAllText(path, File.ReadAllText(path).Replace("\n8\n", "\n9\n"));
    var bad = new LocalProfileStore(d); Expect(!bad.HasProfile && bad.Notice.Length > 0, "Tamper accepted");
    Expect(!bad.SaveNickname("OtherName", out _) && !bad.RecordScore(20, out _), "Corruption overwritten silently");
    Expect(bad.Reset(out _) && bad.SaveNickname("Recovered", out _), "Recovery failed");
});
Check("Malformed and oversized files fail safely", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), "Setup save: " + s.LastStorageError);
    foreach (var data in new[] { "bad", new string('x', 2048), "SIPA9\nAA==\n1\nlocal\ninvalid" }) {
        File.WriteAllText(Path.Combine(d, "profile.dat"), data);
        var bad = new LocalProfileStore(d); Expect(!bad.HasProfile && bad.Notice.Length > 0, "Malformed file accepted");
    }
});
Check("Missing key rejected and reset recovers", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), "Setup save: " + s.LastStorageError);
    File.Delete(Path.Combine(d, "profile.key")); var bad = new LocalProfileStore(d);
    Expect(!bad.HasProfile && bad.Notice.Length > 0, "Missing key accepted");
    Expect(bad.Reset(out _) && bad.SaveNickname("Recovered", out _), "Recovery failed");
    Expect(new LocalProfileStore(d).Nickname == "Recovered", "Recovery not persistent");
});
Check("Copying only a profile between installations fails integrity check", d => {
    var s = new LocalProfileStore(d); s.SaveNickname("FirstPlayer", out _);
    var second = Path.Combine(d, "second"); var other = new LocalProfileStore(second); other.SaveNickname("SecondPlayer", out _);
    File.Copy(Path.Combine(d, "profile.dat"), Path.Combine(second, "profile.dat"), true);
    Expect(!new LocalProfileStore(second).HasProfile, "Copied profile accepted with different key");
});
Check("Reset clears name and score after restart and leaves no old backup", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), "Setup save: " + s.LastStorageError); Expect(s.RecordScore(8, out _), "Setup score: " + s.LastStorageError);
    Expect(s.Reset(out _), "Reset failed: " + s.LastStorageError); var reset = new LocalProfileStore(d);
    Expect(!reset.HasProfile && reset.BestScore == 0 && reset.Notice == "", "Old profile restored");
    Expect(Directory.GetFiles(d).Length == 2, "Unexpected backup or temporary file");
});
Check("Interrupted temporary write retains last committed profile", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), "Setup save: " + s.LastStorageError); Expect(s.RecordScore(8, out _), "Setup score: " + s.LastStorageError);
    File.WriteAllText(Path.Combine(d, "profile.dat.tmp"), "interrupted write");
    var reload = new LocalProfileStore(d); Expect(reload.Nickname == "SipaStar" && reload.BestScore == 8, "Temporary file loaded");
    Expect(reload.RecordScore(9, out _) && !File.Exists(Path.Combine(d, "profile.dat.tmp")), "Retry failed");
});
Check("Storage failure preserves the last committed score and supports retry", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), "Setup save: " + s.LastStorageError); Expect(s.RecordScore(8, out _), "Setup score: " + s.LastStorageError);
    Directory.CreateDirectory(Path.Combine(d, "profile.dat.tmp"));
    Expect(!s.RecordScore(9, out var error) && error.Length > 0 && s.BestScore == 8, "False success");
    Directory.Delete(Path.Combine(d, "profile.dat.tmp"));
    Expect(s.RecordScore(9, out _) && new LocalProfileStore(d).BestScore == 9, "Retry failed");
});
Check("Failed reset preserves current profile", d => {
    var s = new LocalProfileStore(d); Expect(s.SaveNickname("SipaStar", out _), "Setup save: " + s.LastStorageError); Expect(s.RecordScore(8, out _), "Setup score: " + s.LastStorageError);
    Directory.CreateDirectory(Path.Combine(d, "profile.dat.tmp"));
    Expect(!s.Reset(out _) && s.Nickname == "SipaStar" && s.BestScore == 8, "Failed reset changed state");
});
Check("Unavailable storage directory returns a useful error", d => {
    var path = Path.Combine(d, "not-a-directory"); File.WriteAllText(path, "occupied");
    var s = new LocalProfileStore(path); Expect(!s.SaveNickname("SipaStar", out var error) && error.Length > 0, "False success");
});
var report = new { recordedAt = DateTimeOffset.Now, environment = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
    scope = "Actual LocalProfileStore.cs, isolated filesystem fixtures; not Unity UI or Android device tests", passed = results.Count - failed, failed, results };
var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(Path.Combine(root, "results.json"), json);
Console.WriteLine(json);
Environment.ExitCode = failed == 0 ? 0 : 1;
