using UnityEngine;

public class QueueManager : MonoBehaviour
{
    //Manages the references for Queueing and Loading elements of the Ride Queue

    [SerializeField] LoadingController loadingController; //Loads guests into avaiable gondolas
    [SerializeField] QueueController queueController; //Controls line queue and moves guest along line
    [SerializeField] GondolaManager gondolaManager; //Cycles through all cars and determines which one is loadable

    private void Awake()
    {
        gondolaManager.LoadableGondolaReady += loadingController.GondolaMadeLoadable;
        queueController.CharacterEnteredQueue += loadingController.StartLoadCharacter;
    }

}
