using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class menu : MonoBehaviour
{
    
    public Button[] lvls;
    public Sprite star, nostar;

    PlayerInfo PlayerInfo;

    private void Start()
    {
        for (int i = 1; i < 11; i++)
        {
            if (PlayerPrefs.HasKey("stars" + i) || PlayerInfo.stars[i] >= 0)
            {
                if (PlayerPrefs.GetInt("stars" + i) == 1 || PlayerInfo.stars[i] == 1)
                {
                    lvls[i - 1].transform.GetChild(0).GetComponent<Image>().sprite = star;
                    lvls[i - 1].transform.GetChild(1).GetComponent<Image>().sprite = nostar;
                    lvls[i - 1].transform.GetChild(2).GetComponent<Image>().sprite = nostar;
                }
                else if (PlayerPrefs.GetInt("stars" + i) == 2 || PlayerInfo.stars[i] == 2)
                {
                    lvls[i - 1].transform.GetChild(0).GetComponent<Image>().sprite = star;
                    lvls[i - 1].transform.GetChild(1).GetComponent<Image>().sprite = star;
                    lvls[i - 1].transform.GetChild(2).GetComponent<Image>().sprite = nostar;
                }
                else
                {
                    lvls[i - 1].transform.GetChild(0).GetComponent<Image>().sprite = star;
                    lvls[i - 1].transform.GetChild(1).GetComponent<Image>().sprite = star;
                    lvls[i - 1].transform.GetChild(2).GetComponent<Image>().sprite = star;
                }
            }
            else
            {
                lvls[i - 1].transform.GetChild(0).GetComponent<Image>().sprite = nostar;
                lvls[i - 1].transform.GetChild(1).GetComponent<Image>().sprite = nostar;
                lvls[i - 1].transform.GetChild(2).GetComponent<Image>().sprite = nostar;
            }
        }
        
    }

    
}
