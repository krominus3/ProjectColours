using System;
using UnityEngine;

[Serializable]
public class BlockData
{
    private Vector3 position, targetPosition, scale, baseScale, dir;
    private Quaternion rotation;
    private bool isActiveDir, isActiveSize, inOut;
    private LensType color;

    public Vector3 Position { get => position; set => position = value; }
    public Vector3 TargetPosition { get => targetPosition; set => targetPosition = value; }
    public Vector3 Scale  { get => scale; set => scale = value; }
    public Vector3 BaseScale  { get => baseScale; set => baseScale = value; }
    public Vector3 Dir { get => dir; set => dir = value; }
    public Quaternion Rotation { get => rotation; set => rotation = value; }
    public bool IsActiveDir { get => isActiveDir; set => isActiveDir = value; } 
    public bool IsActiveSize { get => isActiveSize; set => isActiveSize = value; }
    public bool InOut { get => inOut; set => inOut = value; }
    public LensType Color { get => color; set => color = value; }
}