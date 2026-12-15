using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrophyTrigger : MonoBehaviour
{
    public RaycastFromPlayer raycastScript;
    [SerializeField]
    string objTag;
    public Animator trophyCase;
    

    private void OnTriggerStay(Collider other)
    {

        if (other.gameObject.name == objTag)
        {
            if (other.gameObject.name == "Trophy")
            {
                raycastScript.blueBox = true;
                trophyCase.SetTrigger("Move");
                //Destroy(GetComponent<BoxCollider>());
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
