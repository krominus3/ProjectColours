using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider))]
public class ColoredBlock : MonoBehaviour
{
    public static readonly List<ColoredBlock> AllBlocks = new List<ColoredBlock>();

    [Header("Цвета")]
    public LensType baseColor = LensType.Red;
    [HideInInspector] public LensType currentColor = LensType.Red;

    [Header("Настройки")]
    public bool makePassable = true;
    // [SerializeField] private List<GameObject> disapearingComponents = new List<GameObject>();
    // public List<GameObject> DisapearingComponents => disapearingComponents;
    [SerializeField] private DirectionArrow directionArrow;
    [SerializeField] private SizeArrowGroup sizeArrow;
    [SerializeField] private GameObject trigger;
    public DirectionArrow DirectionArrow => directionArrow;
    public SizeArrowGroup SizeArrow => sizeArrow;
    public GameObject Trigger => trigger;

    [SerializeField] private LensMixTable mixTable;
    [SerializeField] private Material[] materials;

    private Collider _col;
    public Renderer _rend;
    private GameObject _child;

    public bool isVisible;
    public PhysicButton lastButton;

    private void Awake()
    {
        _col = GetComponent<Collider>();
        _rend = GetComponent<Renderer>();
        _child = transform.GetChild(0).gameObject;
        if (mixTable == null) mixTable = FindAnyObjectByType<LensMixTable>();
    }

    private void OnEnable() => AllBlocks.Add(this);
    private void OnDisable() => AllBlocks.Remove(this);

    private void Start()
    {
        ApplyColor(baseColor, LensType.None);
    }
    void OnBecameVisible() => isVisible = true;
    void OnBecameInvisible() => isVisible = false;

    void OnBecameVisible() => isVisible = true;
    void OnBecameInvisible() => isVisible = true;
    public void ReactToLens(LensType lensColor)
    {
        LensType newColor = mixTable != null ? mixTable.Mix(baseColor, lensColor) : baseColor;
        ApplyColor(newColor, lensColor);
    }

    private void ApplyColor(LensType newColor, LensType lensColor)
    {
        currentColor = newColor;

        bool isPassable = makePassable && (lensColor == baseColor) && (lensColor != LensType.None);
        //gameObject.SetActive(!isPassable);
        _rend.material = materials[isPassable ? 1 : 0];
        if (_col != null) _col.enabled = !isPassable;
        // if (_rend != null) _rend.enabled = !isPassable;
        if (_child != null)
        {
            var childCol = _child.GetComponent<Collider>();
            if (childCol != null) childCol.enabled = !isPassable;
            var childRend = _child.GetComponent<Renderer>();
            if (childRend != null) childRend.enabled = !isPassable;
            // if (disapearingComponents != null)
            // {
            //     // скорей всего это очень сильно нагружает код, но пока не определимся с количеством внутренних компонентов будет тут.
            //     foreach (var dobj_ in disapearingComponents)
            //     {
            //         dobj_.SetActive(!isPassable);
            //     }
            // }
            if (directionArrow != null)
                directionArrow.gameObject.SetActive(!isPassable);
            if (sizeArrow != null)
                sizeArrow.gameObject.SetActive(!isPassable);
        }

        // Находим все скрипты поведения на блоке и на его дочерних объектах (для триггеров)
        var behaviors = GetComponentsInChildren<BlockBehavior>(true);
        foreach (var behavior in behaviors)
        {
            behavior.OnColorChanged(currentColor);
        }
    }

    private void OnDestroy()
    {
        if (lastButton != null) lastButton.resetDoor(transform.GetComponent<Collider>());
    }

    public Bounds GetBounds() => _rend != null ? _rend.bounds : new Bounds(transform.position, Vector3.one);
    public void ResetToBaseState() => ApplyColor(baseColor, LensType.None);
}