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
    private Dictionary<LensType,bool> unlockedLenses;

    public Vector3 Position { get => position; set => position = value; }
    public Quaternion Rotation { get => rotation; set => rotation = value; }
    public bool Has2Jump { get => has2Jump; set => has2Jump = value; }  
    public bool HasDash { get => hasDash; set => hasDash = value; }
    public float CameraPitch { get => cameraPitch; set => cameraPitch = value; }
    public List<LensType> Lenses { get => lenses; set => lenses = value; }
    public Dictionary<LensType,bool> UnlockedLenses { get => unlockedLenses; set => unlockedLenses = value; }
}