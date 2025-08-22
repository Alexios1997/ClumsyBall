using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingCyl : MonoBehaviour
{
    public Vector3 ve3 = new Vector3(0.0f,3.0f,0.0f);
    // Start is called before the first frame update
    void Start()
    {
        iTween.RotateBy(gameObject, iTween.Hash("amount", ve3, "easetype", iTween.EaseType.linear, "time", 30.0f, "loopType", "pingPong"));
    }


}
