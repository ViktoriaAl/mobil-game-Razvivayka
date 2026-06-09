using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class subjcontrol : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;
    public GameObject pan, btt;
    public GameObject menu;
    public SceneChanger scene;

    PlayerInfo PlayerInfo;
    Yandex Yandex;
    
    public void OpenSubject()
    {
        
        if (PlayerPrefs.HasKey("mat") || PlayerInfo.mat)
        {
            panel1.SetActive(true);
            menu.SetActive(false);
            pan.SetActive(false);
            btt.SetActive(false);
            PlayerPrefs.DeleteKey("mat");
            PlayerInfo.mat = false;
            Yandex.Save();
        }
        else if (PlayerPrefs.HasKey("rus") || PlayerInfo.rus)
        {
            panel2.SetActive(true);
            menu.SetActive(false);
            pan.SetActive(false);
            btt.SetActive(false);
            PlayerPrefs.DeleteKey("rus");
            PlayerInfo.rus = false;
            Yandex.Save();
        }
        else if (!scene.math && !scene.rus)
        {
            menu.SetActive(true);
            pan.SetActive(false);
            btt.SetActive(false);

        }
    }
}
