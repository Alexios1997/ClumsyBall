using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoomEnemy : MonoBehaviour
{
    private bool OnceIn = true;
    private void Start()
    {
        StartCoroutine(WaitAlittleBit());
       
       
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && OnceIn)
        {

            other.gameObject.GetComponent<PlayerScript>().CanPlay = false;
            other.gameObject.GetComponent<PlayerScript>().IsHeDead = true;
        }
    }
    IEnumerator WaitAlittleBit()
    {
        yield return new WaitForSeconds(1.5f);
        gameObject.GetComponent<SphereCollider>().radius = 0.5f;
    }
}
