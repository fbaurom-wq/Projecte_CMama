using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class ElevatorMovement : MonoBehaviour
{
    [Serializable]
    public struct ElevatorFloor
    {
        public string floorName;
        public Vector3 displacement; // From origin
        public ElevatorFloor(string floorName, Vector3 displacement)
        {
            this.floorName = floorName;
            this.displacement = displacement;
        }
    }

    public GameObject elevator;
    public List<ElevatorFloor> floors;

    private Vector3 origin, startPos, targetPos;

    public float travelTime;
    private float elapsed;
    private bool moving;

    private int currentFloor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        origin = elevator.transform.localPosition;
        elevator.transform.localPosition = origin + floors[0].displacement;
        currentFloor = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (!moving)
        {
            return;
            ++currentFloor;
            currentFloor = currentFloor % floors.Count;
            GoToFloor(currentFloor);
        }

        elapsed += Time.deltaTime;

        float t = travelTime <= 0.0f ? 1.0f : Mathf.Clamp01(elapsed / travelTime);
        t = SmootherStep(t);

        elevator.transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
        if (elapsed >= travelTime)
        {
            elevator.transform.localPosition = targetPos;
            moving = false;
        }
    }

    public void GoToFloor(int floorIndex)
    {
        if (floorIndex < 0 || floorIndex >= floors.Count)
            return;

        startPos = elevator.transform.localPosition;
        targetPos = origin + floors[floorIndex].displacement;

        elapsed = 0.0f;
        moving = true;

        if (travelTime <= 0.0f)
        {
            elevator.transform.localPosition = targetPos;
            moving = false;
        }
    }

    public static float SmootherStep(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * t * (t * (t * 6f - 15f) + 10f);
    }
}
