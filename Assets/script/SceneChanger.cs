using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public bool rus;
    public bool math;
    PlayerInfo PlayerInfo;
    Yandex Yandex;

    public void NextLevel(int _sceneNumber)
    {
        SceneManager.LoadScene(_sceneNumber);
        
    }

    public void NextLevelrus(int _sceneNumber)
    {
        SceneManager.LoadScene(_sceneNumber);
        if (!PlayerPrefs.HasKey("rus") || !PlayerInfo.rus)
        {
            PlayerPrefs.SetInt("rus", (true ? 1 : 0));
            PlayerInfo.rus = true;
            Yandex.Save();
            rus = true;
        }
    }

    public void NextLevelmat(int _sceneNumber)
    {
        SceneManager.LoadScene(_sceneNumber);
        if (!PlayerPrefs.HasKey("mat") || !PlayerInfo.mat)
        {
            PlayerPrefs.SetInt("mat", (true ? 1 : 0));
            PlayerInfo.mat = true;
            Yandex.Save();
            math = true;
        }
    }

    public void DelAl()
    {
        PlayerPrefs.DeleteAll();
    }
}
