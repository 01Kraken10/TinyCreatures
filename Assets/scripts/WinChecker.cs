using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinChecker : MonoBehaviour
{
    public GameObject GameUI, WinUI;
    void Update()
    {
        if(transform.childCount == 0){
            Time.timeScale = 0;
            GameUI.SetActive(false);
            WinUI.SetActive(true);
        }
    }
}
