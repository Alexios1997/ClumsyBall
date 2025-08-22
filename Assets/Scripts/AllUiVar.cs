using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllUiVar : MonoBehaviour
{
    public bool IsVoiceOn = true;
    public bool IsVibrationOn = true;
    public GameObject BeforeUi;

    public GameObject Gmsc;

    public GameObject SliderB;
    public GameObject HeartGrp;
    public GameObject TimerSlowMech;

    public GameObject LevelUi;


    public GameObject FinishGameUi;

    public GameObject WinUi;
    public GameObject SparklesWin;
    public GameObject[] Txts;


    public GameObject Hand;
    public GameObject Cirle;
    public GameObject TxtReach;
    private Vector3 Var3 = new Vector3(0.0f, 0.0f, 0.0f);
    private Vector3 Var3Level = new Vector3(10.0f, 10.0f, 10.0f);
    
    private Vector3 Scale3 = new Vector3(0.6f,0.6f,0.6f);
    private Vector3 ScaleCRC = new Vector3(0.3f, 0.3f, 0.3f);
    private Vector3 ScaleTtx = new Vector3(0.7f,0.7f,0.7f);

    public void HandTut()
    {
        if (Gmsc.GetComponent<GameManagerSc>().PlayerOnceGameGms)
        {
            Hand.SetActive(false);
            Cirle.SetActive(false);
            TxtReach.SetActive(false);
            SliderB.SetActive(true);
            HeartGrp.SetActive(true);
            if (Gmsc.GetComponent<GameManagerSc>().ShouldUseTimeMechanic)
            {
                TimerSlowMech.SetActive(true);
            }

            
        }
        else
        {
            iTween.ScaleBy(Hand, iTween.Hash("amount", Scale3, "easetype", iTween.EaseType.easeInOutSine, "time", 0.4f, "loopType", "pingPong"));
            iTween.ScaleBy(Cirle, iTween.Hash("amount", ScaleCRC, "easetype", iTween.EaseType.easeInSine, "time", 0.4f, "loopType", "pingPong"));
            iTween.ScaleBy(TxtReach, iTween.Hash("amount", ScaleTtx, "easetype", iTween.EaseType.easeInSine, "time", 0.6f, "loopType", "pingPong"));
        }

    }
    public void MoveOutUiMenu()
    {
        iTween.ScaleBy(BeforeUi, iTween.Hash("amount", Var3, "easetype", iTween.EaseType.easeInOutSine, "time", 0.2f));
        
        //BeforeUi.SetActive(true);
        StartCoroutine(MoveInLevelUi());
    }
    IEnumerator MoveInLevelUi()
    {
        yield return new WaitForSeconds(0.1f);
        BeforeUi.SetActive(false);
        LevelUi.SetActive(true);
        iTween.ScaleBy(LevelUi, iTween.Hash("amount", Var3Level, "easetype", iTween.EaseType.easeInOutSine, "time", 0.2f));
    }
    public void MoveInWinUi()
    {
        iTween.ScaleBy(LevelUi, iTween.Hash("amount", Var3, "easetype", iTween.EaseType.easeInOutSine, "time", 0.3f));
        WinUi.SetActive(true);
        iTween.ScaleBy(WinUi, iTween.Hash("amount", Var3Level, "easetype", iTween.EaseType.easeInOutSine, "time", 0.3f));
        iTween.RotateBy(SparklesWin, iTween.Hash("z", 0.1f, "easetype", iTween.EaseType.easeInSine, "time", 1.0f, "loopType", "pingPong"));
        iTween.ScaleBy(Txts[0], iTween.Hash("amount", ScaleTtx, "easetype", iTween.EaseType.easeInSine, "time", 0.8f, "loopType", "pingPong"));
        iTween.ScaleBy(Txts[1], iTween.Hash("amount", ScaleTtx, "easetype", iTween.EaseType.easeInSine, "time", 0.8f, "loopType", "pingPong"));

    }
   
}
