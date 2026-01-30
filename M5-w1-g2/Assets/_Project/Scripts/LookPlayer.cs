using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class LookPlayer : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera[] cams;
    [SerializeField] private Animator animP;
   
    [SerializeField] private Animation one;
    [SerializeField] private Animation two;


    private int camSelected = 0;

    private void Start()
    {
        StartCoroutine(CamChange());
    }

    IEnumerator CamChange()
    {
        camSelected++;
        cams[camSelected].Priority += 1;
        yield return new WaitForSeconds(animP.GetCurrentAnimatorStateInfo(0).length);
        camSelected++;
        cams[camSelected].Priority += 1;
        animP.SetTrigger("Active");
        yield return new WaitForSeconds(animP.GetCurrentAnimatorStateInfo(0).length);
        camSelected = 0;
        cams[camSelected].Priority += 1;
        for (int i = 0; i < cams.Length; i++)
        {
            cams[i].Priority = 0;
        }
        yield return new WaitForSeconds(animP.GetCurrentAnimatorStateInfo(0).length);
    }
}
