using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManagerSc : MonoBehaviour
{


    public GameObject LastLevelTxt;
    public GameObject TimeMechMenu;
    public GameObject BeforeUiMenu;

    public GameObject[] Levels;
    public GameObject StarterLeveLTxt;
    public GameObject FinishLevelTxt;

    public GameObject[] TicksStarting;
    public GameObject[] CurrentsStartings;

    //Vars Hearts
    public GameObject[] HeartsObj;
    public GameObject[] BrokenHeartsGObj;

    //LoseOver
    public GameObject GameOverMenu;

    //Gobj ButtonColorAD
    public GameObject ButtonColorAD;

    //CheckPointTxt
    public GameObject CheckPointTxt;
    private Vector3 ScaleCTxt = new Vector3(2.0f,2.0f,2.0f);
    //
    public int CurrentLevel = 0;
    public bool IsVoiceOn = true;
    public bool IsVibrationOn = true;
    public bool NeedToLoad = false;
    public int Hearts = 3;
    private int Remainer = 0;
    public int CheckPointLevel = 0;
    public bool IsColorAdWatched = true;
    public bool PlayerOnceGameGms = false;
    public bool ShouldUseTimeMechanic = false;
    
    
    public void Start()
    {
        LoadData();
        Instantiate(Levels[CurrentLevel], gameObject.transform.position, Quaternion.identity);
        StarterLeveLTxt.GetComponent<TextMeshProUGUI>().SetText("Level " + (CurrentLevel+1).ToString());
        if (CurrentLevel == 4)
        {
            BeforeUiMenu.SetActive(false);
            TimeMechMenu.SetActive(true);
            ShouldUseTimeMechanic = true;
        }


        if (IsColorAdWatched)
        {
            ButtonColorAD.SetActive(false);
        }
        else
        {
            ButtonColorAD.SetActive(true);
        }
        switch (Hearts)
        {
            case 1:
                HeartManagement(0);
                break;
            case 2:
                HeartManagement(1);
                break;
            case 3:
                HeartManagement(2);
                break;
            default:
                Debug.Log("Not possible");
                break;
        }

        Remainer = (CurrentLevel + 1) % 5;

        switch (Remainer)
        {
            case 1:
                TickTocking(0);
                break;
            case 2:
                TickTocking(1);
                break;
            case 3:
                TickTocking(2);
                break;
            case 4:
                TickTocking(3);
                break;
            case 0:
                TickTocking(4);
                break;
            default:
                Debug.Log("Not possible");
                break;
        }

        switch (CurrentLevel)
        {
            case 0:
                CheckPointLevel = 0;             
                StartCoroutine(LvlTxt());
                break;
            case 4:
                CheckPointLevel = 4;
                StartCoroutine(LvlTxt());
                break;
            case 9:
                CheckPointLevel = 9;
                StartCoroutine(LvlTxt());
                break;
            case 14:
                CheckPointLevel = 14;
                StartCoroutine(LvlTxt());
                break;
            case 19:
                CheckPointLevel = 19;
                LastLevelTxt.SetActive(true);
                StartCoroutine(LvlTxt());
                break;
            default:
                Debug.Log("Sima");
                break;

        }
    }
    public void SaveData()
    {
        FinishLevelTxt.GetComponent<TextMeshProUGUI>().SetText("Level " + CurrentLevel.ToString() + " Completed");
        PlayerOnceGameGms = true;
        SaveSystem.SavePlayer(this);
    }
    public void LoadData()
    {
            PlayerData data = SaveSystem.LoadPlayer();       
            CurrentLevel = data.CurrentLevel;
            IsVoiceOn = data.IsVCON;
            IsVibrationOn = data.IsVBON;
            NeedToLoad = data.NeedToLoad;
            Hearts = data.Hearts;
            CheckPointLevel = data.RealCheckPointLevel;
            IsColorAdWatched = true;
            PlayerOnceGameGms = data.PlayedOnceTheGame;
            ShouldUseTimeMechanic = data.ShouldUseTimeMechanic;
    }
    public void SpawnNextLevel()
    {
        SceneManager.LoadScene("SaveIt");
    }

    public void RefillLives()
    {
        Hearts = 3;
        SaveData();
        SceneManager.LoadScene("SaveIt");
    }
    public void RespawnInCheckPoint()
    {
        Hearts = 3;
        CurrentLevel = CheckPointLevel;
        SaveData();
        SceneManager.LoadScene("SaveIt");
    }

    IEnumerator LvlTxt()
    {
        CheckPointTxt.SetActive(true);
        iTween.ScaleBy(CheckPointTxt, iTween.Hash("amount", ScaleCTxt, "easetype", iTween.EaseType.easeInOutSine, "time", 1.2f));

        yield return new WaitForSeconds(1.2f);

        CheckPointTxt.SetActive(false);
    }

    public void WatchVideoColorAd()
    {
        IsColorAdWatched = true;
    }
    private void TickTocking(int k)
    {
        CurrentsStartings[k].SetActive(true);
        TicksStarting[k].SetActive(false);

        for (int i = 0; i < 5; i++)
        {
            if (i > k)
            {
                CurrentsStartings[i].SetActive(false);
                TicksStarting[i].SetActive(false);
            }
            else if ( i < k )
            {
                CurrentsStartings[i].SetActive(false);
                TicksStarting[i].SetActive(true);
            }
            
        }
    }
    public void StartFromLevel1()
    {
        CurrentLevel = 0;
        SaveData();
        SpawnNextLevel();
    }

    private void HeartManagement(int k)
    {
       
        for (int i=0;i<3;i++)
        {
            if ( i <= k)
            {
                HeartsObj[i].SetActive(true);
                BrokenHeartsGObj[i].SetActive(false);
            }
            else
            {
                HeartsObj[i].SetActive(false);
                BrokenHeartsGObj[i].SetActive(true);
            }
        }
    }

}
