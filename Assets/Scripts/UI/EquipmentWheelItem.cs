using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentWheelItem : MonoBehaviour
{
    [SerializeField] Image icon;

    EquipmentWheel wheel;
    EquipmentData data;

    public EquipmentWheelItem Initialize(EquipmentWheel wheel, EquipmentData data)
    {
        this.wheel = wheel;
        this.data = data;
        icon.sprite = data.Icon;
        return this;
    }

    public void OnClick()
    {
        wheel.Select(data);
    }
}
