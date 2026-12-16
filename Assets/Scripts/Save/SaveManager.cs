using System;
using System.Collections.Generic;
using UnityEngine;

namespace DetectiveLastClue
{
    [Serializable]
    internal class SaveData
    {
        public int highestUnlockedCase;
        public int lastPlayedCase;
        public List<string> completedCases = new List<string>();
        public List<string> collectedEvidence = new List<string>();
        public List<string> completedInterviews = new List<string>();
        public List<string> completedConfrontations = new List<string>();
        public List<string> linkedPairs = new List<string>();
        public List<string> caseGrades = new List<string>();
        public List<string> caseTimes = new List<string>();
    }

    public class SaveManager : MonoBehaviour
    {
        private const string SaveKey = "detective.lastclue.save.v3";
        private const string SaveFileName = "detective.lastclue.save.json";
        public static SaveManager Instance { get; private set; }
        private SaveData data = new SaveData();

        public int HighestUnlockedCase => data.highestUnlockedCase;
        public int LastPlayedCaseIndex => Mathf.Clamp(data.lastPlayedCase, 0, CaseCatalog.All.Length - 1);
        public IReadOnlyList<string> CollectedEvidence => data.collectedEvidence;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        public bool HasEvidence(string evidenceId) => data.collectedEvidence.Contains(evidenceId);

        public void AddEvidence(string evidenceId)
        {
            if (string.IsNullOrWhiteSpace(evidenceId) || data.collectedEvidence.Contains(evidenceId)) return;
            data.collectedEvidence.Add(evidenceId);
            Save();
        }

        public bool HasInterview(int caseIndex, string suspectId) =>
            data.completedInterviews.Contains(CaseKey(caseIndex, suspectId));

        public void MarkInterview(int caseIndex, string suspectId)
        {
            string key = CaseKey(caseIndex, suspectId);
            if (string.IsNullOrWhiteSpace(suspectId) || data.completedInterviews.Contains(key)) return;
            data.completedInterviews.Add(key);
            Save();
        }

        public bool HasConfronted(int caseIndex, string suspectId) =>
            data.completedConfrontations.Contains(CaseKey(caseIndex, suspectId));

        public void MarkConfronted(int caseIndex, string suspectId)
        {
            string key = CaseKey(caseIndex, suspectId);
            if (string.IsNullOrWhiteSpace(suspectId) || data.completedConfrontations.Contains(key)) return;
            data.completedConfrontations.Add(key);
            Save();
        }

        public int CountConfrontations(int caseIndex)
        {
            string prefix = CaseCatalog.Get(caseIndex).id + ":";
            int count = 0;
            foreach (string entry in data.completedConfrontations)
                if (entry.StartsWith(prefix, StringComparison.Ordinal)) count++;
            return count;
        }

        public bool HasBoardLink(int caseIndex, string idA, string idB)
        {
            return data.linkedPairs.Contains(LinkKey(caseIndex, idA, idB));
        }

        public void AddBoardLink(int caseIndex, string idA, string idB)
        {
            string key = LinkKey(caseIndex, idA, idB);
            if (string.IsNullOrWhiteSpace(idA) || string.IsNullOrWhiteSpace(idB) || data.linkedPairs.Contains(key)) return;
            data.linkedPairs.Add(key);
            Save();
        }

        public int CountBoardLinks(int caseIndex)
        {
            string prefix = CaseCatalog.Get(caseIndex).id + ":";
            int count = 0;
            foreach (string entry in data.linkedPairs)
                if (entry.StartsWith(prefix, StringComparison.Ordinal)) count++;
            return count;
        }

        public void SaveCaseStats(int caseIndex, string grade, float elapsedSeconds)
        {
            string caseId = CaseCatalog.Get(caseIndex).id;
            SetKeyedValue(data.caseGrades, caseId, grade);
            int totalSeconds = Mathf.Max(1, Mathf.RoundToInt(elapsedSeconds));
            string formatted = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
            SetKeyedValue(data.caseTimes, caseId, formatted);
            Save();
        }

        public string GetCaseGrade(int caseIndex) => GetKeyedValue(data.caseGrades, CaseCatalog.Get(caseIndex).id, "A");
        public string GetCaseTime(int caseIndex) => GetKeyedValue(data.caseTimes, CaseCatalog.Get(caseIndex).id, "02:30");

        public bool HasCompletedCase(int caseIndex) =>
            caseIndex >= 0 && caseIndex < CaseCatalog.All.Length &&
            data.completedCases.Contains(CaseCatalog.All[caseIndex].id);

        public void SetLastPlayedCase(int caseIndex)
        {
            data.lastPlayedCase = Mathf.Clamp(caseIndex, 0, CaseCatalog.All.Length - 1);
            Save();
        }

        public void CompleteCase(int caseIndex)
        {
            if (caseIndex < 0 || caseIndex >= CaseCatalog.All.Length) return;
            string caseId = CaseCatalog.All[caseIndex].id;
            if (!data.completedCases.Contains(caseId)) data.completedCases.Add(caseId);
            data.highestUnlockedCase = Mathf.Clamp(
                Mathf.Max(data.highestUnlockedCase, caseIndex + 1),
                0, CaseCatalog.All.Length - 1);
            Save();
        }

