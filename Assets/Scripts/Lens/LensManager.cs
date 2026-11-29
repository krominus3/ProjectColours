using UnityEngine;

public class LensManager : MonoBehaviour
{
    [SerializeField] private LensInventory inventory;
    [SerializeField] private Material fullscreenMaterial;

    private void Awake()
    {
        if (inventory == null)
        {
            Debug.LogError("Не подключен инвентарь!");
            inventory = FindAnyObjectByType<LensInventory>();
        }

        // Поставить стандарт (сброс экрана при старте)
        if (fullscreenMaterial != null)
        {
            fullscreenMaterial.SetVector("_rgba", new Vector4(0f, 0f, 0f, 1f));
        }
    }

    private void OnEnable()
    {
        if (inventory != null)
        {
            // Подписываемся на ОДНО событие
            inventory.OnLensChanged += OnLensChanged;
        }
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnLensChanged -= OnLensChanged;
        }
    }

    // Единый метод, который делает всё
    private void OnLensChanged(LensType type)
    {
        ChangeColour(type);

        //// Проходимся по заранее собранному списку
        //foreach (var block in ColoredBlock.AllBlocks)
        //{
        //    block.ReactToLens(type);
        //}
    }

    public void ChangeColour(LensType type)
    {
        if (fullscreenMaterial == null) return;

        fullscreenMaterial.SetVector("_rgba", ColorsData.Get(type));
    }
}