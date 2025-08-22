using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamSc : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;
    public bool ShouldFollowOtherPlayer = false;

    private void Awake()
    {
        Application.targetFrameRate = 30;
    }
    public void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    private void LateUpdate()
    {
            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothPosition = Vector3.Slerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothPosition;   
       
    }
}
