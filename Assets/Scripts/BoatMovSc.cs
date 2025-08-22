using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoatMovSc : MonoBehaviour
{
    private float Thrust = 5.0f;

    public GameObject CloserBoat;
    private Rigidbody rb1;

    public GameObject MiddleBoat;
    private Rigidbody rb2;

    public GameObject AwayBoat;
    private Rigidbody rb3;
    // Start is called before the first frame update
    void Start()
    {

        rb1 = CloserBoat.GetComponent<Rigidbody>();
        rb2 = MiddleBoat.GetComponent<Rigidbody>();
        rb3 = AwayBoat.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        rb1.velocity = Vector3.right * Thrust;
        rb2.velocity = Vector3.left * Thrust;
        rb3.velocity = Vector3.left * Thrust;
    }
}
