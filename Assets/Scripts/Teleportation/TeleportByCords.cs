using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Not using a transform for precise location. If need a transform use TeleportByTransform instead.
public class TeleportByCords : MonoBehaviour
{
    [Header("Teleport Destination")]
    public Vector3 teleportPosition;
    public Vector3 teleportEulerRotation;

    [Header("Detection Settings")]
    public float detectionRadius = 1.5f;
    public LayerMask playerLayer;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;
    public float cooldown = 2f;

    public bool RestrictJump = false;

    private HashSet<NavmeshController> cooldownPlayers = new HashSet<NavmeshController>();
    private Quaternion teleportRotation => Quaternion.Euler(teleportEulerRotation);

    void Update()
    {
        if (ScreenFader.Instance == null) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, playerLayer);

        foreach (var hit in hits)
        {
            var controller = hit.GetComponent<NavmeshController>();
            if (controller != null && !cooldownPlayers.Contains(controller))
            {
                StartCoroutine(FadeTeleport(controller));
                cooldownPlayers.Add(controller);

                if (RestrictJump)
                {
                    controller.GetComponent<Character>().JumpDisabled = true;
                }

                if (!RestrictJump)
                {
                    controller.GetComponent<Character>().JumpDisabled = false;
                }

            }
        }
    }

    IEnumerator FadeTeleport(NavmeshController controller)
    {
        ScreenFader.Instance.FadeOut(fadeDuration);
        yield return new WaitForSeconds(fadeDuration + 0.1f);

        controller.Teleport(teleportPosition, teleportRotation);

        yield return new WaitForSeconds(0.1f);
        ScreenFader.Instance.FadeIn(fadeDuration);

        yield return new WaitForSeconds(cooldown);
        cooldownPlayers.Remove(controller);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(teleportPosition, 0.3f);
        Gizmos.DrawLine(transform.position, teleportPosition);
    }

}
