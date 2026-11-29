using UnityEngine;

public class SaveBlock : MonoBehaviour
{
    [SerializeField] ColoredBlock coloredBlock;
    private BlockData blockData = new BlockData();
    public BlockData BlockData => blockData;

    public void SaveData()
    {
        BlockData.Position = transform.position;
        BlockData.Rotation = transform.rotation;
        BlockData.Scale = transform.localScale;
        BlockData.Color = coloredBlock.baseColor;
    }

    public void LoadData(BlockData data)
    {
        transform.position = data.Position;
        transform.rotation = data.Rotation;
        transform.localScale = data.Scale;
    }
}
