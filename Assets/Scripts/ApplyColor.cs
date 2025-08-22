using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ApplyColor : MonoBehaviour
{
    public FlexibleColorPicker fcp;
    public Material mat;
    public Material finishpartclMat;
    public GameObject Gmsc;
    public GameObject WindPart;

    private void Start()
    {
        
    }
    private void Update()
    {
        if (Gmsc.GetComponent<GameManagerSc>().IsColorAdWatched)
        {
            Gmsc.GetComponent<GameManagerSc>().ButtonColorAD.SetActive(false);
            mat.color = fcp.color;

            finishpartclMat.SetColor("_EmissionColor", fcp.color);
            finishpartclMat.SetColor("_Color", fcp.color);
            var main = WindPart.GetComponent<ParticleSystem>().main;
            main.startColor  = fcp.color;
            
        }
        else
        {
            Gmsc.GetComponent<GameManagerSc>().ButtonColorAD.SetActive(true);
        }
       
    }
}
