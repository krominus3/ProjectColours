using System.Collections.Generic;
using UnityEngine;

public class BotAnimation : MonoBehaviour
{
    [SerializeField] private List<Transform> wayPoints = new List<Transform>();
    [SerializeField] private float speed = 2.0f;
    private int i = 0;
    private Vector3 direction;

    private void FixedUpdate()
    {
        if (i < wayPoints.Count - 1)
        {
            if (Vector3.Distance(transform.eulerAngles,wayPoints[i+1].eulerAngles) > 0.05f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation,wayPoints[i+2].rotation, 100.0f * Time.deltaTime);
            }
            else if (Vector3.Distance(transform.position,wayPoints[i+1].position) > 0.05f)
            {
                transform.position = Vector3.MoveTowards(transform.position, wayPoints[i+1].position, speed * Time.deltaTime);
            }
            else i ++;
        }
        else
        {
            i = -1; // Переключаем на первую точку после завершения пути
        }
    }
}
