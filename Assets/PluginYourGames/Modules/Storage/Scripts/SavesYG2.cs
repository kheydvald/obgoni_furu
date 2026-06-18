
using UnityEngine;

namespace YG
{
    [System.Serializable]
    public partial class SavesYG
    {
        public int idSave;
        
        // Game data
        public float currentFuel = 100f;
        public float maxFuel = 100f;
        public int overtakeCount = 0;
        public int bestOvertakeScore = 0;
        public float playerSpeed = 25f; // Начальная скорость игрока
        public Vector3 playerPosition = Vector3.zero;
        public int currentLane = 1;
        public int playerLives = 3;
        public int maxLives = 3;
        public float gameTime = 0f;
        public float totalGameTime = 0f;
        public float lastSaveTime = 0f;
        public int gamesPlayed = 0;
        
        
        // Difficulty settings
        public float currentMinSpawnInterval = 1f;
        public float currentMaxSpawnInterval = 2f;
        public int currentMinCarsPerWave = 1;
        public int currentMaxCarsPerWave = 3;
        public int currentMaxCarsPerLane = 2;
        public int currentMaxCarsPerRow = 1;
        public float difficultyTimer = 0f;
        
        // Level progress
        public bool[] levelsUnlocked = new bool[4] { true, false, false, false };
        public bool[] levelsCompleted = new bool[4] { false, false, false, false };
        
        // Methods
        public void UpdateBestScore(int newScore)
        {
            if (newScore > bestOvertakeScore)
            {
                bestOvertakeScore = newScore;
            }
        }
        
        public void IncrementGamesPlayed()
        {
            gamesPlayed++;
        }
        
        public void ResetGameData()
        {
            currentFuel = 100f;
            maxFuel = 100f;
            overtakeCount = 0;
            playerSpeed = 25f; // Начальная скорость игрока
            playerPosition = Vector3.zero;
            currentLane = 1;
            playerLives = 3;
            maxLives = 3;
            gameTime = 0f;
            lastSaveTime = 0f;
            
            // Сбрасываем параметры сложности
            currentMinSpawnInterval = 1f;
            currentMaxSpawnInterval = 2f;
            currentMinCarsPerWave = 1;
            currentMaxCarsPerWave = 3;
            currentMaxCarsPerLane = 2;
            currentMaxCarsPerRow = 1;
            difficultyTimer = 0f;
        }
        
        // Level management methods
        public void SetLevelUnlocked(int levelIndex, bool unlocked)
        {
            if (levelIndex >= 0 && levelIndex < levelsUnlocked.Length)
                levelsUnlocked[levelIndex] = unlocked;
        }
        
        public bool IsLevelUnlocked(int levelIndex)
        {
            if (levelIndex >= 0 && levelIndex < levelsUnlocked.Length)
                return levelsUnlocked[levelIndex];
            return false;
        }
        
        public void SetLevelCompleted(int levelIndex, bool completed)
        {
            if (levelIndex >= 0 && levelIndex < levelsCompleted.Length)
                levelsCompleted[levelIndex] = completed;
        }
        
        public bool IsLevelCompleted(int levelIndex)
        {
            if (levelIndex >= 0 && levelIndex < levelsCompleted.Length)
                return levelsCompleted[levelIndex];
            return false;
        }
    }
}
