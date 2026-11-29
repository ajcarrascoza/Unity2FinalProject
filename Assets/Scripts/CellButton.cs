using UnityEngine;

public class CellButton : MonoBehaviour
{

    private bool playerNearby = false;
    private bool buttonPressed = false;
    public GameObject cellDoor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(playerNearby && !buttonPressed && Input.GetKey(KeyCode.E))
        {
            UnlockDoor();
        }
    }

    void UnlockDoor()
    {
        buttonPressed = true;
        Destroy(cellDoor);


        Debug.Log("Button Pressed");

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

}
