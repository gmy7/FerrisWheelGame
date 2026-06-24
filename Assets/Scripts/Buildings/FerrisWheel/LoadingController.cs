using UnityEngine;

public class LoadingController : MonoBehaviour
{
    [SerializeField] private PanelInputService panelInputService;
    public QueueController queueController;
    [SerializeField] private FerrisWheel ferrisWheel;
    [SerializeField] private GondolaManager gondolaManager;
    
    public Gondola LoadableGondola => gondolaManager.LoadableGondola;


    public void GondolaMadeLoadable(Gondola gondola)
    {
        for (int i = 0; i < gondola.capacity; i++) 
        {
            Character frontOfTheLineCharacter = queueController.DequeueCharacter();
            if(frontOfTheLineCharacter == null)
                return;

            StartLoadCharacter(frontOfTheLineCharacter);
        }
    }

    public void StartLoadCharacter(Character character)
    {
        if (LoadableGondola == null)
            return;

        character.transform.localScale = new Vector3(0.7f, 0.7f);
        character.MoveToTransform(LoadableGondola.seatSpots[LoadableGondola.passengers.Count]);
        character.transform.SetParent(LoadableGondola.seatSpots[LoadableGondola.passengers.Count]);
        LoadableGondola.passengers.Add(character);
    }

    public void EnterWheelCar(Character character)
    {
    }
}
