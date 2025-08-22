using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurLvl : MonoBehaviour
{
    Vector3 scl = new Vector3(0.7f, 0.7f, 0.7f);
    void Start()
    {
        iTween.ScaleBy(gameObject, iTween.Hash("amount", scl, "easetype", iTween.EaseType.linear, "time", 1.0f, "loopType", "pingPong"));

    }

}
