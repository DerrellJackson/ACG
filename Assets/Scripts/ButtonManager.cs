using UnityEngine;
using System.Collections.Generic;

public class ButtonManager : MonoBehaviour
{
    public static ButtonManager Instance;

    public List<ScreenButton> buttons;
    public ScreenButton defaultSelectedButton;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        InitializeButtonStates();
    }

    void OnEnable()
    {
        InitializeButtonStates();
    }

    private void InitializeButtonStates()
    {
        foreach (var btn in buttons)
        {
            btn.Restore();
        }

        if (defaultSelectedButton != null)
        {
            defaultSelectedButton.SetSelected();
        }
    }

    public void HighlightButton(ScreenButton clicked)
    {
        foreach (var btn in buttons)
        {
            if (btn == clicked)
                btn.SetSelected();
            else
                btn.Restore();
        }
    }
}