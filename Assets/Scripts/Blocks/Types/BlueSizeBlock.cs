using UnityEngine;

/// <summary>
/// Синий блок: меняет размер блока.
/// Grow   — увеличивается в размерах в свободную сторону, пока не упрётся в стену.
/// Shrink — уменьшается до 1/4 в сторону ближайшей поверхности
///          (если поверхность касается его, то в неё и в стену).
/// Масштаб считается вручную (не анимацией), база = localScale (при 1x1x1).
/// </summary>
public class BlueSizeBlock : MonoBehaviour
{
    public enum SizeMode { Grow, Shrink }

    [Header("Режим работы")]
    [Tooltip("Используется, только если нет группы стрелок размера (SizeArrowGroup). " +
             "Grow = растёт в сторону свободного места. Shrink = уменьшается до 1/4 в ближайшую стену.")]
    [SerializeField] private SizeMode mode = SizeMode.Grow;

    [Header("Стрелка")]
    [Tooltip("Группа стрелок размера (SizeArrowGroup). Если нет, берётся из корня блока автоматически. " +
             "Стрелка наружу = Grow, внутрь = Shrink.")]
    [SerializeField] private SizeArrowGroup arrowGroup;

    [Header("Рост")]
    [Tooltip("Максимальный множитель размера (при превышении не растёт дальше).")]
    [SerializeField] private float maxGrowMultiplier = 2f;

    [Header("Ограничение")]
    [SerializeField] private float minScaleMultiplier = 0.25f;

    [Header("Скорость")]
    [Tooltip("Чем больше, тем быстрее (3 = примерно 0.33 сек).")]
    [SerializeField] private float changeSpeed = 3f;

    [Header("Стены")]
    [SerializeField] private LayerMask wallMask = ~0;
    [Tooltip("Небольшой зазор, чтобы блок не застревал в стене, а останавливался, приближаясь.")]
    [SerializeField] private float skin = 0.02f;
    [Tooltip("Допустимое касание стеной при уменьшении (для определения).")]
    [SerializeField] private float touchTolerance = 0.05f;
    
    [Header("Ссылки")]
    [SerializeField] private SaveBlock saveBlock;

    private ColoredBlock _block;
    private Transform _root;

    // Базовые значения блока (до первого изменения)
    private Vector3 _baseScale;
    public Vector3 _BaseScale => _baseScale;
    private Vector3 _basePosition;
    public Vector3 _BasePosition => _basePosition;
    private bool _modified;          // true, если блок изменён от базового (нужно для возврата)

    // Анимация
    private Vector3 _startScale, _startPos;
    private Vector3 _targetScale, _targetPos;
    private float _progress = 1f;

    private bool _wasBlue;

    private readonly Collider[] _overlapBuf = new Collider[32];
    private readonly RaycastHit[] _hitBuf = new RaycastHit[32];

    // Текущий режим: если есть группа стрелок размера и она включена
    // (наружу = Grow, внутрь = Shrink), иначе берётся mode.
    private SizeMode CurrentMode =>
        arrowGroup != null ? (arrowGroup.IsOutward ? SizeMode.Grow : SizeMode.Shrink) : mode;

    private void Awake()
    {
        _block = GetComponentInParent<ColoredBlock>();
        _root = _block != null ? _block.transform : transform;

        if (arrowGroup == null)
            arrowGroup = _root.GetComponentInChildren<SizeArrowGroup>(true);

        SaveBaseTransform();

        saveBlock.onLoad += OnLoad;
    }

    private void OnEnable()
    {
        if (arrowGroup != null) arrowGroup.Changed += OnArrowModeChanged;
        saveBlock.onLoad += OnLoad;
    }

    private void OnDisable()
    {
        if (arrowGroup != null) arrowGroup.Changed -= OnArrowModeChanged;
        saveBlock.onLoad -= OnLoad;
    }

    // Вызов при переключении стрелки. Пересчитываем при смене режима;
    // если блок сейчас синий и режим изменился — начинаем заново.
    private void OnArrowModeChanged(bool outward)
    {
        Recalculate();
    }

    /// <summary>
    /// Запоминает базовые размеры и позицию при инициализации.
    /// Вызывается из YellowMovingBlock после перемещения. Если блок уже изменён, игнорируется.
    /// </summary>
    public void SaveBaseTransform()
    {
        if (_modified) return;
        _baseScale = _root.localScale;
        _basePosition = _root.position;
    }

    /// <summary>
    /// Пересчитывает эффект, если блок синий, иначе ничего
    /// (например, стрелка сдвинулась). Нужно вызывать после сдвига блока.
    /// </summary>
    public void Recalculate()
    {
        if (_wasBlue) StartBlueEffect();
    }

    private void Update()
    {
        if (_block == null) return;

        bool isBlue = _block.currentColor == LensType.Blue;
        if (isBlue != _wasBlue)
        {
            _wasBlue = isBlue;
            if (isBlue) StartBlueEffect();
            else StartReturn();
        }

        Animate();
    }

    // ---------- Эффект синего ----------

    private void StartBlueEffect()
    {
        // Запоминаем базовые значения только если блок ещё не был "изменён".
        // Это же используется при повторном старте эффекта.
        if (!_modified)
        {
            SaveBaseTransform();
            _modified = true;
        }

        Vector3 newScale, newPos;
        if (CurrentMode == SizeMode.Grow) CalculateGrow(out newScale, out newPos);
        else CalculateShrink(out newScale, out newPos);

        BeginTransition(newScale, newPos);
    }

    private void StartReturn()
    {
        if (!_modified) return;
        BeginTransition(_baseScale, _basePosition);
    }

