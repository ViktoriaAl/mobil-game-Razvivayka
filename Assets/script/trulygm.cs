using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trulygm : MonoBehaviour
{
    private int sum = 0;
    public int GetSum()
    {
        return sum;
    }

    public void SetSum(int newsum)
    {
        sum = newsum;
    }
    public void PressCrBt()
    {
        sum += 10;
        print(name);
    }
}
