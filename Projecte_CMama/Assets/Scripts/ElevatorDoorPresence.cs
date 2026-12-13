using UnityEngine;

public class ElevatorDoorPresence : MonoBehaviour
{
    public ElevatorDoorMovement doorMovement;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
            doorMovement.SetOpen(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
            doorMovement.SetOpen(false);
    }
}
