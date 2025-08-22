using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishSc : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<PlayerScript>().Won = true;
        }
    }
}
