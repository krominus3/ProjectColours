using System.Linq;
using UnityEngine;

public class BlockVisibilityManager : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LensInventory inventory;
    [SerializeField] private Collider player;

    [Header("Настройки производительности")]
    [Tooltip("Как часто проверять видимость (в секундах). 0.1 = 10 раз в секунду.")]
    [SerializeField] private float updateInterval = 0.1f;

    private float _timer;

    private void Awake()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (inventory == null) inventory = FindAnyObjectByType<LensInventory>();

        if (player == null)
        {
            var pc = FindAnyObjectByType<PlayerMovement>();
            if (pc != null) player = pc.transform.GetComponent<Collider>();
        }
    }

    private void Update()
    {
        if (playerCamera == null || inventory == null) return;

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;
        _timer = updateInterval;

        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        LensType currentLens = inventory.CurrentColor;

        foreach (var block in ColoredBlock.AllBlocks)
        {
            if (block == null) continue;

            if (block._rend.isVisible)
                block.ReactToLens(currentLens);
            else
                block.ResetToBaseState();
        }
    }

    private bool IsPlayerInside(ColoredBlock block)
    {
        if (player == null) return false;

        Bounds blockBounds = block.GetBounds();
        Bounds playerBounds = player.bounds;
        playerBounds.Expand(-0.05f);

        return blockBounds.Intersects(playerBounds);
    }
}