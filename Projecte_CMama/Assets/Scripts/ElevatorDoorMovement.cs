using UnityEngine;

public class ElevatorDoorMovement : MonoBehaviour
{
    public GameObject leftDoor, rightDoor;
    public Vector3 displacementLeft, displacementRight;
    private Vector3 originLeft, originRight;

    public float operationTimer = 3.0f;
    private float currentOpTimer;
    private float dir = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originLeft = leftDoor.transform.localPosition;
        originRight = rightDoor.transform.localPosition;
        currentOpTimer = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        currentOpTimer += Time.deltaTime * dir;

        if (currentOpTimer >= operationTimer || currentOpTimer <= 0.0f)
            dir = -dir;

        float t = ElevatorMovement.SmootherStep(currentOpTimer / operationTimer);
        leftDoor.transform.localPosition = originLeft + displacementLeft * t;
        rightDoor.transform.localPosition = originRight + displacementRight * t;
    }

    
}
