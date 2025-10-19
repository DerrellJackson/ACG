using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpperLayerSMB : StateMachineBehaviour
{
    [SerializeField] float blendSpeed = 2;

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float current = animator.GetLayerWeight(layerIndex);
        float target = animator.GetFloat("UpperWeightGoal");
        float newWeight = Mathf.MoveTowards(current, target, Time.deltaTime * blendSpeed);

        animator.SetLayerWeight(layerIndex, newWeight);
    }
}
