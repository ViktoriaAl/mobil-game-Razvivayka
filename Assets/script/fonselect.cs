using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fonselect : MonoBehaviour
{
    public GameObject[] fons;
    public BuyFon buy;
    PlayerInfo PlayerInfo;
    Yandex Yandex;

    private void Start()
    {
        buy.index = PlayerPrefs.GetInt("SelectFon");
        buy.index = PlayerInfo.fonindex;


        fons = new GameObject[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            fons[i] = transform.GetChild(i).gameObject;
        }

        foreach (GameObject go in fons)
        {
            go.SetActive(false);
        }

        if ((fons[buy.index] && PlayerPrefs.HasKey("SelectFon")) || PlayerInfo.fonindex != 100)
        {
            foreach (GameObject go in fons)
            {
                go.SetActive(false);
            }
            fons[buy.index].SetActive(true);
            fons[PlayerInfo.fonindex].SetActive(true);
        }
    }

    public void StartScene()
    {
        PlayerPrefs.SetInt("SelectFon", buy.index);
        Yandex.Save();
        PlayerInfo.fonindex = buy.index;
        if ((fons[buy.index] && PlayerPrefs.HasKey("SelectFon")) || PlayerInfo.fonindex != 100)
        {
            foreach (GameObject go in fons)
            {
                go.SetActive(false);
            }
            fons[buy.index].SetActive(true);
            fons[PlayerInfo.fonindex].SetActive(true);
        }
    }
}
