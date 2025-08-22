using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoomSc : MonoBehaviour
{

    public GameObject EnergyPart;
    public GameObject BoomPart;
    private bool ShouldStartBoom=false;
    public float Timer = 0.0f;

    // Update is called once per frame
    void Update()
    {
        if(ShouldStartBoom)
        {
            ShouldStartBoom = false;
            Instantiate(EnergyPart, this.transform.position, Quaternion.identity);
            StartCoroutine(TimerBoom());
        }
        Timer += Time.deltaTime;
        if ((int)Timer >= 7)
        {
            ShouldStartBoom = true;
            Timer = 0;
        }
        
    }
    IEnumerator TimerBoom()
    {
        yield return new WaitForSeconds(2.0f);
        Instantiate(BoomPart, this.transform.position, Quaternion.identity);
    }
}
