using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine.InputSystem;


public class SaveLoadManager : MonoBehaviour
{
    [SerializeField] private LensInventory inventory;
    [SerializeField] private PlayerLinks playerLinks;
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private List<LensData> colors;

    [SerializeField] private InputActionReference resetAction;

    // [SerializeField] bool update;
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

    private void OnEnable()
    {
        resetAction.action.Enable();
        resetAction.action.performed += ResetLevel;
    }

    private void OnDisable()
    {
        resetAction.action.Disable();
        resetAction.action.performed -= ResetLevel;
    }

    private void Awake() {
        if (playerLinks == null)
            playerLinks = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerLinks>();
    }

    public void SaveData(int var)
    {
        savePath = Path.Combine(Application.persistentDataPath, "save_"+var+".json");
        var dataToSave = new AllSavedData();
        string json = JsonConvert.SerializeObject(Game.Instance.Save, Formatting.Indented , JsonSettings);
        File.WriteAllText(savePath, json);
    }

    public void LoadData(int var)
    {
        savePath = Path.Combine(Application.persistentDataPath, "save_"+var+".json");
        if (!File.Exists(savePath)) return;

        string json = File.ReadAllText(savePath);
        var data = JsonConvert.DeserializeObject<AllSavedData>(json);

        Game.Instance.Load(data);
    }

    public void ResetLevel(InputAction.CallbackContext context)
    {
        savePath = Path.Combine(Application.dataPath, "Data/LevelsData.json");
        if (!File.Exists(savePath)) return;

        string json = File.ReadAllText(savePath);
        var data = JsonConvert.DeserializeObject<LevelData[]>(json);

        Game.Instance.ResetLevel(new List<LevelData>(data));
    }
}
