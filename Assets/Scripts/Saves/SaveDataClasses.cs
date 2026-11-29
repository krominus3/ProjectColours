using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerData
{
    private Vector3 position;
    private Quaternion rotation;
    private bool has2Jump, hasDash;
    private float cameraPitch;
    private List<LensType> lenses;

    public Vector3 Position { get => position; set => position = value; }
    public Quaternion Rotation { get => rotation; set => rotation = value; }
    public bool Has2Jump { get => has2Jump; set => has2Jump = value; }  
    public bool HasDash { get => hasDash; set => hasDash = value; }
    public float CameraPitch { get => cameraPitch; set => cameraPitch = value; }
    public List<LensType> Lenses { get => lenses; set => lenses = value; }
}

[Serializable]
public class BlockData
{
    private Vector3 position, scale, dir;
    private Quaternion rotation;
    private bool isActiveDir, isActiveSize, inOut;
    private LensType color;

    public Vector3 Position { get => position; set => position = value; }
    public Vector3 Scale  { get => scale; set => scale = value; }
    public Vector3 Dir { get => dir; set => dir = value; }
    public Quaternion Rotation { get => rotation; set => rotation = value; }
    public bool IsActiveDir { get => isActiveDir; set => isActiveDir = value; } 
    public bool IsActiveSize { get => isActiveSize; set => isActiveSize = value; }
    public bool InOut { get => inOut; set => inOut = value; }
    public LensType Color { get => color; set => color = value; }
}