using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class audio1 : MonoBehaviour
{
    public AudioSource cross;

    private void Start()
    {
        cross = GetComponent<AudioSource>();
    }

    public void PlayAud()
    {
        cross.Play();
    }
}
