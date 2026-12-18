using Unity.VisualScripting;
using UnityEngine;
using System;

namespace Chapter.Singleton
{
    public class TrophyManager : Singleton<TrophyManager>
    {
        private const string TestKey = "TestTrophy"; // Good way to implement a singleton if the choice is up to us or if its what Marcus wants
        private void Start() // If user doesn't have trophy key (first load) Set an int for it and save it
        {
            if (!PlayerPrefs.HasKey(TestKey))
            {
                PlayerPrefs.SetInt(TestKey, 0);
                PlayerPrefs.Save();
            }
            Debug.Log($"Trophy loaded: {TestKey} unlocked = {IsUnlocked(TestKey)} ");
        }

        private void Update()
        {
            if (Time.deltaTime <= 1000f) // Test situation to debug logic
            {
                Unlock(TestKey);

            }

           
        }

        public bool IsUnlocked(string trophyId)
        {
            return PlayerPrefs.GetInt(trophyId, 0) == 1;
        }

        public void Unlock(string trophyId)
        {
            if (IsUnlocked(trophyId)) return;
            PlayerPrefs.SetInt(trophyId, 1);
            PlayerPrefs.Save();
            Debug.Log($"Trophy Unlocked: {trophyId}");
        }
    }
}