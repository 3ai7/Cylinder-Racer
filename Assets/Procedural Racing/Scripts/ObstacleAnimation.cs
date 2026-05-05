using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleAnimation : MonoBehaviour
{
    public float floatAmplitude = 0.2f;
    public float floatFrequency = 0.5f;
    public float spinSpeed = 30f;
    private Vector3 startPos;

    void Start() { startPos = transform.localPosition; }

    void Update()
    {
        transform.localPosition = startPos + Vector3.up * Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
    }
}
