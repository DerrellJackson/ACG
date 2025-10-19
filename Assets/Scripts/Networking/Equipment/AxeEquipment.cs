using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AxeEquipment : Equipment<AxeInteraction>
{
    public override bool RequiresInteractable => false;
}
