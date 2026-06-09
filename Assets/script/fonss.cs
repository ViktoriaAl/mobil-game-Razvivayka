using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fonss : MonoBehaviour
{
    public GameObject btt1;
    public GameObject btt2;
    public int cost;
    public BuyFon buy;
    private int indexFon;

    Yandex Yandex;
    PlayerInfo PlayerInfo;

    private void Start()
    {
        indexFon = buy.index;
        if (PlayerPrefs.HasKey("buy" + indexFon) || PlayerInfo.buy[indexFon] == indexFon)
        {
            btt1.SetActive(false);
            btt2.SetActive(true);
        }
    }

    public void BuyFoon()
    {
        if (money.Coins >= cost || PlayerInfo.coins >= cost)
        {
            PlayerPrefs.SetInt("buy" + indexFon, indexFon);
            PlayerInfo.buy[indexFon] = indexFon;
            btt1.SetActive(false);
            btt2.SetActive(true);
            money.Coins -= cost;
            PlayerInfo.coins -= cost;
            PlayerPrefs.SetInt("coins", money.Coins);
            PlayerInfo.coins = money.Coins;
            Yandex.Save();
        }

    }
}
