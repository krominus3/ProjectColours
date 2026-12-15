using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JumpSlotUI : MonoBehaviour
{
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private Image slot;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text toolTip;

    [Header("Colours")]
    [SerializeField] private UIColorsData uiColors;

    private void Awake()
    {
        if (slot == null) slot = GetComponent<Image>();
        if (icon == null) Debug.LogError("No icon assigned");
        if (movement == null) movement = FindAnyObjectByType<PlayerMovement>();
    }

    private void OnEnable()
    {
        if (movement != null) movement.OnExtraJumpChanged += HandleChanged;
        Refresh(movement != null && movement.HasExtraJump);
    }

    private void OnDisable()
    {
        if (movement != null) movement.OnExtraJumpChanged -= HandleChanged;
    }

    private void HandleChanged(bool has) => Refresh(has);

    private void Refresh(bool has)
    {
        if (slot != null) slot.color = has ? uiColors.ActiveColor : uiColors.InactiveColor;
        if (icon != null) icon.color = has ? uiColors.ActiveColor : uiColors.InactiveColor;
        if (icon != null) toolTip.enabled = has;
    }
}