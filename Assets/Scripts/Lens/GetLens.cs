using System.Collections.Generic;
using UnityEngine;

public class GetLens : MonoBehaviour
{
    [SerializeField] private LensType lens;
    [SerializeField] private LensInventory inventory;
    [SerializeField] private Dictionary<LensType,Color> colors = new Dictionary<LensType,Color>()
    {
        {LensType.None, new Color32(255,255,255,255)},
        {LensType.Red, new Color32(240,57,40,255)},
        {LensType.Green, new Color32(79,171,84,255)},
        {LensType.Blue, new Color32(65,62,155,255)}
    };
    [SerializeField] private SpriteRenderer sprite;
    
    public void UnlockLens()
    {
        inventory.UnlockLens(lens,true);
    }
    void OnValidate()
    {
        sprite.color = colors.GetValueOrDefault(lens);
    }
}
