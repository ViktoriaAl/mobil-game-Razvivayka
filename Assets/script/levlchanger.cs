using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class levlchanger : MonoBehaviour
{
    public GameObject task1;
    public GameObject task2;
    public GameObject bt;

    public void PressBtt()
    {
        task1.SetActive(false);
        task2.SetActive(true);
        bt.SetActive(false);
    }

}
