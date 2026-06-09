using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class formoreansw : MonoBehaviour
{
    public GameObject task1;
    public GameObject task2;
    public GameObject answ1;
    public GameObject answ2;
    public GameObject answ3;
    public GameObject answ4;


    public GameObject error;
    public GameObject corect;
    public GameObject panel;
    public GameObject bt;
    Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void PressCrBt()
    {
        anim.SetBool("check", true);
        panel.SetActive(true);
        bt.SetActive(true);
        corect.SetActive(true);
    }

    public void PressErBt()
    {
        anim.SetBool("check", true);
        panel.SetActive(true);
        bt.SetActive(true);
        error.SetActive(true);
    }

    public void PressBt()
    {
        task2.SetActive(true);
        task1.SetActive(false);
        answ1.SetActive(false);
        answ2.SetActive(false);
        answ3.SetActive(true);
        answ4.SetActive(true);
        panel.SetActive(false);
        bt.SetActive(false);
        corect.SetActive(false);
        error.SetActive(false);
        panel.SetActive(false);
    }


}
