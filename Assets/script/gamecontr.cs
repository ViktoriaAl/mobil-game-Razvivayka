using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gamecontr : MonoBehaviour
{
    public GameObject error;
    public GameObject controller;
    public GameObject corect;
    public GameObject panel;
    public GameObject bt;
    public audio1 audio1;
    public audio2 audio2;
    public bool mn = false;
    Animator anim;

    PlayerInfo PlayerInfo;
    Yandex Yandex;
    
    public AudioSource Check;

    private void Start()
    {
        anim = GetComponent<Animator>();
        //Check = GetComponent<AudioSource>();
    }

    private void Awake()
    {
        Yandex.LoadExtern();
        if (PlayerPrefs.HasKey("coins") || PlayerInfo.coins > -1)
        {
            money.Coins = PlayerPrefs.GetInt("coins");
            money.Coins = PlayerInfo.coins;
        }
        controller = GameObject.FindGameObjectWithTag("truegm");
    }
    

    public void PressCrBt()
    {
        anim.SetBool("check", true);
        panel.SetActive(true);
        bt.SetActive(true);
        mn = true;
        money.Coins += 10;
        PlayerInfo.coins += 10;
        PlayerPrefs.SetInt("coins", money.Coins);
        Yandex.Save();
        controller.GetComponent<trulygm>().PressCrBt();
        if (Check)
        {
            Check.Play();
        }
        
    }
    public void MnBtt()
    {
        anim.SetBool("istrue", true);
        if (audio2.mone)
        {
            audio2.PlayAud();
        }
    }

    public void PressErBt()
    {
        anim.SetBool("check", true);
        panel.SetActive(true);
        bt.SetActive(true);
        mn = false;
        if (audio1.cross)
        {
            audio1.PlayAud();
        }
    }

}
