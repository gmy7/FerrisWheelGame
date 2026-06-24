using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    [SerializeField] private SelectionManager selectionManager;

    private void Update()
    {
        Vector2 trueMousePos = Mouse.current.position.ReadValue();
        Vector3 mosWorldPos = Camera.main.ScreenToWorldPoint(trueMousePos);
        mosWorldPos.z = 0f;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            ISelectable selection = selectionManager.TryToSelect(mosWorldPos);
            if (selection != null) 
            {
                selection.Select();
            }
        }

    }
}
