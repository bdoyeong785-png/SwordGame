using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{

    public static int level = 1;
    public static int attack = 10;
    public static int gold = 0;

    public static void Save()
    {
        PlayerPrefs.SetInt("level", level);
        PlayerPrefs.SetInt("attack", attack);
        PlayerPrefs.SetInt("gold", gold);
    }


    public static void Upgrade()
    {
        level++;
        attack = 10 + (level - 1) * 5;
    }

    public static void Reset()
    {
        level = 1;
        attack = 10;
    }
}
