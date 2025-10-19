using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class ShopNPC : Entity
{
    [Networked] public Angle YawTarget { get; set; }

    [SerializeField] DialogueObject dialogue;

    public override void Spawned()
    {
        base.Spawned();
        YawTarget = transform.eulerAngles.y;
    }

    public override void FixedUpdateNetwork()
    {
        base.FixedUpdateNetwork();
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0, (float)YawTarget, 0), Runner.DeltaTime * 180);
    }

    public void Interact()
    {
        Rpc_Interact();
        InterfaceManager.instance.dialogueSystem.StartDialogue(dialogue.GetDialogue());
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    void Rpc_Interact(RpcInfo info = default)
    {
        Transform other = Runner.GetPlayerObject(info.Source).transform;
        Vector3 v = other.position - transform.position;
        YawTarget = Mathf.Rad2Deg * Mathf.Atan2(v.x, v.z);
    }

    Character GetLocalCharacter() => Runner.GetPlayerObject(Runner.LocalPlayer).GetBehaviour<Character>();

        public void BuyAction(DialogueHandler state)
    {
        InterfaceManager.instance.shopInventoryHandler.PopulateSlots(
            InventoryHandler.ContextState.Buy,
            GetBehaviour<Inventory>());

        InterfaceManager.instance.PrintCurrency(Runner);
        UIScreen.Focus(InterfaceManager.instance.shopInventoryHandler.screen);
    }

    public void SellAction(DialogueHandler state)
    {
        Character ch = GetLocalCharacter();
        InterfaceManager.instance.inventoryHandler.PopulateSlots(
            InventoryHandler.ContextState.Sell,
            ch.GetBehaviour<Inventory>());

        InterfaceManager.instance.PrintCurrency(Runner);
        UIScreen.Focus(InterfaceManager.instance.inventoryHandler.screen);
    }
}