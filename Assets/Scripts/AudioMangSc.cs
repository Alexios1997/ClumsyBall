using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioMangSc : MonoBehaviour
{

    public AudioSource musicSource;
    public AudioSource AmbientMusic;
    public GameObject gmsc;
    public float lowPitchRange = .99f;
    public float highPitchRange = 1.02f;
    public bool ShouldEndEverything;

#pragma warning disable 0649
    [Header("Common SFXs")]


    [SerializeField] private AudioClip buttonSfx;
    [SerializeField] private AudioClip levelCompletedSfx;
    [SerializeField] private AudioClip failSfx;
    [SerializeField] private AudioClip bounceSfx;

#pragma warning restore 0649

    public void Start()
    {
        if (gmsc.GetComponent<GameManagerSc>().IsVoiceOn)
        {
            musicSource.volume = 0.8f;
            AmbientMusic.volume = 0.2f;
            ShouldEndEverything = false;


        }
        else
        {
            musicSource.volume = 0;
            AmbientMusic.volume = 0;
            ShouldEndEverything = true;
        }

    }

    public void PlayButtonSFX()
    {
        musicSource.clip = buttonSfx;
        musicSource.Play();
    }
    public void PlayJumpSFX()
    {
        musicSource.clip = bounceSfx;
        musicSource.Play();
    }
    public void PlayFailSFX()
    {
        musicSource.clip = failSfx;
        musicSource.Play();
    }
    public void PlayLevelWonSFX()
    {
        musicSource.clip = levelCompletedSfx;
        musicSource.Play();
    }

    public void WithSFX()
    {
        gmsc.GetComponent<GameManagerSc>().IsVoiceOn = !gmsc.GetComponent<GameManagerSc>().IsVoiceOn;
        ShouldEndEverything = !ShouldEndEverything;
        if (ShouldEndEverything)
        {
            musicSource.volume = 0;
            AmbientMusic.volume = 0;
        }
        else
        {
            musicSource.volume = 0.8f;
            AmbientMusic.volume = 0.2f;
        }
       
    }
    public void NoAudio()
    {
        musicSource.volume = 0;
        AmbientMusic.volume = 0;
    }
    public void Audio()
    {
        musicSource.volume = 0.8f;
        AmbientMusic.volume = 0.2f;
    }

}
