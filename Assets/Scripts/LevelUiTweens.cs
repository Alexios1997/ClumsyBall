using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelUiTweens : MonoBehaviour
{
    private Vector3 ScaleRc = new Vector3(0.7f, 0.7f, 0.7f);
    private void Start()
    {
        iTween.ScaleBy(gameObject, iTween.Hash("amount", ScaleRc, "easetype", iTween.EaseType.easeInSine, "time", 0.4f, "loopType", "pingPong"));
    }
}
