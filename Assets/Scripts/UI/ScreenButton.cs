using UnityEngine;
using UnityEngine.UI;

public class ScreenButton : MonoBehaviour
{
    [HideInInspector] public Color originalColor;

    private Button button;
    private Image image;

    void Awake()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        originalColor = image.color;

        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        ButtonManager.Instance.HighlightButton(this);
    }

    public void SetSelected()
    {
        image.color = originalColor * 0.7f; // Darken slightly
        button.interactable = false;
    }

    public void Restore()
    {
        if (image != null)
        {
            image.color = originalColor;
            button.interactable = true;
        }
    }
}