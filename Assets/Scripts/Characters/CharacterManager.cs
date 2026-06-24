using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public List<Character> characters = new();
    public QueueController queueController;

    private void Start()
    {
        StartCoroutine(DetermineCharacterStateCR());
    }

    private IEnumerator DetermineCharacterStateCR()
    {
        while (true)
        {
            DetermineCharacterState();
            yield return new WaitForSeconds(1f);
        }
    }

    public void DetermineCharacterState()
    {
        foreach (Character character in characters)
        {
            if (character.state != Character.State.Idle)
                continue;

            character.MoveToTransform(queueController.endOfQueue);
            character.mover.DestinationReached += queueController.EnqueueCharacter;
            character.state = Character.State.Queuing;
        }
    }


    public void AddCharacter(Character selectable)
    {
        characters.Add(selectable);
    }

    public void RemoveCharacter(Character selectable)
    {
        characters.Remove(selectable);
    }
}
