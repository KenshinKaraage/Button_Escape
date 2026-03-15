using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransor : MonoBehaviour
{
    public static SceneTransor instance;

    private void Awake()
    {
        instance = this;
    }

    public void GoToGame()
    {
        SceneManager.LoadScene("InGame");
    }

    public void GoToTitle()
    {
        SceneManager.LoadScene("Title");
    }
}
