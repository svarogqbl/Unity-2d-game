using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scenes
{
    private static Dictionary<string, string> parameters;

    public static void Load(string scName, string pKey, string pValue)
    {
        Scenes.parameters = new Dictionary<string, string>();
        Scenes.parameters.Add(pKey, pValue);
        SceneManager.LoadSceneAsync(scName);
        LoadYourAsyncScene(scName);
    }

    static IEnumerator LoadYourAsyncScene(string scName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(scName);

        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            yield return asyncLoad;
        }
    }

    public static string GetParam(string pKey)
    {
        if (parameters == null) return "";
        return parameters[pKey];
    }
}
