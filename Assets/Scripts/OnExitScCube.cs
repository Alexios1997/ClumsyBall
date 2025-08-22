using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnExitScCube : MonoBehaviour
{

    public void OnTriggerExit(Collider other)
    {
        if(other.tag == "Player")
        {
            other.gameObject.GetComponent<PlayerScript>().CanPlay = false;
            other.gameObject.GetComponent<PlayerScript>().IsHeDead = true;
        }
    }
}
