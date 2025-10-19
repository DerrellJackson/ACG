using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WateringCanEquipment : Equipment<WateringCanInteraction>
{
    // public override Type InteractionType => typeof(WateringCanInteraction);

    public override bool RequiresInteractable => true;
}
