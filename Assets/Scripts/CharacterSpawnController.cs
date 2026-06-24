using UnityEngine;

public class CharacterSpawnController : MonoBehaviour
{
    [SerializeField] private CharacterManager characterManager;
    [SerializeField] private Character characterPrefab;
    [SerializeField] private Transform leftSpawn;
    [SerializeField] private Transform rightSpawn;

    int guestIndex = 0;
    public void SpawnCharacter(bool onLeft)
    {
        Character character = null;
        if (onLeft)
        {
            character = Instantiate(characterPrefab, leftSpawn.position, transform.rotation, characterManager.transform);
        }
        else
        {
            character = Instantiate(characterPrefab, rightSpawn.position, transform.rotation, characterManager.transform);
        }

        character.OnSpawn();
        character.name = "Guest " + guestIndex;
        characterManager.AddCharacter(character);

        guestIndex++;
    }

    private void OnGUI()
    {
        if (GUI.Button(new Rect(10, 10, 150, 40), "Spawn Right"))
        {
            SpawnCharacter(false);
        }

        if (GUI.Button(new Rect(10, 60, 150, 40), "Spawn Left"))
        {
            SpawnCharacter(true);

        }
    }
}
