using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fonchanger : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;
    public GameObject tocandstr1;
    public GameObject tocandstr2;

    public void NewFon()
    {
        panel1.SetActive(false);
        panel2.SetActive(true);
        tocandstr1.SetActive(false);
        tocandstr2.SetActive(true);
    }
}
