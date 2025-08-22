using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockingCubes : MonoBehaviour
{
    private bool ShouldBlock = false;
    private Vector3 Amout = new Vector3(0.0f,0.0f,-6.0f);
    private Vector3 Amout2 = new Vector3(0.0f, 0.0f, +6.0f);
    public float Timer = 0.0f;
    // Update is called once per frame
    void Update()
    {
        if (ShouldBlock)
        {
            ShouldBlock = false;
            iTween.MoveBy(this.gameObject, iTween.Hash("amount", Amout, "easetype", iTween.EaseType.easeInOutSine, "time", 1.2f));
            StartCoroutine(Changes());
        }
        Timer += Time.deltaTime;
        if ((int)Timer >= 7)
        {
            ShouldBlock = true;
            Timer = 0;
        }
    }
    IEnumerator Changes()
    {

        
        yield return new WaitForSeconds(4.5f);
        iTween.MoveBy(this.gameObject, iTween.Hash("amount", Amout2, "easetype", iTween.EaseType.easeInOutSine, "time", 1.2f));

    }
}
