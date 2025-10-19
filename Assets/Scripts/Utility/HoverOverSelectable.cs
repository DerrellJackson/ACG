using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class HoverOverSelectable : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public float scaleModifier = 0.1f;
    private Vector3 defaultScale;

	[HideInInspector]public bool isHovered = false;
    private Selectable selectable;

    private void Awake()
    {
        SetDefaultScale();
        selectable = GetComponent<Selectable>();
    }

    public void SetDefaultScale()
    {
        defaultScale = transform.localScale;
    }
    public void GetDefaultScale()
    {
        transform.localScale = defaultScale;
    }
    public void SetHoveredScale()
    {
       GetHoveredScale();
    }

    public Vector3 GetHoveredScale()
    {
       return transform.localScale = defaultScale + new Vector3(scaleModifier, scaleModifier, scaleModifier);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        transform.localScale = defaultScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (selectable.IsInteractable())
        {
            isHovered = true;
            transform.localScale = GetHoveredScale();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        transform.localScale = defaultScale;
    }

    private void OnDisable()
    {
        isHovered = false;
    }
}
