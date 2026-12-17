using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectGlow : MonoBehaviour
{
    public float raycastDistance = 10.0f;
    bool holdingItem = false;
    GameObject heldObj;

    public bool redBox = false;
    public bool blueBox = false;
    public bool yellowBox = false;
    public bool noLock = false;

    public GameObject doorButton;
    public Animator leftDoor;
    public Animator rightDoor;
    bool doorUnlocked = false;
    MeshRenderer hitObj;
    public GameObject messageBox;
    public GameObject cell3;
    public Animator leftSewerDoor;
    public Animator rightSewerDoor;

    public AudioSource buttonAudio;
    public AudioClip buttonSound;
    public AudioSource objectAudio;
    public AudioSource objectAudio2;
    public AudioSource objectAudio3;




    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //Debug.DrawRay(transform.position, transform.forward * raycastDistance, Color.green);

        Debug.Log("Update running in: " + gameObject.name);

        Debug.DrawRay(transform.position,
                      transform.forward * raycastDistance,
                      Color.red);


        messageBox.SetActive(false);

        // Check what the player is looking at now.
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward,
            out hit, raycastDistance))
        {
            bool canPickUp = hit.collider.CompareTag("PickupItem")
                             && !holdingItem;

            //bool canUseDoor = hit.collider.CompareTag("DoorButton")
                              //&& doorUnlocked;

            bool canGlow = hit.collider.CompareTag("Glow");
            bool canWheel = hit.collider.CompareTag("Wheel");
            bool canCell = hit.collider.CompareTag("Cell");




            if (canPickUp)
            {
                hitObj = hit.collider.GetComponent<MeshRenderer>();
                hitObj.materials[1].SetFloat("_Scale", 1.03f);
                Debug.Log("Glow!!!");
            }

            if (canGlow || canWheel || canCell)
            {
                hitObj = hit.collider.GetComponent<MeshRenderer>();
                hitObj.materials[1].SetFloat("_Scale", 1.03f);
                //messageBox.SetActive(true);
                Debug.Log("Glow tag detected!");
            }

            messageBox.SetActive(canGlow || canWheel || canCell);


        }


    }


    public void PickupItem(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            RaycastHit hit;

            if (Physics.Raycast(transform.position, transform.forward, out hit, raycastDistance))
            {
                Debug.Log(hit.collider.name);
                if (hit.collider.CompareTag("PickupItem"))
                {

                    hit.collider.GetComponent<PickupObj>().Pickup();
                    heldObj = hit.collider.gameObject;
                    holdingItem = true;
                    objectAudio = hit.collider.GetComponent<AudioSource>();
                    objectAudio2 = hit.collider.GetComponent<AudioSource>();
                    objectAudio3 = hit.collider.GetComponent<AudioSource>();

                    if (objectAudio != null)
                    {
                        objectAudio.Play();
                    }
                    if (objectAudio2 != null)
                    {
                        objectAudio2.Play();
                    }
                    if (objectAudio3 != null)
                    {
                        objectAudio3.Play();
                    }
                }

            }
        }
        if (ctx.canceled)
        {
            if (holdingItem)
            {
                heldObj.GetComponent<PickupObj>().Pickup();
                holdingItem = false;
                heldObj = null;
            }
        }
    }

    public void InteractableObject(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {

            RaycastHit hit;

            if (Physics.Raycast(transform.position, transform.forward, out hit, raycastDistance))
            {

                if (hit.collider.CompareTag("DoorButton") && doorUnlocked)
                {
                    leftDoor.SetTrigger("OpenDoor");
                    rightDoor.SetTrigger("OpenDoor");
                }

                if (hit.collider.CompareTag("Cell"))
                {
                    buttonAudio.PlayOneShot(buttonSound);
                    Destroy(cell3);
                    
                }

                if (hit.collider.CompareTag("Wheel"))
                {
                    buttonAudio.PlayOneShot(buttonSound);
                    leftSewerDoor.SetTrigger("OpenDoor");
                    rightSewerDoor.SetTrigger("OpenDoor");
                    Debug.Log("OpenDoor!!!");
                }
            }
        }
    }
}
