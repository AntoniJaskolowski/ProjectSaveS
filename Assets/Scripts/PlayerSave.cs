using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class PlayerSave : MonoBehaviour
{

    public int health = 100;
    public int coints = 0;
    // Start is called before the first frame update
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.S))
            Save();

        if (Input.GetKeyUp(KeyCode.L))
            Load();
    }
    public void Save()
    {
        SaveData data = new SaveData();
        data.health = health;
        data.coins = coints;
        data.position = new float[]
        {
            transform.position.x, transform.position.y, transform.position.z
        };
        SaveSystem.Save(data);
    }
    public void Load()
    {
        SaveData data = SaveSystem.Load();
        transform.position = new Vector3(data.position[0], data.position[1], data.position[2]);
        health = data.health;
    }

}
