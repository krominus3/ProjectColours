using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;


public class GameSaveLoad : MonoBehaviour
{
    [SerializeField] private LensInventory inventory;
    [SerializeField] private PlayerLinks playerId;
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private List<LensData> colors;
    // [SerializeField] private InputActionReference saveAction;
    // [SerializeField] private InputActionReference loadAction;

    // public InputActionReference SaveAction => saveAction;
    // public InputActionReference LoadAction => loadAction;

    private string savePath;

    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        Formatting = Formatting.Indented,
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
        NullValueHandling = NullValueHandling.Ignore,
    };

    private GameObject gameObj;
    private ColoredBlock coloredBlock;

    private void Awake() {
        savePath = Path.Combine(Application.persistentDataPath, "save.json");
        if (playerId == null)
            playerId = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerLinks>();
    }

    public void SaveData()
    {
        var dataToSave = new SaveDataList();
        string json = JsonConvert.SerializeObject(Game.Instance.Save, Formatting.Indented , JsonSettings);
        File.WriteAllText(savePath, json);
    }

    // public void LoadData()
    // {
    //     if (!File.Exists(savePath)) return;

    //     string json = File.ReadAllText(savePath);
    //     var wrapper = JsonConvert.DeserializeObject<SaveDataList>(json);

    //     if (wrapper == null) return;
        
    //     GameObject[] objs = GameObject.FindGameObjectsWithTag("Block");
    //     foreach(GameObject obj in objs)
    //         Destroy(obj);

    //     gameObj = null;
    //     coloredBlock = null;
    // }
}
