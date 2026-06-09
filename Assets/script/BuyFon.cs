using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuyFon : MonoBehaviour
{
    public int index;
    public GameObject[] fons;
    public AudioSource select;


    public void SelectLeft()
    {
        fons[index].SetActive(false);
        index--;
        if (index < 0)
        {
            index = fons.Length - 1;
            
        }
        select.Play();
        fons[index].SetActive(true);
    }

    public void SelectRight()
    {
        fons[index].SetActive(false);
        index++;
        if (index == fons.Length)
        {
            index = 0;
            
        }
        select.Play();
        fons[index].SetActive(true);
    }
}
