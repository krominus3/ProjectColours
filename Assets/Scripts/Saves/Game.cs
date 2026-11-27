using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    public static Game Instance;
    private SaveDataList gameSave
    {
        get
        {
            saveData.ActualizeSave(this);
            return saveData;
        }
    }
    private SaveDataList saveData = new SaveDataList();

    public SaveDataList Save => gameSave;

    [SerializeField] private bool update;
    [SerializeField] private List<SavePlayer> players = new List<SavePlayer>();

    public IReadOnlyCollection<SavePlayer> Players => players;

    private void Awake() => Instance = this;

    private void OnValidate()
    {
        if(update)
        {
            players = new List<SavePlayer>();
            foreach(GameObject gameObject in GameObject.FindGameObjectsWithTag("Player"))
            {
                if(gameObject.GetComponent<SavePlayer>() == null) continue;
                players.Add(gameObject.GetComponent<SavePlayer>());
            }
            update = false;
        }
    }

}
