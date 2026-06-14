using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public enum Scene
    {
        GameMenuScene,
        LoadingScene,
        GameScene
    }

    public static Scene TargetScene;

    public static void Load(Scene target)
    {
        TargetScene = target;
        Time.timeScale = 1;
        SceneManager.LoadScene((int)Scene.LoadingScene);
    }

    public static void LoadBack()
    {
        SceneManager.LoadScene((int)TargetScene);
    }
}
