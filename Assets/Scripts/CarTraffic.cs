using NUnit.Framework;
using UnityEngine;

public class CarTraffic : MonoBehaviour
{
    public float speed = 200f;
    public float distanceAhead = 1500f;
    public float distanceBehind = 1000f;
    public Vector3 moveAxis = Vector3.left;
    //this also tells the cars to respawn throughout the tunnel to the start after the touch it
    private Vector3 startPos;
    private float currentOffset = 0f;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float step = speed * Time.deltaTime;
        transform.Translate(moveAxis * step, Space.Self);
        currentOffset += step;

        if (currentOffset >= distanceAhead)
        {
            currentOffset = -distanceBehind;
            transform.position = startPos + transform.TransformDirection(moveAxis * currentOffset);
        }
    }
}

