using UnityEngine;

public class ElevatorCabinPanelTrigger : MonoBehaviour
{
    public GameObject floorPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        floorPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
            floorPanel.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
            floorPanel.SetActive(false);
    }
}
