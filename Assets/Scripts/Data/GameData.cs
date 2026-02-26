using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public static class GameData
{
    [System.Serializable]
    public struct scLvl
    {
        public string nameLvl;
        public int numStars;
        public int currentTimePlayed;
    }
    static public Dictionary<string, scLvl> levels;

    [System.Serializable]
    public struct stSet
    {
        public string lang;
    }
    public static stSet setting;

    public static void SaveLvl(string kLvl, int star, int time)
    {
        //Если уровня нет - добавить, если есть - заменить
        if (GameData.levels == null)
        {
            levels = new Dictionary<string, scLvl>();
        }

        scLvl value;
        value.nameLvl = kLvl;
        value.numStars = star;
        value.currentTimePlayed = time;

        if (GameData.levels.ContainsKey(kLvl))
        {
            if (time >= levels[kLvl].currentTimePlayed)
                return;
            GameData.levels.Remove(kLvl);
        }
        GameData.levels.Add(kLvl, value);

    }

    public static void DefaultSet()
    {
        SaveLvl("1-1", 0, 0);
        setting.lang = "en";
    }
}
