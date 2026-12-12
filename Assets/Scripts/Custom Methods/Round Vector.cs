using System;
using UnityEngine;

public static class RoundVector
{
    //precision значит кратная например 0.1
    public static Vector3 RoundVector3(Vector3 vector, float precision)
    {
        return new Vector3(MathF.Round(vector.x/precision)*precision, MathF.Round(vector.y/precision)*precision, MathF.Round(vector.z/precision)*precision);
    }
    public static Vector2 RoundVector2(Vector2 vector, float precision)
    {
        return new Vector2(MathF.Round(vector.x/precision)*precision, MathF.Round(vector.y/precision)*precision);
    }
}
