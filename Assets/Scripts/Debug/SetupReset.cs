using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

public class SetupReset : MonoBehaviour
{
    [SerializeField] private Game game;
    [SerializeField] bool update;

    private LevelData[] levels;
    private string savePath;

    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        Formatting = Formatting.Indented,
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
        NullValueHandling = NullValueHandling.Ignore,
    };

    public void SaveData()
    {
        foreach (Level level in game.Levels)
            level.SaveData();
        levels = game.Levels.Select(level => level.LevelData).ToArray();

        savePath = Path.Combine(Application.dataPath, "Data/LevelsData.json");
        var dataToSave = new AllSavedData();
        string json = JsonConvert.SerializeObject(levels, Formatting.Indented , JsonSettings);
        File.WriteAllText(savePath, json);
    }

    private void OnValidate()
    {
        if (update) SaveData();
    }
}
