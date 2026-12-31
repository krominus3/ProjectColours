using System;
using UnityEngine;

public static class VectorPlus
{
    //precision значит кратная например 0.1
    public static Vector3 RoundVector3(Vector3 vector, float precision)
    {
        return new Vector3(MathF.Round(vector.x/precision)*precision, MathF.Round(vector.y/precision)*precision, MathF.Round(vector.z/precision)*precision);
    }
    public static Vector3 DivideVectors3(Vector3 vector1, Vector3 vector2)
    {
        return new Vector3(vector1.x/vector2.x, vector1.y/vector2.y, vector1.z/vector2.z);
    }
    public static Vector2 RoundVector2(Vector2 vector, float precision)
    {
        return new Vector2(MathF.Round(vector.x/precision)*precision, MathF.Round(vector.y/precision)*precision);
    }
    

    /// <summary>
    /// Возвращает Vector3 с одним максимальным значением (только x,y или z).
    /// 2 значение bool нужно ли использовать Mathf.Sign()
    /// </summary>
    public static Vector3 MaxStat(Vector3 vector, bool useSign)
    {
        if (Mathf.Abs(vector.x) > Mathf.Max(Mathf.Abs(vector.y),Mathf.Abs(vector.z)))
            return useSign ? new Vector3(Mathf.Sign(vector.x),0,0) : new Vector3(vector.x,0,0);
        else if (Mathf.Abs(vector.y) > Mathf.Max(Mathf.Abs(vector.x),Mathf.Abs(vector.z)))
            return useSign ? new Vector3(0,Mathf.Sign(vector.y),0) : new Vector3(0,vector.y,0);
        else
            return useSign ? new Vector3(0,0,Mathf.Sign(vector.z)) : new Vector3(0,0,vector.z);
    }
}
