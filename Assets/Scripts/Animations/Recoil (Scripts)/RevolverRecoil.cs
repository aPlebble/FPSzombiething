using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RevolverRecoil : MonoBehaviour
{
    public GameObject Revolver_LP;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(StartRecoil());
        }
    }

    IEnumerator StartRecoil()
    {
        Revolver_LP.GetComponent<Animator>().Play("RevolverRecoil");
        yield return new WaitForSeconds(0.20f);
        Revolver_LP.GetComponent<Animator>().Play("New State");
    }
}
