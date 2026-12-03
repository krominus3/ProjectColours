using System;
using NUnit.Framework;
using UnityEngine;

public class YellowMovingBlock : MonoBehaviour
{
    [Header("Параметры движения")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private LayerMask wallMask;

    [Header("Параметры толкания (если нет стрелки)")]
    [SerializeField] private float pushDistance = 1f;
    [SerializeField] private float inputBufferTime = 0.5f;

    [Header("Стрелка")]
    [Tooltip("Стрелка на блоке (DirectionArrow).")]
    [SerializeField] private DirectionArrow arrow;
    
    [Header("Ссылки")]
    [SerializeField] private BlueSizeBlock blueBlock;
    [SerializeField] private SaveBlock saveBlock;

    private ColoredBlock _block;
    private Transform _rootObject;

    private bool _isMoving = false;
    private Vector3 _moveDirection;
    private Vector3 _targetPosition;

    // Буфер нажатия
    private Vector3 _bufferedDirection;
    private bool _hasBufferedInput = false;
    private float _bufferTimer = 0f;

    // Проверка, есть ли активная стрелка
    private bool hasArrow => arrow != null && arrow.isActive;

    private bool IsYellow => _block == null || _block.currentColor == LensType.Yellow;

    public Vector3 _TargetPosition => _targetPosition;
    public bool _IsMoving => _isMoving;

    private void Awake()
    {
        wallMask = ~LayerMask.GetMask("Ignore Raycast");

        _block = GetComponentInParent<ColoredBlock>();
        _rootObject = _block != null ? _block.transform : transform;
        _targetPosition = _rootObject.position;
        saveBlock.onLoad += OnLoad;
    }

    private void OnEnable()
    {
        if (arrow != null) arrow.Interacted += OnArrowInteracted;
        saveBlock.onLoad += OnLoad;
    }

    private void OnDisable()
    {
        if (arrow != null) arrow.Interacted -= OnArrowInteracted;
        saveBlock.onLoad -= OnLoad;
    }

    // Стрелка поворачивается игроком. Обработчик мы получаем после того, как
    // поворот уже произошёл, поэтому здесь мы не двигаем блок;
    // сама логика вращения находится в Update.
    private void OnArrowInteracted(BlockArrow _)
    {
        if (!hasArrow || !IsYellow || _moveDirection == arrow.ForwardDirection) return;

        _moveDirection = arrow.ForwardDirection;
        // _targetPosition = _rootObject.position + _moveDirection * 100f;
        _isMoving = true;
    }

    private void Update()
    {
        if (!IsYellow) return;

        // Если стрелка есть, блок всегда движется в её направлении
        if (hasArrow)
        {
            if (!_isMoving && _targetPosition == _rootObject.position)
            {
                _moveDirection = arrow.ForwardDirection;
                _isMoving = true;
            }
        }

        // Движение
        if (_isMoving)
        {
            MoveBlock();
        }
        // Гравитация (если нет стрелки)
        else if (!hasArrow)
        {
            ApplyGravity();
        }

        // Обработка буфера нажатия
        if (_hasBufferedInput)
        {
            _bufferTimer -= Time.deltaTime;

            if (_bufferTimer <= 0f)
            {
                _hasBufferedInput = false;
            }
            else if (!_isMoving && !hasArrow)
            {
                ExecutePush(_bufferedDirection);
                _hasBufferedInput = false;
            }
        }
    }

    public void Interact(Vector3 playerLookDirection, Vector3 hitPoint)
    {
        // Если стрелка есть: она сама поворачивается на 90°, после чего
        // вызывается Interacted (см. OnArrowInteracted).
        if (hasArrow)
        {
            if (arrow.AcceptsAnyPartOfBlock) arrow.Interact(hitPoint);
            return;
        }

        // Нет стрелки: толкаем блок в направлении взгляда игрока
        if (!IsYellow) return;

        Vector3 flatDir = new Vector3(playerLookDirection.x, 0, playerLookDirection.z).normalized;
        Vector3 snapDir;
        if (Mathf.Abs(flatDir.x) > Mathf.Abs(flatDir.z))
            snapDir = new Vector3(Mathf.Sign(flatDir.x), 0, 0);
        else
            snapDir = new Vector3(0, 0, Mathf.Sign(flatDir.z));

        if (_isMoving)
        {
            // _bufferedDirection = snapDir;
            // _hasBufferedInput = true;
            // _bufferTimer = inputBufferTime;
        }
        else
        {
            ExecutePush(snapDir);
        }
    }

    private void ExecutePush(Vector3 direction)
    {
        _moveDirection = direction;
        _targetPosition = _rootObject.position + _moveDirection * pushDistance;
        _targetPosition = RoundVector.RoundVector3(_targetPosition,0.5f);
        _isMoving = true;
    }

    private void MoveBlock()
    {
        Vector3 halfExtents = _rootObject.localScale / 2f;
        halfExtents *= 0.95f;
        float castDistance = moveSpeed * Time.deltaTime + 0.005f;

        if (Physics.BoxCast(_rootObject.position, halfExtents, _moveDirection, out RaycastHit hit, _rootObject.rotation, Mathf.Max(castDistance, 0.01f), wallMask))
        {
            _isMoving = false;
            _targetPosition = RoundVector.RoundVector3(_rootObject.position,0.5f);

            // Важно: сохраняем базовые параметры для BlueSizeBlock
            // var blueBlock = GetComponent<BlueSizeBlock>();
            if (blueBlock != null) blueBlock.SaveBaseTransform();
            return;
        }

        if (hasArrow)
        {
            _rootObject.position += _moveDirection * moveSpeed * Time.deltaTime;
        }
        else
        {
            _rootObject.position = Vector3.MoveTowards(_rootObject.position, _targetPosition, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(_rootObject.position, _targetPosition) < 0.05f)
            {
                _rootObject.position = _targetPosition;
                _isMoving = false;

                // Важно: сохраняем новую позицию для BlueSizeBlock
                // var blueBlock = GetComponent<BlueSizeBlock>();
                if (blueBlock != null) blueBlock.SaveBaseTransform();
            }
        }
    }

    private const float GroundSkin = 0.02f;
    private readonly RaycastHit[] _groundHits = new RaycastHit[8];

    private void ApplyGravity()
    {
        // На каждом кадре смещаемся вниз на deltaTime, чтобы не проваливаться
        float step = moveSpeed * Mathf.Min(Time.deltaTime, 0.05f);

        // Ищем землю под нижней гранью блока, чтобы не проскочить
        Vector3 scale = _rootObject.localScale;
        Vector3 half = new Vector3(scale.x * 0.5f * 0.95f, 0.02f, scale.z * 0.5f * 0.95f);
        Vector3 origin = _rootObject.position + Vector3.down * (scale.y * 0.5f - GroundSkin - half.y);

        int count = Physics.BoxCastNonAlloc(origin, half, Vector3.down, _groundHits, _rootObject.rotation,
                                            step + GroundSkin, wallMask, QueryTriggerInteraction.Ignore);

        // Находим ближайшую землю: подставляем её расстояние, и блок плавно
        // останавливается на поверхности
        float fall = step;
        for (int i = 0; i < count; i++)
        {
            if (_groundHits[i].collider.transform.IsChildOf(_rootObject)) continue;
            fall = Mathf.Min(fall, Mathf.Max(0f, _groundHits[i].distance - GroundSkin));
        }

        if (fall > 0.0005f)
            _rootObject.position += Vector3.down * fall;

        // Если не падаем, цель = текущая позиция (иначе блок будет падать,
        // разрываясь от «прыжка»; см. Update)
        _targetPosition = _rootObject.position;
    }

    private void OnLoad(Vector3 target, bool isMoving, Vector3 scale, Vector3 dir)
    {
        _isMoving = isMoving;
        _targetPosition = target;
        _moveDirection = dir;
    }
}