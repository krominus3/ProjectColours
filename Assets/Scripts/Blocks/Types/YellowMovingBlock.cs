using System;
using System.Reflection;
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

    private CharacterController _playerController;
    private bool _playerSearched;

    private readonly Collider[] _riderHits = new Collider[16];
    private readonly YellowMovingBlock[] _riderBuffer = new YellowMovingBlock[8];
    private int _riderCount;

    // Проверка, есть ли активная стрелка
    private bool hasArrow => arrow != null && arrow.isActive;
    public bool HasArrow => hasArrow;

    private bool IsYellow => _block == null || _block.currentColor == LensType.Yellow;

    public Vector3 _TargetPosition => _targetPosition;
    public bool _IsMoving => _isMoving;

    private void Awake()
    {
        wallMask = ~LayerMask.GetMask("Ignore Raycast");

        _block = GetComponentInParent<ColoredBlock>();
        _rootObject = _block != null ? _block.transform : transform;
        _targetPosition = _rootObject.position;

        // Блок двигается через transform в Update, поэтому интерполяция Rigidbody только мешает:
        // она перезаписывает transform и портит расчёт сдвига для MovingPlatform (игрок «едет» на блоке).
        var rb = _rootObject.GetComponent<Rigidbody>();
        if (rb != null) rb.interpolation = RigidbodyInterpolation.None;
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
        saveBlock.onLoad -= OnLoad;
    }

    private void Update()
    {
        if (!IsYellow) return;

        // Если стрелка есть, жёлтый блок всегда едет туда, куда она смотрит.
        // Направление берём из стрелки каждый кадр: так блок, ставший жёлтым, сразу поедет в новую сторону
        // (стрелку могли повернуть, пока он не был жёлтым), а остановившийся у препятствия
        // сам тронется, как только появится место.
        if (hasArrow)
        {
            Vector3 arrowDir = arrow.ForwardDirection;

            if (_isMoving)
            {
                _moveDirection = arrowDir;
            }
            else if (ClearDistance(arrowDir, RestartCheckDistance) > MinPushTravel)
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

        snapDir = VectorPlus.MaxStat(playerLookDirection,true).normalized;

        // if (Mathf.Abs(flatDir.x) > Mathf.Abs(flatDir.z))
        //     snapDir = new Vector3(Mathf.Sign(flatDir.x), 0, 0);
        // else
        //     snapDir = new Vector3(0, 0, Mathf.Sign(flatDir.z));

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

    // Толкание без стрелки: цель = текущая позиция + ровно pushDistance в выбранную сторону.
    // Никакого округления по сетке: блоки в сценах стоят не на сетке, и округление давало сдвиг 0.87–1.12 вместо 1.
    // Свободное место проверяем заранее, так что блок не останавливается «чуть-чуть не доехав».
    private void ExecutePush(Vector3 direction)
    {
        float free = ClearDistance(direction, pushDistance);

        if (pushOnlyFullDistance && free < pushDistance - 0.001f) return;
        if (free < MinPushTravel) return; // упёрлись, двигаться некуда

        _moveDirection = direction;
        _targetPosition = _rootObject.position + _moveDirection * free;
        _isMoving = true;
    }

    private const float PushSkin = 0.01f;
    private const float MinPushTravel = 0.01f;
    private const float PlayerGap = 0.1f; // зазор между блоком и игроком: вплотную CharacterController с крошечным skinWidth «залипает»
    private const float RestartCheckDistance = 0.05f; // сколько места должно быть, чтобы стоящий блок со стрелкой тронулся
    private readonly RaycastHit[] _castHits = new RaycastHit[16];

    /// <summary>
    /// Сколько блок может пройти по direction (не больше maxDistance), пока не упрётся в твёрдое препятствие.
    /// Триггеры (большие Trigger соседних блоков, коллайдеры стрелок и т.п.) и свои коллайдеры не считаются.
    /// </summary>
    private float FreeDistance(Vector3 direction, float maxDistance)
    {
        // Бокс чуть меньше блока, чтобы боковые касания (соседний блок, пол) не считались препятствием
        Vector3 half = Vector3.Max(_rootObject.localScale * 0.5f - Vector3.one * PushSkin, Vector3.one * 0.01f);

        int count = Physics.BoxCastNonAlloc(_rootObject.position, half, direction, _castHits, _rootObject.rotation,
                                            maxDistance, wallMask, QueryTriggerInteraction.Ignore);

        float free = maxDistance;
        for (int i = 0; i < count; i++)
        {
            if (_castHits[i].collider.transform.IsChildOf(_rootObject)) continue;
            // бокс меньше блока на PushSkin, поэтому вычитаем его: к стене блок встанет вплотную,
            // а от игрока остановится с небольшим зазором
            float gap = _castHits[i].collider is CharacterController ? PlayerGap : 0f;
            free = Mathf.Min(free, Mathf.Max(0f, _castHits[i].distance - PushSkin - gap));
        }
        return free;
    }

    /// <summary>
    /// Один шаг движения блока. Возвращает, на сколько блок реально сдвинулся (0 — двигаться нельзя).
    /// Блок никогда не заходит в игрока: ни в стену, ни в пол, ни в потолок его не затолкнуть.
    /// </summary>
    private float TryStep(Vector3 direction, float step)
    {
        Physics.SyncTransforms();

        float move = ClearDistance(direction, step);
        if (move <= 0f) return 0f;

        // Собираем «пассажиров» ДО сдвига: их коллайдеры ещё точно над блоком
        GatherRiders();

        Vector3 delta = direction * move;
        _rootObject.position += delta;
        Physics.SyncTransforms();

        // Везём пассажиров вместе с собой
        for (int i = 0; i < _riderCount; i++)
            _riderBuffer[i].MoveAsRider(delta);

        return move;
    }

    private void GatherRiders()
    {
        if (!hasArrow) return;
        _riderCount = 0;

        Vector3 scale  = new Vector3(0.1f,1,0.1f);
        Vector3 center = _rootObject.position + Vector3.up * (scale.y * 0.5f);
        Vector3 half   = new Vector3(scale.x * 0.49f, 0.15f, scale.z * 0.49f);

        // Collide, а не Ignore: у блоков коллайдер может быть триггером.
        // Свои коллайдеры и корень того же блока отфильтруем в цикле.
        int count = Physics.OverlapBoxNonAlloc(center, half, _riderHits,
                                            _rootObject.rotation, ~0,
                                            QueryTriggerInteraction.Collide);

        float ourTop = _rootObject.position.y + scale.y * 0.5f;

        for (int i = 0; i < count && _riderCount < _riderBuffer.Length; i++)
        {
            Collider col = _riderHits[i];
            if (col == null) continue;
            if (col.transform.IsChildOf(_rootObject)) continue;   // свой же коллайдер

            // Ищем корень блока через ColoredBlock — так работает независимо от того,
            // на каком объекте висит YellowMovingBlock (корень или ребёнок).
            ColoredBlock otherRoot = col.GetComponentInParent<ColoredBlock>();
            if (otherRoot == null || otherRoot == _block) continue;

            // Только то, что реально стоит сверху:
            //  * центр выше верхней грани,
            //  * по XZ почти совпадает (отсекает высокие столбы сбоку).
            if (otherRoot.transform.position.y < ourTop) continue;
            Vector3 flat = otherRoot.transform.position - _rootObject.position;
            flat.y = 0f;
            if (flat.magnitude > Mathf.Max(scale.x, scale.z) * 0.6f) continue;

            // Сам компонент YellowMovingBlock может быть на корне или на любом ребёнке
            YellowMovingBlock other = otherRoot.GetComponentInChildren<YellowMovingBlock>(true);
            if (other == null || other == this) continue;

            bool dup = false;
            for (int j = 0; j < _riderCount; j++)
                if (_riderBuffer[j] == other) { dup = true; break; }
            if (dup) continue;

            _riderBuffer[_riderCount++] = other;
        }
    }

    public void MoveAsRider(Vector3 delta)
    {
        if (hasArrow) return;              // верхний со стрелкой сам себе хозяин

        float dist = delta.magnitude;
        if (dist < 1e-5f) return;

        TryStep(delta / dist, dist);
        _targetPosition = _rootObject.position;
    }

    /// <summary>
    /// Сколько блок может пройти по direction (не больше maxDistance): учитывает и стены (физические запросы),
    /// и игрока (прямой геометрический расчёт, см. ClampByPlayer).
    /// </summary>
    private float ClearDistance(Vector3 direction, float maxDistance)
    {
        float free = FreeDistance(direction, maxDistance);
        return free > 0f ? ClampByPlayer(direction, free) : 0f;
    }

    // ---------- Защита игрока ----------
    // Игрок (CharacterController) не умеет сам отходить от движущегося блока: если блок зашёл в его капсулу,
    // при следующем движении игрока физика «выплёвывает» его в произвольную сторону (через стену, пол, потолок).
    // Поэтому положение игрока берём напрямую из его CharacterController (оно всегда актуально, в отличие
    // от физических запросов) и не даём блоку войти в капсулу.


    private bool TryGetPlayerCapsule(out Vector3 top, out Vector3 bottom, out float radius)
    {
        top = bottom = Vector3.zero;
        radius = 0f;

        if (_playerController == null && !_playerSearched)
        {
            _playerSearched = true;
            var movement = FindFirstObjectByType<PlayerMovement>();
            if (movement != null) _playerController = movement.GetComponent<CharacterController>();
        }
        if (_playerController == null || !_playerController.enabled) return false;

        Transform t = _playerController.transform;
        Vector3 scale = t.lossyScale;
        radius = _playerController.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        float height = Mathf.Max(_playerController.height * Mathf.Abs(scale.y), radius * 2f);

        Vector3 center = t.TransformPoint(_playerController.center);
        float halfSegment = height * 0.5f - radius;
        top = center + Vector3.up * halfSegment;
        bottom = center - Vector3.up * halfSegment;
        return true;
    }

    // Пересекается ли блок, стоящий в точке boxCenter, с капсулой игрока
    private bool BoxOverlapsPlayer(Vector3 boxCenter)
    {
        if (!TryGetPlayerCapsule(out Vector3 top, out Vector3 bottom, out float radius)) return false;

        // Бокс чуть меньше блока: игрок, стоящий на блоке или прижатый сбоку, пересечением не считается
        Vector3 half = Vector3.Max(_rootObject.localScale * 0.5f - Vector3.one * PushSkin, Vector3.one * 0.01f);

        // Переводим ось капсулы в систему координат блока
        Quaternion inverse = Quaternion.Inverse(_rootObject.rotation);
        Vector3 a = inverse * (top - boxCenter);
        Vector3 b = inverse * (bottom - boxCenter);

        // Расстояние от точки оси до бокса выпукло по t, поэтому минимум находим тернарным поиском
        float lo = 0f, hi = 1f;
        for (int i = 0; i < 20; i++)
        {
            float m1 = lo + (hi - lo) / 3f;
            float m2 = hi - (hi - lo) / 3f;
            if (DistanceToBox(Vector3.Lerp(a, b, m1), half) < DistanceToBox(Vector3.Lerp(a, b, m2), half)) hi = m2;
            else lo = m1;
        }

        return DistanceToBox(Vector3.Lerp(a, b, (lo + hi) * 0.5f), half) < radius;
    }

    private static float DistanceToBox(Vector3 p, Vector3 half)
    {
        float dx = Mathf.Max(Mathf.Abs(p.x) - half.x, 0f);
        float dy = Mathf.Max(Mathf.Abs(p.y) - half.y, 0f);
        float dz = Mathf.Max(Mathf.Abs(p.z) - half.z, 0f);
        return Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    /// <summary>
    /// Ограничивает шаг так, чтобы блок не вошёл в игрока и остановился с зазором PlayerGap.
    /// Зазор берётся только вперёд по движению, поэтому игрок, стоящий на блоке или сбоку от него,
    /// блоку двигаться не мешает (блок спокойно возит игрока, как платформа).
    /// </summary>
    private float ClampByPlayer(Vector3 direction, float step)
    {
        float ahead = PlayerGap + PushSkin;
        Vector3 pos = _rootObject.position;

        // На полный шаг блок до игрока не достаёт — двигаемся целиком
        if (!BoxOverlapsPlayer(pos + direction * (step + ahead))) return step;

        // Ищем, на сколько блок успеет проехать до касания с игроком
        float contact;
        if (BoxOverlapsPlayer(pos + direction * ahead))
        {
            contact = 0f; // уже впритык к игроку
        }
        else
        {
            float lo = 0f, hi = step;
            for (int i = 0; i < 10; i++)
            {
                float mid = (lo + hi) * 0.5f;
                if (BoxOverlapsPlayer(pos + direction * (mid + ahead))) hi = mid;
                else lo = mid;
            }
            contact = lo;
        }

        // Пытаемся сдвинуть игрока на оставшееся расстояние.
        // Если игрок упёрся в стену/потолок — блок едет только на столько, на сколько удалось сдвинуть.
        float remaining = step - contact;
        float pushed = TryMovePlayer(direction, remaining);
        return contact + pushed;
    }

    /// <summary>
    /// Пытается сдвинуть игрока на amount в direction через его CharacterController.
    /// Возвращает фактический сдвиг вдоль direction (0, если игрок упёрся в стену/потолок).
    /// </summary>
    private float TryMovePlayer(Vector3 direction, float amount)
    {
        if (amount <= 0f) return 0f;
        if (!TryGetPlayerCapsule(out _, out _, out _)) return 0f;

        Vector3 before = _playerController.transform.position;
        _playerController.Move(direction * amount);

        // CharacterController при столкновении скользит — берём проекцию
        // фактического сдвига на направление, чтобы блок не «уехал» дальше игрока.
        float moved = Vector3.Dot(_playerController.transform.position - before, direction);
        return Mathf.Clamp(moved, 0f, amount);
    }

    // Движение к цели при толкании (без стрелки). Идёт строго до _targetPosition.
    private void MovePush()
    {
        Vector3 toTarget = _targetPosition - _rootObject.position;
        float remaining = toTarget.magnitude;
        if (remaining <= 0.0005f)
        {
            FinishPush();
            return;
        }

        Vector3 dir = toTarget / remaining;
        float step = Mathf.Min(moveSpeed * Time.deltaTime, remaining);

        // Если шаг не удался целиком (упёрлись в стену, игрока и т.п.) — встаём на месте
        float moved = TryStep(dir, step);
        if (moved < step - 0.0005f)
        {
            FinishPush();
            return;
        }

        if (Vector3.Distance(_rootObject.position, _targetPosition) <= 0.0005f)
        {
            _rootObject.position = _targetPosition;
            Physics.SyncTransforms();
            FinishPush();
        }
    }

    private void FinishPush()
    {
        _isMoving = false;
        _targetPosition = _rootObject.position = VectorPlus.RoundVector3(_rootObject.position,0.005f);

        // Важно: сохраняем новую позицию для BlueSizeBlock
        if (blueBlock != null) blueBlock.SaveBaseTransform();
    }

    private void MoveBlock()
    {
        if (hasArrow) MoveWithArrow();
        else MovePush();
    }

    // Движение со стрелкой: едем по направлению стрелки, пока не упрёмся в препятствие
    private void MoveWithArrow()
    {
        float step = moveSpeed * Time.deltaTime;

        float moved = TryStep(_moveDirection, step);
        if (moved < step - 0.0005f)
            FinishPush(); // встали вплотную к препятствию
    }

    private const float GroundSkin = 0.02f;
    private readonly RaycastHit[] _groundHits = new RaycastHit[8];

    private void ApplyGravity()
    {
        // На каждом кадре смещаемся вниз на deltaTime, чтобы не проваливаться
        float step = moveSpeed * Mathf.Min(Time.deltaTime, 0.05f);

        Physics.SyncTransforms(); // игрок мог только что сместиться: блок не должен упасть на старое место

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

        if (fall > 0f) fall = ClampByPlayer(Vector3.down, fall);

        if (fall > 0.0005f)
        {
            _rootObject.position += Vector3.down * fall;
            Physics.SyncTransforms();
        }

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