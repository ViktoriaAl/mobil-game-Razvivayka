using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class audio2 : MonoBehaviour
{
    public AudioSource mone;

    private void Start()
    {
        mone = GetComponent<AudioSource>();
    }

    public void PlayAud()
    {
        mone.Play();
    }
}

