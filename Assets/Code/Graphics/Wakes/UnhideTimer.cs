using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnhideTimer : MonoBehaviour
{
    public GameObject child;
    public float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        child.SetActive(false);

        yield return new WaitForSecondsRealtime(timer);

        child.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
