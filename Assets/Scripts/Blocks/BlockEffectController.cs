using UnityEngine;

public class BlockEffectController : MonoBehaviour
{
    [Header("Эффекты этого блока")]
    public bool hasDoubleJump = true;
    public bool hasDash = true;
    public bool hasMagnet = true;

    [Header("Задержка повторной выдачи")]
    [Tooltip("Через сколько секунд после траты двойного прыжка блок выдаст его снова (если игрок в зоне). Считается от последней траты прыжка, у любого блока.")]
    [SerializeField, Min(0f)] private float doubleJumpRegrantDelay = 0.75f;
    [Tooltip("Через сколько секунд после траты деша блок выдаст его снова (если игрок в зоне). Считается от последней траты деша, у любого блока. " +
             "Лучше не меньше длительности деша, иначе деш вернётся прямо во время рывка.")]
    [SerializeField, Min(0f)] private float dashRegrantDelay = 0.75f;

    private ColoredBlock _block;
    private Collider _trigger;

    private GameObject _player;
    private PlayerMovement _movement;
    private PlayerDash _dash;

    // Скрипты других цветов, которые включаются по цвету блока
    private CyanMagnetBlock _magnetBlock;
    private YellowMovingBlock _yellowBlock;

    private void Awake()
    {
        _block = GetComponentInParent<ColoredBlock>();
        _trigger = GetComponent<Collider>();

        _magnetBlock = GetComponent<CyanMagnetBlock>();
        // При старте выключаем магнит
        if (_magnetBlock != null) _magnetBlock.enabled = false;

        _yellowBlock = GetComponentInChildren<YellowMovingBlock>();
        if (_yellowBlock != null) _yellowBlock.enabled = false;
    }

    private void OnDisable()
    {
        if (_player != null) ReleasePlayer();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_player != null || !other.CompareTag("Player")) return;

        _player = other.gameObject;
        _movement = _player.GetComponentInParent<PlayerMovement>();
        _dash = _player.GetComponentInParent<PlayerDash>();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject != _player) return;
        ReleasePlayer();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject != _player) return;

        switch (_block.currentColor)
        {
            case LensType.Green when hasDoubleJump:
                if (_movement != null)
                {
                    _movement.IsOnGreen(true);

                    // Выдаём только если прыжка нет и после последней траты (у любого блока) прошла задержка
                    if (!_movement.HasExtraJump &&
                        Time.time - _movement.LastExtraJumpUseTime >= doubleJumpRegrantDelay)
                        _movement.AddExtraJump();
                }
                break;

            case LensType.Purple when hasDash:
                if (_dash != null)
                {
                    // Пока игрок в зоне, касание земли деш не забирает
                    _dash.NotifyInDashZone();

                    if (!_dash.HasDash &&
                        Time.time - _dash.LastDashUseTime >= dashRegrantDelay)
                        _dash.AddDash();
                }
                break;
        }
    }

    private void Update()
    {
        // Если зона выключилась, пока игрок был внутри (блок стал проходимым), OnTriggerExit может не прийти
        if (_player != null && (_trigger == null || !_trigger.enabled))
            ReleasePlayer();

        // Управляем магнитом (включаем/выключаем скрипт)
        if (_magnetBlock != null)
        {
            bool isCyan = _block.currentColor == LensType.Cyan && hasMagnet;
            if (_magnetBlock.enabled != isCyan)
                _magnetBlock.enabled = isCyan;
        }

        if (_yellowBlock != null)
        {
            bool isYellow = _block.currentColor == LensType.Yellow;
            if (_yellowBlock.enabled != isYellow)
                _yellowBlock.enabled = isYellow;
        }
    }

    private void ReleasePlayer()
    {
        if (_movement != null)
            _movement.IsOnGreen(false);

        // Деш здесь НЕ забираем: он остаётся у игрока, пока тот не коснётся земли (см. PlayerDash)
        _player = null;
        _movement = null;
        _dash = null;
    }
}