    private void BeginTransition(Vector3 scale, Vector3 pos)
    {
        _startScale = _root.localScale;
        _startPos = _root.position;
        _targetScale = scale;
        _targetPos = pos;
        _progress = 0f;
    }

    private void Animate()
    {
        if (_progress >= 1f) return;

        _progress = Mathf.Min(1f, _progress + Time.deltaTime * changeSpeed);
        float t = Mathf.SmoothStep(0f, 1f, _progress);

        _root.localScale = Vector3.Lerp(_startScale, _targetScale, t);
        _root.position = Vector3.Lerp(_startPos, _targetPos, t);

        if (_progress >= 1f && !_wasBlue)
            _modified = false; // возврат к базовым значениям завершён
    }

    // ---------- Рост ----------

    private void CalculateGrow(out Vector3 outScale, out Vector3 outPos)
    {
        outScale = _baseScale;
        outPos = _basePosition;

        float maxK = maxGrowMultiplier;
        if (maxK <= 1.001f) return;

        // По каждому из трёх направлений считаем свободное место в плюс и минус.
        // Доля свободного места определяет, куда смещается центр при росте:
        // больше свободно -> туда больше смещение, чтобы блок не упёрся в стену;
        // свободно с двух сторон -> центр остаётся.
        Vector3 shareToPos = Vector3.zero;
        for (int axis = 0; axis < 3; axis++)
        {
            float maxExtra = _baseScale[axis] * (maxK - 1f);
            float freePos = FreeDistance(_basePosition, _baseScale, axis, +1f, maxExtra);
            float freeNeg = FreeDistance(_basePosition, _baseScale, axis, -1f, maxExtra);
            float sum = freePos + freeNeg;
            shareToPos[axis] = sum > 0.0001f ? freePos / sum : 0.5f;
        }

        Vector3 CenterFor(float k)
        {
            Vector3 c = _basePosition;
            for (int axis = 0; axis < 3; axis++)
            {
                float extra = _baseScale[axis] * (k - 1f);
                c[axis] += extra * (2f * shareToPos[axis] - 1f) * 0.5f;
            }
            return c;
        }

        // Ищем максимальный множитель k, при котором блок ещё ни во что не упирается.
        float bestK;
        if (Fits(CenterFor(maxK), _baseScale * maxK))
        {
            bestK = maxK;
        }
        else
        {
            float lo = 1f, hi = maxK;
            for (int i = 0; i < 10; i++)
            {
                float mid = (lo + hi) * 0.5f;
                if (Fits(CenterFor(mid), _baseScale * mid)) lo = mid;
                else hi = mid;
            }
            bestK = lo;
        }

        outScale = _baseScale * bestK;
        outPos = CenterFor(bestK);
    }

    // ---------- Уменьшение ----------

    private void CalculateShrink(out Vector3 outScale, out Vector3 outPos)
    {
        Vector3 newScale = _baseScale * minScaleMultiplier;
        Vector3 newPos = _basePosition;

        // Считаем, сколько граней блока касаются поверхности
        int touches = 0;
        int touchAxis = 0;
        float touchSign = 0f;

        for (int axis = 0; axis < 3; axis++)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                if (FreeDistance(_basePosition, _baseScale, axis, s, touchTolerance) < touchTolerance)
                {
                    touches++;
                    touchAxis = axis;
                    touchSign = s;
                }
            }
        }

        // Если касание одно -> смещаемся к нему (чтобы не отрываться от стены).
        // Касание с противоположных сторон -> остаёмся на месте.
        if (touches == 1)
        {
            float shift = (_baseScale[touchAxis] - newScale[touchAxis]) * 0.5f;
            newPos[touchAxis] += touchSign * shift;
        }

        outScale = newScale;
        outPos = newPos;
    }

    // ---------- Вспомогательные ----------

    private bool IsOwn(Collider c) => c.transform.IsChildOf(_root);

    /// <summary>Проверяет, что блок заданного размера в этом месте (ни во что не упирается).</summary>
    private bool Fits(Vector3 center, Vector3 size)
    {
        Vector3 half = Vector3.Max(size * 0.5f - Vector3.one * skin, Vector3.one * 0.001f);
        int n = Physics.OverlapBoxNonAlloc(center, half, _overlapBuf, Quaternion.identity,
                                           wallMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            if (!IsOwn(_overlapBuf[i])) return false;
        }
        return true;
    }

    /// <summary>Свободное расстояние от грани блока до ближайшей поверхности в заданном направлении (не больше maxDist).</summary>
    private float FreeDistance(Vector3 pos, Vector3 size, int axis, float sign, float maxDist)
    {
        Vector3 dir = Vector3.zero;
        dir[axis] = sign;

        Vector3 half = Vector3.Max(size * 0.5f - Vector3.one * skin, Vector3.one * 0.001f);
        int n = Physics.BoxCastNonAlloc(pos, half, dir, _hitBuf, Quaternion.identity,
                                        maxDist + skin, wallMask, QueryTriggerInteraction.Ignore);

        float best = maxDist;
        for (int i = 0; i < n; i++)
        {
            if (IsOwn(_hitBuf[i].collider)) continue;
            // Если поверхность в пределах skin от грани, вычитаем skin из расстояния
            best = Mathf.Min(best, Mathf.Max(0f, _hitBuf[i].distance - skin));
        }
        return best;
    }

    private void OnLoad(Vector3 target, bool isMoving, Vector3 scale, Vector3 dir)
    {
        _baseScale = scale;
        _baseScale = _root.localScale;
        _modified = true;
    }
}