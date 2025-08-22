using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;
public class BannerAd : MonoBehaviour
{
    /*
     * #if  UNITY_IOS
     * #elif UNITY_ANDROID
     * #endif
     */

    //public GameObject Gmsc;
    private string AndroidunityGameID = "4410811";
    private bool testMode = false;
    private string iosID = "4410810";
    private string adUnitId = "Banner_Android";

    void Start()
    {
        

        Advertisement.Initialize(AndroidunityGameID, testMode);
        StartCoroutine(ShowBannerWhenInit());
    }
    IEnumerator ShowBannerWhenInit()
    {
        while (!Advertisement.isInitialized)
        {
            yield return new WaitForSeconds(0.5f);
        }
        Advertisement.Banner.SetPosition(BannerPosition.BOTTOM_CENTER);
        
        Advertisement.Banner.Show(adUnitId);
    }
}
