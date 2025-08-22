using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleFollowPath : MonoBehaviour
{

    public string PathName;
    public float time;
    public bool ShouldGetInTween=true;
    // Start is called before the first frame update
    public void Update()
    {
        if (ShouldGetInTween)
        {
            iTween.MoveTo(gameObject, iTween.Hash("path", iTweenPath.GetPath(PathName), "easetype", iTween.EaseType.linear, "time", time, "loopType", "pingPong"));
            ShouldGetInTween = false;
        }
    }

}
