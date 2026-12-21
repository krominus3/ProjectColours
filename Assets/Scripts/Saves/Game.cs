using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class Game : MonoBehaviour
{
    public static Game Instance;
    private AllSavedData saveData = new AllSavedData();


    [SerializeField] private SavePlayer playerPrefab;
    [SerializeField] private SaveBlock[] blocksPrefabs = new SaveBlock[10];
    [SerializeField] private List<Level> levelsPrefabs = new List<Level>();

    [SerializeField] private Transform levelsLink;

    [SerializeField] private bool update;
    [SerializeField] private List<SavePlayer> players = new List<SavePlayer>();
    [SerializeField] private List<Level> levels = new List<Level>();

    [SerializeField] private InputActionReference resetAction;

    public string curentLevel = "Hub";

    public IReadOnlyCollection<SavePlayer> Players => players;
    public IReadOnlyCollection<Level> Levels => levels;
    
    private AllSavedData gameSave
    {
        get
        {
            saveData.ActualizeSave(this);
            return saveData;
        }
    }

    public AllSavedData Save => gameSave;

    private void Awake() => Instance = this;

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

    public void Load(AllSavedData data)
    {
        foreach (var player in data.players)
        {
            players[0].LoadData(player);
        }
        foreach(var level in levels)
        {
            foreach(var obj in level.ObjectsToSave)
                Destroy(obj.gameObject);
            level.ClearList();
        }
        foreach (var levelData in data.levels)
        {
            var level = Levels.FirstOrDefault(level => level.name == levelData.levelName);
            foreach (var blockData in levelData.blocks)
                level.InstantiateBlock(blockData,GetPrefab(blockData.Color));
        }
    }

    private Level level;
    private Level levelPrefab;

    private void ResetLevel(InputAction.CallbackContext context)
    {
        level = Levels.FirstOrDefault(level => level.name == curentLevel);
        var position = level.transform.position;
        levelPrefab = levelsPrefabs.FirstOrDefault(level => level.name == curentLevel);
        levels.Remove(level);
        Destroy(level.gameObject);
        var newLevel = Instantiate(levelPrefab, position, Quaternion.identity, levelsLink);
        levels.Add(newLevel);
        newLevel.name = curentLevel;
        newLevel.game = this;

        foreach (SavePlayer player in players)
        {
            var cc = player.transform.GetComponent<CharacterController>();
            cc.enabled = false;
            player.transform.position = newLevel.transform.position + new Vector3(0,1,0);
            cc.enabled = true;
        }
    }

    private SaveBlock GetPrefab(LensType type) => type switch
    {
        LensType.None => blocksPrefabs[0],
        LensType.Red => blocksPrefabs[1],
        LensType.Green => blocksPrefabs[2],
        LensType.Blue => blocksPrefabs[3],
        LensType.Cyan => blocksPrefabs[4],
        LensType.Purple => blocksPrefabs[5],
        LensType.Yellow => blocksPrefabs[6],
        LensType.Orange => blocksPrefabs[7],
        LensType.White => blocksPrefabs[8],
        LensType.Black => blocksPrefabs[9],
        _ => blocksPrefabs[0]
    };

    // private void OnValidate()
    // {
    //     if(update)
    //     {
    //         players = new List<SavePlayer>();
    //         blocks = new List<SaveBlock>();
    //         foreach(GameObject gameObject in GameObject.FindGameObjectsWithTag("Player"))
    //         {
    //             if(gameObject.GetComponent<SavePlayer>() == null) continue;
    //             players.Add(gameObject.GetComponent<SavePlayer>());
    //         }
    //         foreach(GameObject gameObject in GameObject.FindGameObjectsWithTag("Block"))
    //         {
    //             if(gameObject.GetComponent<SaveBlock>() == null) continue;
    //             blocks.Add(gameObject.GetComponent<SaveBlock>());
    //         }
    //         update = false;
    //     }
    // }

}
