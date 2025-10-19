using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentWheel : WorldUI
{
    [SerializeField] float animationDuration;
    [SerializeField] float radiusFactor;
    [SerializeField] float rotationFactor;
    [SerializeField] AnimationCurve radiusCurve;
    [SerializeField] AnimationCurve rotationCurve;
    [SerializeField] AnimationCurve scaleCurve;

    Character character;
    readonly List<EquipmentWheelItem> items = new();
    Transform target;
    float t = 0;
    bool isOpening;

    public void Initialize(Character character)
    {
        this.character = character;
        target = character.CenterPoint;
        for (int i = 0; i < character.Equipments.Count; i++)
        {
            items.Add(Instantiate(ResourcesManager.instance.equipmentWheelItemPrefab, transform).Initialize(this, character.Equipments.Get(i).Data));
        }
    }

    public void Open()
    {
        isOpening = true;
        gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(items[character.EquipmentIndex].gameObject);
    }

    public void Close()
    {
        isOpening = false;
    }

    public void Select(EquipmentData data)
    {
        character.SelectEquipment(data);
    }

    public override void LateUpdate()
    {
        base.LateUpdate();
        transform.position = target.position;
    }

    void Update()
    {
        if (isOpening)
        {
            t = Mathf.MoveTowards(t, 1, Time.deltaTime / animationDuration);
            Animate();
        }
        else
        {
            t = Mathf.MoveTowards(t, 0, Time.deltaTime / animationDuration);
            Animate();
            if (t == 0) gameObject.SetActive(false);
        }

        void Animate()
        {
            float degrees = 360f / items.Count;
            for (int i = 0; i < items.Count; i++)
            {
                float rotationOffset = rotationCurve.Evaluate(t) * rotationFactor;
                float rotation = (degrees * i + rotationOffset) * Mathf.Deg2Rad;
                float radius = radiusCurve.Evaluate(t) * radiusFactor;
                float scale = scaleCurve.Evaluate(t);

                items[i].transform.localPosition = new Vector3(radius * Mathf.Cos(rotation), radius * Mathf.Sin(rotation));
                items[i].transform.localScale = Vector3.one * scale;
            }
        }
    }
}