        public void UnlockNextCase(int completedIndex) => CompleteCase(completedIndex);

        /// <summary>Resets evidence, interviews, confrontations, and board links for a single case without erasing campaign unlocks.</summary>
        public void ResetCaseProgress(int caseIndex)
        {
            if (caseIndex < 0 || caseIndex >= CaseCatalog.All.Length) return;
            CaseDefinition def = CaseCatalog.Get(caseIndex);
            if (def.evidence != null)
            {
                foreach (EvidenceDefinition ev in def.evidence)
                    data.collectedEvidence.Remove(ev.id);
            }
            string prefix = def.id + ":";
            data.completedInterviews.RemoveAll(entry => entry.StartsWith(prefix, StringComparison.Ordinal));
            data.completedConfrontations.RemoveAll(entry => entry.StartsWith(prefix, StringComparison.Ordinal));
            data.linkedPairs.RemoveAll(entry => entry.StartsWith(prefix, StringComparison.Ordinal));
            Save();
        }

        public void ResetProgress()
        {
            data = new SaveData();
            try { PlayerPrefs.DeleteKey(SaveKey); PlayerPrefs.Save(); }
            catch (Exception exception) { Debug.LogWarning("Windows preference store is unavailable; cleared the local save instead. " + exception.Message); }
            try
            {
                string path = SaveFilePath();
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }
            catch (Exception exception) { Debug.LogWarning("Could not remove the local save file. " + exception.Message); }
        }

        private static string CaseKey(int caseIndex, string itemId) =>
            CaseCatalog.Get(caseIndex).id + ":" + itemId;

        private static string LinkKey(int caseIndex, string a, string b)
        {
            return string.CompareOrdinal(a, b) <= 0
                ? CaseCatalog.Get(caseIndex).id + ":" + a + "<->" + b
                : CaseCatalog.Get(caseIndex).id + ":" + b + "<->" + a;
        }

        private static void SetKeyedValue(List<string> list, string caseId, string val)
        {
            string prefix = caseId + ":";
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].StartsWith(prefix, StringComparison.Ordinal))
                {
                    list[i] = prefix + val;
                    return;
                }
            }
            list.Add(prefix + val);
        }

        private static string GetKeyedValue(List<string> list, string caseId, string fallback)
        {
            string prefix = caseId + ":";
            foreach (string entry in list)
                if (entry.StartsWith(prefix, StringComparison.Ordinal))
                    return entry.Substring(prefix.Length);
            return fallback;
        }

        private void Load()
        {
            string json = null;
            try { if (PlayerPrefs.HasKey(SaveKey)) json = PlayerPrefs.GetString(SaveKey); }
            catch (Exception exception) { Debug.LogWarning("Windows preference store is unavailable; reading the local save file. " + exception.Message); }
            if (string.IsNullOrEmpty(json))
            {
                try { if (System.IO.File.Exists(SaveFilePath())) json = System.IO.File.ReadAllText(SaveFilePath()); }
                catch (Exception exception) { Debug.LogWarning("Local save data could not be read. " + exception.Message); }
            }
            if (string.IsNullOrEmpty(json)) return;
            try
            {
                SaveData loaded = UnityEngine.JsonUtility.FromJson<SaveData>(json);
                if (loaded == null) return;
                data = loaded;
                if (data.completedCases == null) data.completedCases = new List<string>();
                if (data.collectedEvidence == null) data.collectedEvidence = new List<string>();
                if (data.completedInterviews == null) data.completedInterviews = new List<string>();
                if (data.completedConfrontations == null) data.completedConfrontations = new List<string>();
                if (data.linkedPairs == null) data.linkedPairs = new List<string>();
                if (data.caseGrades == null) data.caseGrades = new List<string>();
                if (data.caseTimes == null) data.caseTimes = new List<string>();
                data.highestUnlockedCase = Mathf.Clamp(data.highestUnlockedCase, 0, CaseCatalog.All.Length - 1);
                data.lastPlayedCase = Mathf.Clamp(data.lastPlayedCase, 0, CaseCatalog.All.Length - 1);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Save data could not be read; starting fresh. {exception.Message}");
                data = new SaveData();
            }
        }

        private void Save()
        {
            string json = UnityEngine.JsonUtility.ToJson(data);
            try { PlayerPrefs.SetString(SaveKey, json); PlayerPrefs.Save(); }
            catch (Exception exception) { Debug.LogWarning("Windows preference store is unavailable; using the local save file. " + exception.Message); }
            try { System.IO.File.WriteAllText(SaveFilePath(), json); }
            catch (Exception exception) { Debug.LogError("Could not write the local save file. " + exception.Message); }
        }

        private static string SaveFilePath() => System.IO.Path.Combine(Application.persistentDataPath, SaveFileName);
    }
}
