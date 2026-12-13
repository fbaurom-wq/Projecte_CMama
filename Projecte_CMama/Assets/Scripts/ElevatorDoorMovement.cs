using Unity.Android.Types;
using UnityEngine;

public class ElevatorDoorMovement : MonoBehaviour
{
    public GameObject leftDoor, rightDoor;
    public Vector3 displacementLeft, displacementRight;
    private Vector3 originLeft, originRight;

    public float operationTimer = 3.0f;
    private float currentOpTimer;
    private float targetT, openness;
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
        float step = operationTimer <= 0.0f ? 1.0f : Time.deltaTime / operationTimer;
        openness = Mathf.MoveTowards(openness, targetT, step);

        float t = ElevatorMovement.SmootherStep(openness);
        leftDoor.transform.localPosition = originLeft + displacementLeft * t;
        rightDoor.transform.localPosition = originRight + displacementRight * t;
    }

    public void SetOpen(bool open)
    {
        targetT = open ? 1.0f : 0.0f;
    }

}
