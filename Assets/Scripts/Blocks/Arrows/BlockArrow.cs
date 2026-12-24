using System;
using UnityEngine;

public abstract class BlockArrow : MonoBehaviour
{
    [Header("Состояние")]
    [Tooltip("Активна ли стрелка. Выключенная стрелка скрыта и не реагирует на взаимодействие.")]
    public bool isActive = true;

    [Header("Визуал")]
    [Tooltip("Модель стрелки. Если не задана, при выключении стрелки отключается весь её объект.")]
    [SerializeField] protected Renderer visualObject;

    // Вызывается после того, как игрок нажал на стрелку
    public event Action<BlockArrow> Interacted;
    // true — стрелка реагирует и на взаимодействие с любой частью блока, а не только на прицеливание в неё
    public virtual bool AcceptsAnyPartOfBlock => false;

    protected virtual void Start()
    {
        UpdateVisibility();

        if (!AcceptsAnyPartOfBlock && GetComponentInChildren<Collider>(true) == null)
            Debug.LogWarning($"[{name}] у стрелки нет коллайдера: в неё нельзя прицелиться. " +
                             "Добавь BoxCollider (Is Trigger), чуть выступающий над гранью блока.", this);
    }

    //Включить или выключить стрелку (например, из переключателя)
    public void SetActive(bool state)
    {
        isActive = state;
        UpdateVisibility();
    }

    protected void UpdateVisibility()
    {
        if (visualObject != null)
        {
            visualObject.enabled = isActive;
            visualObject.gameObject.SetActive(isActive);
        }
        else
        {
            gameObject.SetActive(isActive);
            gameObject.GetComponent<Renderer>().enabled = isActive;
        }
    }

    public Func<bool> InteractionBlocked;

    //Нажатие игрока на стрелку
    public void Interact(Vector3 hitPoint)
    {
        AudioManager.Instance.PlaySound("OnUse");
        if (!isActive) return;
        if (InteractionBlocked != null && InteractionBlocked()) return;
        OnInteract(hitPoint);
        Interacted?.Invoke(this);
    }

    protected virtual void OnInteract(Vector3 hitPoint) { }
}