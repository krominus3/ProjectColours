using System;
using UnityEngine;

public class PhysicButton : MonoBehaviour
{
    [SerializeField] private GameObject mesh;
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float moveTime = 0.1f;
    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 targetPosition;
    private bool isMoving;
    public event Action<bool> perform;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetPosition = new Vector3(0,-0.3f,0);
            isMoving = true;
            perform(true);
            return;
        }
        if (other.CompareTag("Block"))
        {
            other.GetComponent<ColoredBlock>().lastButton = this;
            targetPosition = new Vector3(0,-0.3f,0);
            isMoving = true;
            perform(true);
            return;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetPosition = new Vector3(0,0,0);
            isMoving = true;
            perform(false);
            return;
        }
        if (other.CompareTag("Block"))
        {
            other.GetComponent<ColoredBlock>().lastButton = null;
            targetPosition = new Vector3(0,0,0);
            isMoving = true;
            perform(false);
            return;
        }
    }

    public void resetDoor(Collider other) => OnTriggerExit(other);

    private void FixedUpdate() {
        if (mesh.transform.localPosition != targetPosition)
        {
            mesh.transform.localPosition = Vector3.SmoothDamp(
                mesh.transform.localPosition,
                targetPosition,
                ref currentVelocity,
                moveTime,
                moveSpeed,
                Time.deltaTime
            );
            if (Vector3.Distance(mesh.transform.localPosition,targetPosition) < 0.005f)
            {
                isMoving = false;
                mesh.transform.localPosition = targetPosition;
            }
        }
    }
}
