using System.Linq;
using UnityEngine;

public class SavePlayer : MonoBehaviour
{
    [SerializeField] private PlayerLinks playerLinks;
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
        foreach(var lens in playerData.Lenses)
        {
            // playerLinks.Inventory._equipped.Add(lens);
        }
    }
}
