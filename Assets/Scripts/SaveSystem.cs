using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveSystem 
{
    private static string fileName = "savegame.json";

    private static string GetPath() { 
        return Path.Combine(Application.persistentDataPath, fileName);
        }
    public static void Save(SaveData data)
    {

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(GetPath(),json);

        Debug.Log("Saved in:" + GetPath());
    }
    public static SaveData Load()
    { 
    string path = GetPath();
        if (!File.Exists(path))
        {
            return null;
        }
        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        return data;
    }


}