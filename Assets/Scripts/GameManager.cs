using JetBrains.Annotations;
using System;
using System.IO;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int BestScore { get; private set; }
    public string BestScorePlayerName { get; private set; }
    public string PlayerName { get; private set; }
    private string SavePath => Path.Combine(Application.persistentDataPath, "savefile.json");
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }   

    public void SetPlayerName(string playerName)
    {
        PlayerName = playerName;
    }
    public void TrySetNewHighScore(int score)
    {
        if (score > BestScore)
        {
            BestScore = score;
            BestScorePlayerName = PlayerName;
            Save();
        }
    }

    [Serializable]
    class SaveData 
    {
        public int bestScore;
        public string bestScorePlayerName;
    }

    public void Save()
    {
        SaveData data = new SaveData
        {
            bestScore = BestScore,
            bestScorePlayerName = BestScorePlayerName
        };

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(SavePath, json);
    }
    public void Load()
    {

        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            BestScore = data.bestScore;
            BestScorePlayerName = data.bestScorePlayerName;
        }
    }
}
