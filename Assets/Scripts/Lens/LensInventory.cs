using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LensInventory : MonoBehaviour
{
    [SerializeField] private LensMixTable mixTable;

    public readonly List<LensData> _equipped = new();
    public event Action<LensType> OnLensChanged;

    public LensType CurrentColor { get; private set; } = LensType.None;
    public LensMixTable MixTable => mixTable;

    private void Awake()
    {
        if (mixTable == null)
        {
            Debug.LogError("Не подключена таблица смешивания в LensInventory!");
        }
    }

    public void Equip(LensData lens)
    {
        AudioManager.Instance.PlaySound("LensOn");
        if (_equipped.Contains(lens)) return;


        _equipped.Add(lens);
        Recalculate();
    }

    public void Unequip(LensData lens)
    {
        AudioManager.Instance.PlaySound("LensOff");
        if (_equipped.Remove(lens))
        {
            Recalculate();
        }
    }

    public bool IsEquipped(LensData l) => _equipped.Contains(l);

    public void ClearAll()
    {
        _equipped.Clear();
        Recalculate();
    }

    private void Recalculate()
    {
        if (mixTable == null) return;

        var types = new List<LensType>();
        foreach (var l in _equipped) types.Add(l.type);

        CurrentColor = mixTable.MixAll(types);

        OnLensChanged?.Invoke(CurrentColor);
    }

    //Lenses Unlock logic

    public event Action<LensType,bool> LensUnlocked;

    private Dictionary<LensType,bool> unlockedLenses = new Dictionary<LensType,bool>()
    {
        { LensType.Red, false},
        { LensType.Green, false},
        { LensType.Blue, false},
    };
    public Dictionary<LensType,bool> UnlockedLenses => unlockedLenses;

    public void UnlockLens(LensType type, bool isUnlocked)
    {
        unlockedLenses[type] = isUnlocked;
        LensUnlocked(type,isUnlocked);
    }
}

[Serializable]
public class UnlockedLenses
{
    public LensType lens;
    public bool isUnlocked;
}