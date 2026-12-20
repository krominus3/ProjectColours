using System;
using System.Linq;
using UnityEngine;

[Serializable]
public class LevelData
{
    public string levelName;
    public BlockData[] blocks;
}

[Serializable]
public class AllSavedData
{
    public PlayerData[] players;
    // public BlockData[] blocks;
    public LevelData[] levels;

    public void ActualizeSave(Game game)
    {
        foreach (SavePlayer player in game.Players)
            player.SaveData();
        // foreach (SaveBlock block in game.Blocks)
        //     block.SaveData();
        foreach (Level level in game.Levels)
            level.SaveData();
        players = game.Players.Select(player => player.PlayerData).ToArray();
        // blocks = game.Blocks.Select(block => block.BlockData).ToArray();
        levels = game.Levels.Select(level => level.LevelData).ToArray();
    }
}