using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneController
{
    public enum SceneType
    {
        Main,
        Free,
        Track,
        Practice,
        None
    }

    public static void ChangeScene(SceneType type)
    {
        if (type == SceneType.None) return;
        SceneManager.LoadScene((int)type);
    }
}
