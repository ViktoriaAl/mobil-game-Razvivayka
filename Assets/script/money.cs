using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class money : MonoBehaviour
{
    public static int Coins;
    Text text;

    PlayerInfo PlayerInfo;

    private void Start()
    {
        text = GetComponent<Text>();
        if (PlayerPrefs.HasKey("coins") || PlayerInfo.coins >= 0)
        {
            Coins = PlayerPrefs.GetInt("coins");
            Coins = PlayerInfo.coins;
            text.text = Coins.ToString();
        }
    }

    private void Update()
    {
        text.text = Coins.ToString();
    }

    public void AddRew()
    {
        text.text = Coins.ToString();
        if (PlayerPrefs.HasKey("coins") || PlayerInfo.coins >= 0)
        {
            Coins = PlayerPrefs.GetInt("coins");
            Coins = PlayerInfo.coins;
            text.text = Coins.ToString();
        }
    }
}
