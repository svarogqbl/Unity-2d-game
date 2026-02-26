using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI : MonoBehaviour
{

    public GameObject menu_Canvas;
    public GameObject lvlCollection_Canvas;

    // Start is called before the first frame update
    void Awake()
    {
        Save.LoadFile();
        ChangeLang.SetLang();
        if (GameObject.Find("MainMenu") != null)
        {
            ChangeLang.ChangeLanguage();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    //нажатие на кнопку меню
    public void OnMenuBtn()
    {
        menu_Canvas.SetActive(!menu_Canvas.activeSelf);
    }

    public void OnExitBtn()
    {
        Application.Quit();
    }

    public void OnMainMenuBtn()
    {
        SceneManager.LoadSceneAsync("MainMenu");
        Save.SaveFile();
    }





    //Кнопки в главном меню

    public void OnSelect_lvlBtn()
    {
        menu_Canvas.SetActive(!menu_Canvas.activeSelf);
        lvlCollection_Canvas.SetActive(!menu_Canvas.activeSelf);
        LoadSet();
    }

    public void OnLoad_lvlBtn(string lvlName)
    {
        Scenes.Load("LevelScene", "lvl", lvlName);
    }



    //Загрузка времени зптраченное на уровнях
    void LoadSet()
    {
        Text[] texts;
        GameObject[] lvlButts = GameObject.FindGameObjectsWithTag("LvlButt");
        foreach (GameObject lvl in lvlButts)
        {
            texts = lvl.GetComponentsInChildren<Text>();
            if (GameData.levels.ContainsKey(texts[0].text))
            {
                texts[1].text = TimeFormater(GameData.levels[texts[0].text].currentTimePlayed);
            }
        }
    }

    string TimeFormater(int mil)
    {
        TimeSpan time = TimeSpan.FromSeconds(mil);
        return time.ToString(@"m\:ss");
    }
}
