using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{

    public int CurrentLevel;
    public int Hearts;
    public bool IsVCON;
    public bool IsVBON;
    public bool NeedToLoad;
    public int RealCheckPointLevel;
    public bool IsVideoAdWatchedColor;
    public bool PlayedOnceTheGame;
    public bool ShouldUseTimeMechanic;

    public PlayerData(GameManagerSc gmsc)
    {
        CurrentLevel = gmsc.CurrentLevel;
        IsVCON = gmsc.IsVoiceOn;
        IsVBON = gmsc.IsVibrationOn;
        NeedToLoad = gmsc.NeedToLoad;
        Hearts = gmsc.Hearts;
        RealCheckPointLevel = gmsc.CheckPointLevel;
        IsVideoAdWatchedColor = gmsc.IsColorAdWatched;
        PlayedOnceTheGame = gmsc.PlayerOnceGameGms;
        ShouldUseTimeMechanic = gmsc.ShouldUseTimeMechanic;
    }
    public PlayerData()
    {
        CurrentLevel = 0;
        IsVCON = true;
        IsVBON = true;
        NeedToLoad = false;
        Hearts = 3;
        RealCheckPointLevel = 0;
        IsVideoAdWatchedColor = false;
        PlayedOnceTheGame = false;
        ShouldUseTimeMechanic = false;
    }

}
