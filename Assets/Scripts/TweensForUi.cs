using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TweensForUi : MonoBehaviour
{
    // Start is called before the first frame update
    Vector3 scl = new Vector3( 0.7f, 0.7f, 0.7f );
    void Start()
    {


        iTween.ScaleBy(gameObject, iTween.Hash("amount", scl, "easetype", iTween.EaseType.linear, "time", 0.5f, "loopType", "pingPong"));


    }




}
