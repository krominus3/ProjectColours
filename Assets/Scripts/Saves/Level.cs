using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private List<SaveBlock> objectsToSave = new List<SaveBlock>();
    public IReadOnlyCollection<SaveBlock> ObjectsToSave => objectsToSave;

    public Game game;
    
    private LevelData levelData = new LevelData();
    public LevelData LevelData => levelData;

    public void SaveData()
    {
        foreach (SaveBlock block in objectsToSave)
            block.SaveData();
        levelData.levelName = name;
        levelData.blocks = objectsToSave.Select(block => block.BlockData).ToArray();
    }

    public void ClearList() => objectsToSave = new List<SaveBlock>();

    public void InstantiateBlock(BlockData blockData, SaveBlock prefab)
    {
        var block = Instantiate(prefab,blockData.Position,blockData.Rotation,transform);
        block.LoadData(blockData);
        objectsToSave.Add(block);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            game.curentLevel = name;
            print(game.curentLevel);
        }
    }
}
