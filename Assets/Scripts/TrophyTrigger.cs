using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrophyTrigger : MonoBehaviour
{
    public RaycastFromPlayer raycastScript;
    [SerializeField]
    string objTag;
    public Animator trophyCase;

    public AudioSource doorAudio;
    public AudioClip doorSound;

    private bool activated = false;


    private void OnTriggerStay(Collider other)
    {

        if (activated) return;

        if (other.gameObject.name == objTag)
        {
            if (other.gameObject.name == "Trophy")
            {
                activated = true;

                raycastScript.blueBox = true;
                doorAudio.PlayOneShot(doorSound);
                trophyCase.SetTrigger("Move");
            }
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == objTag)
        {
            if (other.gameObject.name == "Trophy")
            {
                raycastScript.blueBox = false;
            }
        }
    }
}
