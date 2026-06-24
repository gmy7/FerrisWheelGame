using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QueueController : MonoBehaviour
{
    public LoadingController loader;
    public Transform endOfQueue;
    public Queue<Character> charactersInQueue = new();
    [SerializeField] private float distanceBetweenPeople;
    private Vector3 baseQueuePosition;


    public event Action<Character> CharacterEnteredQueue;

    private void Start()
    {
        baseQueuePosition = endOfQueue.transform.position;
    }

    public void EnqueueCharacter(Character character)
    {
        Debug.Log(character.name);

        charactersInQueue.Enqueue(character);
        character.FaceLeft(true);

        float xBackOfQueue = charactersInQueue.Count * distanceBetweenPeople + baseQueuePosition.x;
        endOfQueue.position = new Vector2(xBackOfQueue, endOfQueue.position.y);

        CharacterEnteredQueue?.Invoke(character);
    }

    public Character DequeueCharacter()
    {
        if(charactersInQueue.Count == 0) return null;

        List<Character> charsInQueue = charactersInQueue.ToList();
        for (int i = 1; i < charsInQueue.Count; i++)
        {
            charsInQueue[i].MoveToSpot(charsInQueue[i - 1].transform.position);
        }
        Character character = charactersInQueue.Dequeue();

        float xBackOfQueue = charactersInQueue.Count * distanceBetweenPeople + baseQueuePosition.x;
        endOfQueue.position = new Vector2(xBackOfQueue, endOfQueue.position.y);


        return character;
    }

    private void OnGUI()
    {
        if (GUI.Button(new Rect(10, 110, 150, 40), "Dequeue"))
        {
            Destroy(DequeueCharacter().gameObject);
        }
    }
}
