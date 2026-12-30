using System.Linq;
using UnityEngine;

public class SavePlayer : MonoBehaviour
{
    [SerializeField] private PlayerLinks playerLinks;
    [SerializeField] private LensData[] lenses = new LensData[3];
    [SerializeField] private BPlayerLensInput lensInput;
    private PlayerData playerData = new PlayerData();
    public PlayerData PlayerData => playerData;

    private void Awake()
    {
        if(playerLinks == null) transform.GetComponent<PlayerLinks>();
    }

    public void SaveData()
    {
        playerData.Position = transform.position;
        playerData.Rotation = transform.rotation;
        playerData.CameraPitch = playerLinks.CameraControl._xRotation;
        playerData.Has2Jump = playerLinks.Movement.HasExtraJump;
        playerData.HasDash = playerLinks.Dash.HasDash;
        playerData.Lenses = playerLinks.Inventory._equipped.Where(lens => lens != null).Select(lens => lens.type).ToList();
        playerData.UnlockedLenses = playerLinks.Inventory.UnlockedLenses;
    }

    public void LoadData(PlayerData playerData)
    {
        playerLinks.CharacterController.enabled = false;
        playerLinks.transform.position = playerData.Position;
        playerLinks.transform.rotation = playerData.Rotation;
        playerLinks.CameraControl._xRotation = playerData.CameraPitch;
        playerLinks.CharacterController.enabled = true;
        playerLinks.CharacterController.Move(Vector3.zero);
        playerLinks.Movement.ResetVerticalVelocity();
        if(playerData.Has2Jump) playerLinks.Movement.AddExtraJump();
        if(playerData.HasDash) playerLinks.Dash.AddDash();
        playerLinks.Inventory.ClearAll();
        foreach(var lens in playerData.Lenses)
        {
            playerLinks.Inventory.Equip(GetLens(lens));
        }
        foreach(var lens in playerData.UnlockedLenses)
        {
            playerLinks.Inventory.UnlockLens(lens.Key,lens.Value);
        }
    }

    private LensData GetLens(LensType type) => type switch
    {
        LensType.Red => lenses[0],
        LensType.Green => lenses[1],
        LensType.Blue => lenses[2],
        _ => null
    };
}
