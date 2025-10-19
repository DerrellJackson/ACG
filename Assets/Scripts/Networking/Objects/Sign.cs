using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sign : Entity
{
    [Networked] public Angle YawTarget { get; set; }
    [SerializeField] DialogueObject dialogue;
    public override void Spawned()
    {
        base.Spawned();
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
    public void DisplayNextSentence()
    {
        InterfaceManager.instance.dialogueSystem.DisplayNextSentence();
    }
}
