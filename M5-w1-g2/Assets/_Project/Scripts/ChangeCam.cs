using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
public class ChangeCam : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera[] cams;
    private int camSelected=0;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {

            if (camSelected>=cams.Length-1)
            {
                Debug.Log("resseta");
                camSelected = 0;
                for(int i = 0; i < cams.Length; i++)
                {
                    cams[i].Priority = 0;
                }
            }
            else
            {
                camSelected += 1;
                Debug.Log("ha aggiunt " + camSelected);
            }
            Debug.Log("premuto");
            cams[camSelected].Priority += 1;
            Debug.Log(cams.Length); 
            Debug.Log("numero corrente" + camSelected);
        }
    }
}
