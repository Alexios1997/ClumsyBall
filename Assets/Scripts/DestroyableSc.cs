using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyableSc : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DestoyItIn1Sec());
    }
    IEnumerator DestoyItIn1Sec()
    {

        yield return new WaitForSeconds(1.0f);
        Destroy(gameObject);
    }


}
