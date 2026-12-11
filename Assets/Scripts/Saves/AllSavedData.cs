using System;
using System.Linq;

[Serializable]
public class AllSavedData
{
    public PlayerData[] players;
    public BlockData[] blocks;

    public void ActualizeSave(Game game)
    {
        foreach (SavePlayer player in game.Players)
            player.SaveData();
        foreach (SaveBlock block in game.Blocks)
            block.SaveData();
        players = game.Players.Select(player => player.PlayerData).ToArray();
        blocks = game.Blocks.Select(block => block.BlockData).ToArray();
    }
}