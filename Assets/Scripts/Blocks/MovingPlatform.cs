using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Tooltip("Если блок сдвинулся за один кадр дальше этого расстояния, считаем это телепортом " +
             "(загрузка сохранения, респаун) и игрока вместе с ним не двигаем.")]
    [SerializeField] private float maxDeltaPerFrame = 1f;

    private Vector3 _lastPosition;
    public Vector3 DeltaPosition { get; private set; }

    private void Start()
    {
        _lastPosition = transform.position;
    }

    private void LateUpdate()
    {
        // Вычисляем, насколько блок сдвинулся за этот кадр
        Vector3 delta = transform.position - _lastPosition;
        _lastPosition = transform.position;

        // Резкий скачок (телепорт) не передаём игроку, иначе его «выбросит» вместе с блоком
        DeltaPosition = delta.magnitude > maxDeltaPerFrame ? Vector3.zero : delta;
    }
}