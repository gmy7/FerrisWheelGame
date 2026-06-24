using System;
using UnityEngine;

public class FerrisWheelMotor : MonoBehaviour
{
    public float Speed { get; private set; }
    public FerrisWheel ferrisWheel;
    
    [SerializeField] private float acceleration;
    [SerializeField] private float breaking;
    [SerializeField] private float designatedSpeed;
    [SerializeField] private float topSpeed;

    //Negative = Going Clockwise - I.e. Being On/Moving
    private void Update()
    {
        if(designatedSpeed < Speed)
        {
            Speed = Mathf.Lerp(Speed, designatedSpeed, acceleration);
        }
        else
        {
            Speed = Mathf.Lerp(Speed, designatedSpeed, breaking);
        }
        if (Speed > 0)
        {
            Speed = 0;
        }

        ferrisWheel.transform.Rotate(0, 0, Speed * Time.deltaTime);

        if(Speed > ferrisWheel.loadingSpeedReq && !ferrisWheel.IsLoadableBySpeed)
        {
            ferrisWheel.IsLoadableBySpeed = true;
        }
        else if(Speed < ferrisWheel.loadingSpeedReq && ferrisWheel.IsLoadableBySpeed)
        {
            ferrisWheel.IsLoadableBySpeed = false;
        }
    }

    public void ChangeDesiredSpeed(float power)
    {
        power *= -1f - topSpeed;


        designatedSpeed = power;
    }
}
