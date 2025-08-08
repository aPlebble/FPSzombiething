using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rifle1Recoil : MonoBehaviour
{
    public GameObject Rifle_00;
    private bool canFire = true;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) && canFire == true)
        {
            StartCoroutine(StartRecoil());
        }
    }

    IEnumerator StartRecoil()
    {
        Rifle_00.GetComponent<Animator>().Play("RifleRecoil");
        canFire = false;
        yield return new WaitForSeconds(0.2f);
        canFire = true;
    }
}
