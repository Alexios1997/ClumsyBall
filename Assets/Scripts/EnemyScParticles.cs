using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemyScParticles : MonoBehaviour
{
    private GameObject MainCam;
    private bool OnceIn = true;

    public void Start()
    {
        MainCam = GameObject.FindGameObjectWithTag("MainCamera");
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && OnceIn)
        {

            OnceIn = false;
            other.gameObject.GetComponent<PlayerScript>().CanPlay = false;
            StartCoroutine(WaitingToDie(other.gameObject));
            
        }
    }
    IEnumerator WaitingToDie(GameObject other)
    {

        iTween.ScaleBy(other.gameObject, new Vector3(0.3f, 0.3f, 0.3f), 1.5f);
        iTween.MoveTo(MainCam.gameObject, new Vector3(0.0f, other.gameObject.transform.position.y, -10.0f), 3.5f);
        iTween.MoveTo(this.gameObject, this.gameObject.transform.position, 1.5f);
        iTween.MoveTo(other.gameObject, this.gameObject.transform.position, 1.5f);

        yield return new WaitForSeconds(1.5f);
        other.gameObject.GetComponent<PlayerScript>().IsHeDead = true;

    }
}
