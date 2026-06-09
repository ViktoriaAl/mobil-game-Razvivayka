using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class mai : MonoBehaviour
{
    private trulygm gm;
    PlayerInfo PlayerInfo;
    Yandex Yandex;
    
    private int max(int a, int b)
    {
        if (a > b)
            return a;
        return b;
    }

    private void Awake()
    {
        gm = GameObject.FindGameObjectWithTag("truegm").GetComponent<trulygm>();
    }

    public void Nextlevl()
    {
        int cur = 0;
        print(gm.GetSum());
        print(gm.name);

        if (PlayerPrefs.HasKey("stars" + SceneManager.GetActiveScene().buildIndex) || PlayerInfo.stars[SceneManager.GetActiveScene().buildIndex] > -1)
        {
            cur = PlayerPrefs.GetInt("stars" + SceneManager.GetActiveScene().buildIndex);
            cur = PlayerInfo.stars[SceneManager.GetActiveScene().buildIndex];
        }
        if ((double) gm.GetSum() / 70 < 0.33f )
        {
            PlayerPrefs.SetInt("stars" + SceneManager.GetActiveScene().buildIndex, max(1, cur));
            PlayerInfo.stars[SceneManager.GetActiveScene().buildIndex] = max(1, cur);
            Yandex.Save();
        }
        else if((double) gm.GetSum() / 70 >= 0.33f && ((double) gm.GetSum() / 70 <= 0.66f) )
        {
            PlayerPrefs.SetInt("stars" + SceneManager.GetActiveScene().buildIndex, max(2,cur));
            PlayerInfo.stars[SceneManager.GetActiveScene().buildIndex] = max(2, cur);
            Yandex.Save();

        }
        else if (((double) gm.GetSum() / 70 > 0.66f))
        {
            PlayerPrefs.SetInt("stars" + SceneManager.GetActiveScene().buildIndex, max(3, cur));
            PlayerInfo.stars[SceneManager.GetActiveScene().buildIndex] = max(3, cur);
            Yandex.Save();
        }

        
    }

    
}
