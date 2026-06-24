using UnityEngine;
using UnityEngine.UI;

public class PanelInputService : MonoBehaviour
{
    [SerializeField] private Sprite topSprite;
    [SerializeField] private Sprite middleSprite;
    [SerializeField] private Sprite bottomSprite;

    [SerializeField] private Scrollbar slider;
    [SerializeField] private Image sr;
    [SerializeField] private FerrisWheelMotor motor;

    private void Awake()
    {
        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float newValue)
    {
        if(newValue > 0.6f)
        {
            sr.sprite = topSprite;
        }
        else if(newValue > 0.3f)
        {
            sr.sprite = middleSprite;
        }
        else
        {
            sr.sprite = bottomSprite;
        }

        motor.ChangeDesiredSpeed(newValue);
    }

    public void LockPanel(bool isLock)
    {
        slider.interactable = !isLock;
    }
}
