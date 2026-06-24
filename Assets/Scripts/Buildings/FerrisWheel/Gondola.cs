using System.Collections.Generic;
using UnityEngine;

public class Gondola : MonoBehaviour
{
    [SerializeField] private Transform hinge;       
    [SerializeField] private float armLength = 1.5f;

    public int capacity;
    public List<Transform> seatSpots = new();

    public List<Character> passengers = new List<Character>();
    public bool IsInLoadingZone;

    private void Update()
    {
        Vector3 hingePos = hinge.position;
        transform.position = hingePos + Vector3.down * armLength;

        transform.rotation = Quaternion.identity;
    }

}
