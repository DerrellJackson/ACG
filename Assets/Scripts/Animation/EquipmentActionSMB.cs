using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentActionSMB : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetLayerWeight(1, 0);
        animator.SetFloat("UpperWeightGoal", 0);
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetLayerWeight(1, 1);
        animator.SetFloat("UpperWeightGoal", 1);
    }
}
