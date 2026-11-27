using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;


public class GameSaver : MonoBehaviour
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
        GameObject[] blocks = GameObject.FindGameObjectsWithTag("Block");
        foreach(GameObject block in blocks)
        {
            if(block == null) continue;
            coloredBlock = block.GetComponent<ColoredBlock>();
            if(coloredBlock == null) continue;
            var blue = coloredBlock.Trigger.GetComponent<BlueSizeBlock>();
            // if(color.baseColor == LensType.Blue)
            //     print(color.Trigger.GetComponent<BlueSizeBlock>());
            dataToSave.blocks.Add(
                new SaveBlockData()
                {
                    position = block.transform.position,
                    rotation = block.transform.rotation,
                    scale = blue._BaseScale,
                    color = coloredBlock.baseColor,
                    isActiveDir = coloredBlock.DirectionArrow.isActive,
                    isActiveSize = coloredBlock.SizeArrow.isActive,
                    dir = coloredBlock.DirectionArrow.ForwardDirection,
                    inOut = coloredBlock.SizeArrow.IsOutward
                }
            );
        }
        dataToSave.players.Add(
            new SavePlayerData()
            {
                position = playerId.transform.position,
                rotation = playerId.transform.rotation,
                cameraX = playerId.CameraControl._xRotation,
                lenses = playerId.Inventory._equipped.Where(lens => lens != null).Select(lens => lens.type).ToList(),
                has2Jump = playerId.Movement.HasExtraJump,
                hasDash = playerId.Dash.HasDash,
            }
        );
        string json = JsonConvert.SerializeObject(dataToSave, Formatting.Indented , JsonSettings);
        File.WriteAllText(savePath, json);
    }

    public void LoadData()
    {
        if (!File.Exists(savePath)) return;

        string json = File.ReadAllText(savePath);
        var wrapper = JsonConvert.DeserializeObject<SaveDataList>(json);

        if (wrapper == null) return;
        
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Block");
        foreach(GameObject obj in objs)
            Destroy(obj);

        if (wrapper?.blocks == null) return;

        foreach(SaveBlockData obj in wrapper.blocks)
        {
            gameObj = Instantiate(prefabs[(int)obj.color], obj.position, obj.rotation, transform);
            gameObj.transform.localScale = obj.scale;
            coloredBlock = gameObj.GetComponent<ColoredBlock>();
            coloredBlock.DirectionArrow.SetActive(obj.isActiveDir);
            coloredBlock.DirectionArrow.dir = obj.dir;
            coloredBlock.DirectionArrow.SetRotation();
            coloredBlock.SizeArrow.SetActive(obj.isActiveSize);
            if(!obj.inOut) coloredBlock.SizeArrow.Toggle();
        }

        if (wrapper?.players == null) return;

        foreach (var player in wrapper.players)
        {
            playerId.CharacterController.enabled = false;
            playerId.transform.position = player.position;
            playerId.CharacterController.enabled = true;
            playerId.CharacterController.Move(Vector3.zero);
            playerId.Movement.ResetVerticalVelocity();
            if(player.has2Jump)
                playerId.Movement.AddExtraJump();
            if(player.hasDash)
                playerId.Dash.AddDash();
            playerId.transform.rotation = player.rotation;
            playerId.CameraControl._xRotation = player.cameraX;
            inventory.ClearAll();
            foreach(LensType lens in player.lenses)
                inventory.Equip(colors[(int)lens]);
        }

        gameObj = null;
        coloredBlock = null;
    }
}
