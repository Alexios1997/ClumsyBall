using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PlayerScript : MonoBehaviour
{

    public ParticleSystem WindPart;

    //Vars for SwipeDown
    private Vector2 FingerDownPosition;
    private Vector2 FingerUpPosition;
    private bool StartTime = true;
    public GameObject TimerSlowMech;
    public GameObject TimeSlider;
    private bool FallFill = false;
    private float timer = 5.0f;

    Rigidbody rb;
    private bool OnceTc = false;
    //Real Thrust is 10f , I have changed it to 100 for faster testing
    private float Thrust = 15f;
    //Animator playerAnim;
    public bool IsHeDead = false;
    public GameObject RealCanvas;
    public GameObject Hand;
    public GameObject Circle;
    public GameObject TxtReach;
    public GameObject HeartGrp;
    public ParticleSystem DestroyingParticle;
    public Transform Child;
    public GameObject AudioMang;

    public bool Won = false;

 
    public ParticleSystem FinishPart;

    public ParticleSystem AtmospPart;
    private GameObject FinishLine;
    public string PathName;
    public bool CanPlay = false;
    private bool OneAndOnly = true;
    public GameObject gmSc;


    public GameObject SliderB;
    private float StartingDist;
    private float TheActualDist = 0;
    
    private void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        //playerAnim = gameObject.GetComponent<Animator>();
        Child = gameObject.transform.GetChild(1);
        FinishLine = GameObject.FindGameObjectWithTag("Finish");
        StartingDist = Vector3.Distance(FinishLine.transform.position, transform.position);
        SliderB.GetComponent<Slider>().value = TheActualDist;
        CanPlay = false;
        TimeSlider.GetComponent<Image>().fillAmount = 1;

    }
    // Update is called once per frame
    private void Update()
    {
        #region Distance Field


        float dist = Vector3.Distance(FinishLine.transform.position, transform.position);
        TheActualDist = 1 - dist / StartingDist;
        SliderB.GetComponent<Slider>().value = TheActualDist;

        if (Won && OneAndOnly)
        {

            OneAndOnly = false;
            CanPlay = false;

            StartCoroutine(FinishThePath());
            
            
        }

        #endregion


        if (FallFill)
        {
            timer -= Time.deltaTime;
            

            TimeSlider.GetComponent<Image>().fillAmount =  (timer / 5);
            if (TimeSlider.GetComponent<Image>().fillAmount <= 0)
            {
                FallFill = false;
                timer = 0.0f;
            }

        }
        else if(FallFill == false && StartTime == false)
        {
            timer += Time.deltaTime;
            TimeSlider.GetComponent<Image>().fillAmount += 0.003f;
            if (TimeSlider.GetComponent<Image>().fillAmount == 1)
            {
                FingerUpPosition = new Vector2(0.0f, 0.0f);
                FingerDownPosition = new Vector2(0.0f, 0.0f);
                timer = 5.0f;
                StartTime = true;
            }
        }
        
        


        if ( Input.touchCount > 0 && CanPlay)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began && OnceTc)
            {
                rb.velocity = Vector3.up * Thrust;
                AudioMang.GetComponent<AudioMangSc>().PlayJumpSFX();
                Instantiate(WindPart, this.transform.position, Quaternion.identity);
                Hand.SetActive(false);
                Circle.SetActive(false);
                TxtReach.SetActive(false);
                HeartGrp.SetActive(true);
                SliderB.SetActive(true);

                OnceTc = false;
            }

            if(touch.phase == TouchPhase.Ended)
            {

                OnceTc = true;
            }
            
            
            //playerAnim.SetBool("DidJump",true);
            //playerAnim.SetBool("DidHitGround", false);
            

        }
        else
        {
            rb.AddForce(Physics.gravity, ForceMode.Acceleration);
            //playerAnim.SetBool("DidJump", false);
        }

        if (gmSc.GetComponent<GameManagerSc>().ShouldUseTimeMechanic && StartTime && CanPlay)
        {
            
            //showUiTime;
            foreach(Touch touch in Input.touches)
            {
                if (touch.phase == TouchPhase.Began)
                {
                    FingerUpPosition = touch.position;
                    FingerDownPosition = touch.position;
                }
                if(touch.phase == TouchPhase.Ended)
                {
                    FingerDownPosition = touch.position;

                }
            }
            if (FingerUpPosition.y > FingerDownPosition.y)
            {
                Debug.Log("SwipedDown");
                StartTime = false;
                FallFill = true;
                StartCoroutine(SlowFunc());

                

                

            }
        }

        if (IsHeDead && CanPlay==false)
        {
            Debug.Log(IsHeDead);
            IsHeDead = false;
            //Debug.Log(gmSc.GetComponent<GameManagerSc>().Hearts);
            gmSc.GetComponent<GameManagerSc>().Hearts = gmSc.GetComponent<GameManagerSc>().Hearts - 1;
            Child.GetComponent<SkinnedMeshRenderer>().sharedMesh = null;
            AudioMang.GetComponent<AudioMangSc>().PlayFailSFX();
            StartCoroutine(Die());


        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if( collision.gameObject.tag == "Ground")
        {
            //playerAnim.SetBool("DidHitGround", true);
        }
    }
    IEnumerator Die()
    {
        Instantiate(DestroyingParticle, this.transform.position, Quaternion.identity);
        if (gmSc.GetComponent<GameManagerSc>().IsVibrationOn)
        {
            Handheld.Vibrate();
        }
        yield return new WaitForSeconds(1.0f);
        if (gmSc.GetComponent<GameManagerSc>().Hearts <= 0)
        {

            RealCanvas.GetComponent<AllUiVar>().LevelUi.SetActive(false);
            gmSc.GetComponent<GameManagerSc>().GameOverMenu.SetActive(true);
        }
        else
        {
            gmSc.GetComponent<GameManagerSc>().SaveData();
            SceneManager.LoadScene("SaveIt");
        }
        
       
    }
    IEnumerator FinishThePath()
    {
        iTween.MoveTo(gameObject, iTween.Hash("path", iTweenPath.GetPath(PathName), "easetype", iTween.EaseType.linear, "time", 1.0f));


        yield return new WaitForSeconds(1.0f);


        Instantiate(FinishPart, this.transform.position, Quaternion.identity);
        Child.GetComponent<SkinnedMeshRenderer>().sharedMesh = null;
        
        StartCoroutine(FinishEverything());

       
    }
    IEnumerator FinishEverything()
    {
        
        yield return new WaitForSeconds(1.2f);
        AudioMang.GetComponent<AudioMangSc>().PlayLevelWonSFX();
        if (gmSc.GetComponent<GameManagerSc>().IsVibrationOn)
        {
            Handheld.Vibrate();
        }
        
        gmSc.GetComponent<GameManagerSc>().CurrentLevel++;
        gmSc.GetComponent<GameManagerSc>().NeedToLoad = true;
        gmSc.GetComponent<GameManagerSc>().SaveData();
        Instantiate(AtmospPart, this.transform.position, Quaternion.identity);
        
        if (gmSc.GetComponent<GameManagerSc>().CurrentLevel == 20)
        {

            RealCanvas.GetComponent<AllUiVar>().LevelUi.SetActive(false);
            RealCanvas.GetComponent<AllUiVar>().FinishGameUi.SetActive(true);
        }
        else
        {
            RealCanvas.GetComponent<AllUiVar>().MoveInWinUi();
        }
       
        
    }
    IEnumerator SlowFunc()
    {
        for (int i = 0; i < FindObjectsOfType<ParticleFollowPath>().Length; i++)
        {
            FindObjectsOfType<ParticleFollowPath>()[i].time = 16f;
            FindObjectsOfType<ParticleFollowPath>()[i].ShouldGetInTween = true;
        }
        yield return new WaitForSeconds(5.0f);

        for (int i = 0; i < FindObjectsOfType<ParticleFollowPath>().Length; i++)
        {
            FindObjectsOfType<ParticleFollowPath>()[i].time = 8f;
            FindObjectsOfType<ParticleFollowPath>()[i].ShouldGetInTween = true;
        }

    }
    public void SetPlayer()
    {
        CanPlay = true;

        
    }
}
