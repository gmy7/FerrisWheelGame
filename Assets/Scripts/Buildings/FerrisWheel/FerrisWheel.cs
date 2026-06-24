using System;
using System.Collections.Generic;
using UnityEngine;

public class FerrisWheel : MonoBehaviour
{
    public float loadingSpeedReq = -0.5f;
    public float LoadingSpeedRequired
    {
        get { return loadingSpeedReq; }
        set { loadingSpeedReq = value; }
    }
    [SerializeField] private bool isLoadableBySpeed;
    public bool IsLoadableBySpeed //This is true when the car is moving slow enough to load passengers
    {
        get { return isLoadableBySpeed; }
        set 
        {
            if (isLoadableBySpeed != value) 
            {
                isLoadableBySpeed = value;
            }

        }
    }
    

    private void Start()
    {
        LoadingSpeedRequired = loadingSpeedReq;
        IsLoadableBySpeed = true;
    }
}
