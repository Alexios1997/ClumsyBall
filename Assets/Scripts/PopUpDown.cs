using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopUpDown : MonoBehaviour
{
   
    public void PopUp()
    {
        gameObject.GetComponent<RectTransform>().localScale = new Vector3(1.0f,1.0f,1.0f);
    }
    public void PopDown()
    {
        iTween.ScaleBy(gameObject, iTween.Hash("amount", new Vector3(0.0f,0.0f,0.0f), "easetype", iTween.EaseType.easeInOutQuad, "time", 0.2f));
    }
}
