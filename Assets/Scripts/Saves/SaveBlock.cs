using System;
using Unity.VisualScripting;
using UnityEngine;

public class SaveBlock : MonoBehaviour
{
    [SerializeField] ColoredBlock coloredBlock;
    [SerializeField] BlueSizeBlock blue;
    [SerializeField] YellowMovingBlock yellow;
    private BlockData blockData = new BlockData();
    //Action(targetPosition,isMoving,BaseScale,arrowDir)
    public event Action<Vector3,bool,Vector3,Vector3> onLoad;
    
    public BlockData BlockData => blockData;

    public void SaveData()
    {
        BlockData.Position = transform.position;
        BlockData.TargetPosition = yellow._TargetPosition;
        BlockData.Rotation = transform.rotation;
        BlockData.Scale = transform.localScale;
        BlockData.BaseScale = blue._BaseScale;
        BlockData.Color = coloredBlock.baseColor;
        BlockData.IsActiveDir = coloredBlock.DirectionArrow.isActive;
        BlockData.IsActiveSize = coloredBlock.SizeArrow.IsActive;
        BlockData.Dir = coloredBlock.DirectionArrow.ForwardDirection;
        BlockData.InOut = coloredBlock.SizeArrow.IsOutward;
    }

    public void LoadData(BlockData data)
    {
        coloredBlock.DirectionArrow.SetActive(data.IsActiveDir);
        coloredBlock.SizeArrow.IsActive = data.IsActiveSize;
        coloredBlock.DirectionArrow.ForwardDirection = data.Dir;
        if(!data.InOut) coloredBlock.SizeArrow.Toggle();

        onLoad?.Invoke(data.TargetPosition, Vector3.Distance(data.Position,data.TargetPosition)>0.01f, data.BaseScale, data.Dir);
        transform.localScale = data.Scale;
    }
}
