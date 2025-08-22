using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyBoom : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DestoyItIn4Sec());
    }
    IEnumerator DestoyItIn4Sec()
    {

        yield return new WaitForSeconds(2.0f);
        Destroy(gameObject);
    }
}
