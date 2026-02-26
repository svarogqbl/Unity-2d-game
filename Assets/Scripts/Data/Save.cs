using System;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public static class Save
{
    static string pathGame = Application.persistentDataPath + "/gamesave.save";
    static string pathSet = Application.persistentDataPath + "/setting.save";

    public static void SaveFile()
    {
        SaveF(pathGame);
        SaveF(pathSet);
    }

    static void SaveF(string path)
    {
        FileStream file = File.Create(path);
        BinaryFormatter bf = new BinaryFormatter();
        if (path == pathGame)
        {
            bf.Serialize(file, GameData.levels);
        }
        else
            bf.Serialize(file, GameData.setting);
        file.Close();
    }

    public static void LoadFile()
    {
        LoadF(pathGame);
        LoadF(pathSet);
    }
    static void LoadF(string path)
    {
        if (File.Exists(path))
        {
            FileStream fs = new FileStream(path, FileMode.Open);
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                if (path == pathGame)
                {
                    GameData.levels = (Dictionary<string, GameData.scLvl>)formatter.Deserialize(fs);
                }
                else
                    GameData.setting = (GameData.stSet)formatter.Deserialize(fs);
            }
            catch (Exception e)
            {
                Debug.Log("Failed to deserialize. Reason: " + e.Message);
                throw;
            }
            fs.Close();
        }
        else
        {
            GameData.DefaultSet();
            SaveFile();
        }
    }
}
