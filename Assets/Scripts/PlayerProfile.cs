using System.IO;
using UnityEngine;

public static class PlayerProfile
{
    private static LocalProfileStore store;
    public static LocalProfileStore Store => store ?? (store = new LocalProfileStore(
        Path.Combine(Application.persistentDataPath, "SipaProfile")));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize() { store = null; }

#if UNITY_EDITOR || SIPA_EVIDENCE
    public static void UseEvidenceDirectory(string directory) { store = new LocalProfileStore(directory); }
#endif
}
