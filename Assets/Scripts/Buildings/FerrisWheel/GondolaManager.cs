using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class GondolaManager : MonoBehaviour
{
    public List<Gondola> gondolas = new();
    public FerrisWheelLoadingZone loadingZone;
    public LoadingController loadingController;
    public FerrisWheel ferrisWheel;

    public event Action<Gondola> LoadableGondolaReady;
    public Gondola LoadableGondola;

    private void Update()
    {
        CheckForLoadableGondolas();
    }

    public void CheckForLoadableGondolas()
    {
       
        foreach(Gondola gondola in gondolas)
        {
            if(CollisionManager.AABB(gondola.transform.position, loadingZone) && ferrisWheel.IsLoadableBySpeed && gondola.passengers.Count != gondola.capacity)
            {
                LoadableGondolaReady(gondola);
                LoadableGondola = gondola;
                return;
            }
        }

        LoadableGondola = null;

    }

}
