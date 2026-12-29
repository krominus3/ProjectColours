using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("PlayerSettings")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float coyoteTime = 0.15f;


    [Header("InputsControllers")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;

    [Header("Platform Settings")]
    [SerializeField] private float groundCheckDistance = 0.2f; // Длина луча вниз
    [SerializeField] private LayerMask groundMask = ~0;        // Слои, которые считаем полом

    private MovingPlatform _currentPlatform;

    private Vector3 velocity;
    private bool isGrounded;
    private bool onGreen;
    private float _coyoteTimeCounter;

    // Счётчик дополнительных прыжков
    private bool _extraJump = false;

    // Время последней траты двойного прыжка. Общее для игрока: блоки, стоящие рядом,
    // не могут выдавать прыжок «по очереди» в обход задержки.
    public float LastExtraJumpUseTime { get; private set; } = -999f;

    public bool _ExtraJump
    {
        get => _extraJump;
        set
        {
            _extraJump = value;
            OnExtraJumpChanged?.Invoke(_extraJump);
        }
    }

    public event Action<bool> OnExtraJumpChanged;

    public bool HasExtraJump => _ExtraJump;

    private float _magnetActiveUntil = -1f;
    private bool IsMagnetActive => Time.time < _magnetActiveUntil;

    private void Awake()
    {
        if (controller == null)
        {
            Debug.LogWarning("Не подключен CharacterController!");
            controller = FindAnyObjectByType<CharacterController>();
        }
        if (moveAction == null || jumpAction == null)
        {
            Debug.LogError("Не подключены Input Actions!");
        }
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();

        jumpAction.action.performed += OnJumpPerformed;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
        jumpAction.action.performed -= OnJumpPerformed;
    }

    void Update()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded)
        {
            _coyoteTimeCounter = coyoteTime;
        }
        else
        {
            _coyoteTimeCounter -= Time.deltaTime;
        }

        if (isGrounded && !onGreen)
        {
            // Пока магнит активен — не прибиваем к земле, иначе он будет
            // бороться с подъёмом/отталкиванием вверх.
            if (!IsMagnetActive && velocity.y < 0) velocity.y = -2f;
            else if (IsMagnetActive) velocity.y = -2f;
            _ExtraJump = false;
        }

        CheckForPlatform();
        if (_currentPlatform != null && isGrounded)
        {
            controller.Move(_currentPlatform.DeltaPosition);
        }

        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 move = transform.right * input.x + transform.forward * input.y;

        if (move.sqrMagnitude > 1f)
            move.Normalize();

        controller.Move(move * speed * Time.deltaTime);

        // Гравитация выключена, пока магнит двигает игрока.
        if (!IsMagnetActive)
        {
            velocity.y += gravity * Time.deltaTime;
        }
        else if (velocity.y < 0f)
        {
            // Сбрасываем накопленную скорость вниз, чтобы не тянуло вниз в момент притягивания.
            velocity.y = 0f;
        }

        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);

        if ((flags & CollisionFlags.Above) != 0 && velocity.y > 0f)
            velocity.y = 0f;
    }

    public void NotifyMagnetActive()
    {
        _magnetActiveUntil = Time.time + Time.fixedDeltaTime * 2f;
    }

    private void CheckForPlatform()
    {
        // Пускаем луч вниз из центра капсулы игрока
        Vector3 origin = transform.position + controller.center;
        // Чуть-чуть не доходя до пола
        float distance = (controller.height / 2f) + groundCheckDistance;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, distance, groundMask))
        {
            // Ищем скрипт MovingPlatform на том, на чем мы стоим
            _currentPlatform = hit.collider.GetComponentInParent<MovingPlatform>();
        }
        else
        {
            _currentPlatform = null;
        }
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (_coyoteTimeCounter > 0f)
        {
            // Обычный прыжок или прыжок по койот-тайму
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            _coyoteTimeCounter = 0f;

            AudioManager.Instance.PlaySound("Jump");
        }
        else if (_ExtraJump)
        {
            // Дополнительный прыжок
            _ExtraJump = false;
            LastExtraJumpUseTime = Time.time;

            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            AudioManager.Instance.PlaySound("Jump2");
        }
    }

    // Метод, который будет вызывать зелёный блок
    public void AddExtraJump()
    {
        _ExtraJump = true;
    }

    public void IsOnGreen(bool var) => onGreen = var;

    public void ResetVerticalVelocity()
    {
        velocity.y = 0f;
    }
}