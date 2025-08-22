using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingScript : MonoBehaviour
{
    public GameObject Canvas;
    public GameObject[] Background;
    public GameObject[] TxtOn;
    public GameObject[] TxtOff;
    public GameObject gmsc;
    private Vector3 sclParamRightForTogg = new Vector3(120.0f, 0.0f, 0.0f);
    private Vector3 sclParamLeftForTogg = new Vector3(-120.0f, 0.0f, 0.0f);
    Color clcRed = new Color32(253,192,189,255);
    Color clcGreen = new Color32(189,253,228,255);


    public void Start()
    {
        if (gmsc.GetComponent<GameManagerSc>().IsVoiceOn)
        {
            Canvas.GetComponent<AllUiVar>().IsVoiceOn = gmsc.GetComponent<GameManagerSc>().IsVoiceOn;
            TxtOn[0].gameObject.SetActive(true);
            TxtOff[0].gameObject.SetActive(false);
            Background[0].gameObject.GetComponent<Image>().color = clcGreen;

        }
        else
        {
            Canvas.GetComponent<AllUiVar>().IsVoiceOn = gmsc.GetComponent<GameManagerSc>().IsVoiceOn;
            TxtOn[0].gameObject.SetActive(false);
            TxtOff[0].gameObject.SetActive(true);
            Background[0].gameObject.GetComponent<Image>().color = clcRed;
        }
        if (gmsc.GetComponent<GameManagerSc>().IsVibrationOn)
        {
            Canvas.GetComponent<AllUiVar>().IsVibrationOn = gmsc.GetComponent<GameManagerSc>().IsVibrationOn;
            TxtOn[1].gameObject.SetActive(true);
            TxtOff[1].gameObject.SetActive(false);
            Background[1].gameObject.GetComponent<Image>().color = clcGreen;
        }
        else
        {
            Canvas.GetComponent<AllUiVar>().IsVibrationOn = gmsc.GetComponent<GameManagerSc>().IsVibrationOn;
            TxtOn[1].gameObject.SetActive(false);
            TxtOff[1].gameObject.SetActive(true);
            Background[1].gameObject.GetComponent<Image>().color = clcRed;
        }
    }


    public void SoundPressed()
    {
        if (Canvas.GetComponent<AllUiVar>().IsVoiceOn)
        {
          
            
            TxtOn[0].gameObject.SetActive(false);
            TxtOff[0].gameObject.SetActive(true);
            Background[0].gameObject.GetComponent<Image>().color = clcRed;


            Canvas.GetComponent<AllUiVar>().IsVoiceOn = false;
        }
        else
        {

            TxtOn[0].gameObject.SetActive(true);
            TxtOff[0].gameObject.SetActive(false);
            Background[0].gameObject.GetComponent<Image>().color = clcGreen;

            Canvas.GetComponent<AllUiVar>().IsVoiceOn = true;
        }
    }
    public void VibrationPressed()
    {
        if (Canvas.GetComponent<AllUiVar>().IsVibrationOn)
        {

            TxtOn[1].gameObject.SetActive(false);
            TxtOff[1].gameObject.SetActive(true);
            Background[1].gameObject.GetComponent<Image>().color = clcRed;
            gmsc.GetComponent<GameManagerSc>().IsVibrationOn = false;
            Canvas.GetComponent<AllUiVar>().IsVibrationOn = false;
        }
        else
        {

            TxtOn[1].gameObject.SetActive(true);
            TxtOff[1].gameObject.SetActive(false);
            Background[1].gameObject.GetComponent<Image>().color = clcGreen;
            gmsc.GetComponent<GameManagerSc>().IsVibrationOn = true;
            Canvas.GetComponent<AllUiVar>().IsVibrationOn = true;
        }
    }

}
