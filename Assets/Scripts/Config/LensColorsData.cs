using UnityEngine;

public static class ColorsData
{
    public static Vector4 Get(LensType type) => type switch
    {
        LensType.None => new Vector4(0f, 0f, 0f, 1f),
        LensType.Red => new Vector4(1f, 0f, 0f, 1f),
        LensType.Green => new Vector4(0f, 1f, 0f, 1f),
        LensType.Blue => new Vector4(0f, 0f, 1f, 1f),
        LensType.Cyan => new Vector4(-1f, 0f, 0f, 1f),
        LensType.Purple => new Vector4(0f, -1f, 0f, 1f),
        LensType.Yellow => new Vector4(0f, 0f, -1f, 1f),
        LensType.Orange => new Vector4(0.5f, 0f, -0.5f, 1f),
        LensType.White => new Vector4(1f, 1f, 1f, 1f),
        LensType.Black => new Vector4(0.75f, 0.75f, 0.75f, 1f),
        _ => Vector4.zero
    };
}