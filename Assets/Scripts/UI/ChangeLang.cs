using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeLang : MonoBehaviour
{
    public static void ChangeLanguage()
    {
        if (Lean.Localization.LeanLocalization.CurrentLanguage == "English")
        {
            ChangeAlpha(GameObject.Find("RusBtn"), 0.5f);
            ChangeAlpha(GameObject.Find("EngBtn"), 1f);
            GameData.setting.lang = "en";
        }
        else
            if (Lean.Localization.LeanLocalization.CurrentLanguage == "Russian")
        {
            ChangeAlpha(GameObject.Find("EngBtn"), 0.5f);
            ChangeAlpha(GameObject.Find("RusBtn"), 1f);
            GameData.setting.lang = "ru";
        }
        Save.SaveFile();
    }

    public static void SetLang()
    {
        switch (GameData.setting.lang)
        {
            case "ru":
                Lean.Localization.LeanLocalization.CurrentLanguage = "Russian";
                break;
            case "en":
                Lean.Localization.LeanLocalization.CurrentLanguage = "English";
                break;
        }
    }

    static void ChangeAlpha(GameObject obj, float alpha)
    {
        Image f;
        Color c;
        f = obj.GetComponent<Image>();
        c = f.color;
        c.a = alpha;
        f.color = c;
    }

}
