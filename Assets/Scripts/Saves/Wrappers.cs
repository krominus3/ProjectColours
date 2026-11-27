using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SavePlayerData
{
    public Vector3 position;
    public Quaternion rotation;
    public bool has2Jump, hasDash;
    public float cameraX;
    public List<LensType> lenses;
}

[Serializable]
public class SaveBlockData
{
    public Vector3 position, scale, dir;
    public Quaternion rotation;
    public bool isActiveDir, isActiveSize, inOut;
    public LensType color;
}

[Serializable]
public class SaveDataList
{
    public List<SaveBlockData> blocks = new List<SaveBlockData>();
    public List<SavePlayerData> players = new List<SavePlayerData>();
}