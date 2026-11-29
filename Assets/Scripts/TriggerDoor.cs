using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerDoor : MonoBehaviour
{
    public RaycastFromPlayer raycastScript;
    [SerializeField]
    string objTag;
    public Animator ERDoor;

    private void OnTriggerStay(Collider other)
    {

        if (other.gameObject.name == objTag)
        {
            if (other.gameObject.name == "Key")
            {
                raycastScript.blueBox = true;
                ERDoor.SetTrigger("OpenDoor");
            }
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == objTag)
        {
            if (other.gameObject.name == "Key")
            {
                raycastScript.blueBox = false;
            }
        }
    }
}

