using System;
using System.Linq;

[Serializable]
public class SaveDataList
{
    // public List<SaveBlockData> blocks = new List<SaveBlockData>();
    public PlayerData[] players;

    public void ActualizeSave(Game game)
    {
        players = game.Players.Select(player => player.PlayerData).ToArray();
    }
}