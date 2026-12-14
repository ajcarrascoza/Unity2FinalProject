using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerFuse : MonoBehaviour
{
    public RaycastFromPlayer raycastScript;
    [SerializeField]
    string objTag;
    public GameObject obj;


    private void OnTriggerStay(Collider other)
    {

        if (other.gameObject.name == objTag)
        {
            if (other.gameObject.name == "Fuse")
            {
                raycastScript.blueBox = true;
                Destroy(obj);
            }
        }

    }

    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.gameObject.name == objTag)
    //    {
    //        if (other.gameObject.name == "Fuse")
    //        {
    //            raycastScript.blueBox = false;
    //        }
    //    }
    //}
}

