using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetEquipment : Equipment<NetInteraction>
{
    // public override Type InteractionType => typeof(NetInteraction);

    public override bool RequiresInteractable => false;
}
