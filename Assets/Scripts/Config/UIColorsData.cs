using UnityEngine;

[CreateAssetMenu(fileName = "UIColorsData", menuName = "UIData/UIColorsData", order = 0)]
public class UIColorsData : ScriptableObject
{
    [SerializeField] private Color activeColor;
    [SerializeField] private Color inactiveColor;

    public Color ActiveColor => activeColor;
    public Color InactiveColor => inactiveColor;
}
