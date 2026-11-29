using UnityEngine;

public class KeypadTrigger : MonoBehaviour
{
    public GameObject keyPadUI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            keyPadUI.GetComponent<ControlTrigger>().Open(other.gameObject);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            keyPadUI.GetComponent<ControlTrigger>().Close();
    }
}
