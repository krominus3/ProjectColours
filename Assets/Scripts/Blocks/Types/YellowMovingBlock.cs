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
    [Tooltip("Включено: если до препятствия меньше pushDistance, блок вообще не двигается. "
             + "Выключено: он проедет, сколько есть места, и встанет вплотную.")]
    [SerializeField] private bool pushOnlyFullDistance = false;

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

        // Пока жёлтый блок едет, стрелку менять нельзя. Когда он не жёлтый или стоит, она вращается свободно.
        if (arrow != null) arrow.InteractionBlocked = () => IsYellow && _isMoving;
    }

    private void OnEnable()
    {
        saveBlock.onLoad += OnLoad;
    }

    private void OnDisable()
    {
        saveBlock.onLoad -= OnLoad;
    }

    private void Update()
    {
        if (!IsYellow) return;

        if (hasArrow)
        {
            Vector3 arrowDir = arrow.ForwardDirection;

            if (_isMoving)
            {
                _moveDirection = arrowDir;
            }
            else if (FreeDistance(arrowDir, RestartCheckDistance) > MinPushTravel)
            {
                _moveDirection = arrowDir;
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
        // вызывается Interacted. Блок подхватит новое направление в Update.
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
        float free = FreeDistance(direction, pushDistance);

        if (pushOnlyFullDistance && free < pushDistance - 0.001f) return;
        if (free < MinPushTravel) return; // упёрлись, двигаться некуда

        _moveDirection = direction;
        _targetPosition = _rootObject.position + _moveDirection * free;
        _isMoving = true;
    }

    private const float PushSkin = 0.02f;
    private const float MinPushTravel = 0.01f;
    private const float RestartCheckDistance = 0.05f; // сколько места должно быть, чтобы стоящий блок со стрелкой тронулся
    private readonly RaycastHit[] _castHits = new RaycastHit[16];

    private float FreeDistance(Vector3 direction, float maxDistance)
    {
        // Бокс чуть меньше блока, чтобы боковые касания (соседний блок, пол) не считались препятствием
        Vector3 half = Vector3.Max(_rootObject.localScale * 0.5f - Vector3.one * PushSkin, Vector3.one * 0.01f);

        int count = Physics.BoxCastNonAlloc(_rootObject.position, half, direction, _castHits, _rootObject.rotation,
                                            maxDistance + PushSkin, wallMask, QueryTriggerInteraction.Ignore);

        float free = maxDistance;
        for (int i = 0; i < count; i++)
        {
            if (_castHits[i].collider.transform.IsChildOf(_rootObject)) continue;
            // бокс меньше блока на PushSkin, поэтому вычитаем его: блок встанет вплотную
            free = Mathf.Min(free, Mathf.Max(0f, _castHits[i].distance - PushSkin));
        }
        return free;
    }

    // Движение к цели при толкании (без стрелки). Идёт строго до _targetPosition.
    private void MovePush()
    {
        float remaining = Vector3.Distance(_rootObject.position, _targetPosition);
        if (remaining <= 0.0005f)
        {
            FinishPush();
            return;
        }

        float step = Mathf.Min(moveSpeed * Time.deltaTime, remaining);

        // Проверяем только отрезок этого кадра: так динамическое препятствие (игрок) останавливает блок,
        // а стена, к которой блок едет вплотную, не обрывает движение за несколько сантиметров до цели
        float free = FreeDistance(_moveDirection, step);
        if (free < step - 0.0005f)
        {
            _rootObject.position += _moveDirection * free;
            FinishPush();
            return;
        }

        _rootObject.position = Vector3.MoveTowards(_rootObject.position, _targetPosition, step);
        if (Vector3.Distance(_rootObject.position, _targetPosition) <= 0.0005f)
        {
            _rootObject.position = _targetPosition;
            FinishPush();
        }
    }

    private void FinishPush()
    {
        _isMoving = false;
        _targetPosition = _rootObject.position;

        // Важно: сохраняем новую позицию для BlueSizeBlock
        if (blueBlock != null) blueBlock.SaveBaseTransform();
    }

    private void MoveBlock()
    {
        if (hasArrow) MoveWithArrow();
        else MovePush();
    }

    // Движение со стрелкой: едем по направлению стрелки, пока не упрёмся в твёрдое препятствие
    private void MoveWithArrow()
    {
        float step = moveSpeed * Time.deltaTime;

        float free = FreeDistance(_moveDirection, step);
        if (free < step - 0.0005f)
        {
            _rootObject.position += _moveDirection * free; // встаём вплотную к препятствию
            FinishPush();
            return;
        }

        _rootObject.position += _moveDirection * step;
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