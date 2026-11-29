using UnityEngine;

public class SaveBlock : MonoBehaviour
{
    [SerializeField] ColoredBlock coloredBlock;
    [SerializeField] BlueSizeBlock blue;
    [SerializeField] Rigidbody rigidBody;
    private BlockData blockData = new BlockData();
    public BlockData BlockData => blockData;

    public void SaveData()
    {
        BlockData.Position = transform.position;
        BlockData.Rotation = transform.rotation;
        BlockData.Scale = blue._BaseScale;
        BlockData.Color = coloredBlock.baseColor;
        BlockData.IsActiveDir = coloredBlock.DirectionArrow.isActive;
        BlockData.IsActiveSize = coloredBlock.SizeArrow.IsActive;
        BlockData.Dir = coloredBlock.DirectionArrow.ForwardDirection;
        BlockData.InOut = coloredBlock.SizeArrow.IsOutward;
    }

    public void LoadData(BlockData data)
    {
        transform.localScale = data.Scale;
        blue.SaveBaseTransform();
        coloredBlock.DirectionArrow.SetActive(data.IsActiveDir);
        coloredBlock.SizeArrow.IsActive = data.IsActiveSize;
        coloredBlock.DirectionArrow.ForwardDirection = data.Dir;
        if(!data.InOut) coloredBlock.SizeArrow.Toggle();
    }
}
