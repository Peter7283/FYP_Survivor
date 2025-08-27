using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class RunButton : MonoBehaviour
{
    private Button button;
    private bool isPressed;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        isPressed = !isPressed;
    }

    public bool IsPressed()
    {
        return isPressed;
    }

    // For Input System binding
    public void OnRun(InputValue value)
    {
        if (value.isPressed)
        {
            isPressed = !isPressed;
        }
    }
}