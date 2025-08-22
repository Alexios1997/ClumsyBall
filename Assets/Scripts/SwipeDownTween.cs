using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwipeDownTween : MonoBehaviour
{
    private Vector3 Mvb = new Vector3(1.0f,-160.0f,0.0f);
    // Start is called before the first frame update
    void Start()
    {
        iTween.MoveBy(gameObject, iTween.Hash("amount", Mvb, "easetype", iTween.EaseType.easeInOutSine, "time", 0.8f, "loopType", "loop"));

    }


}
