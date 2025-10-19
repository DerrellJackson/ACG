using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Works same as TeleportByCords, just using a transform to lock teleport instead. Attach to the GO so when the player touches it they teleport.
public class TeleportByTransform : MonoBehaviour
{
    [Header("Teleport Destination")]
    public Transform targetTransform;

    [Header("Detection Settings")]
    public float detectionRadius = 1.5f;
    public LayerMask playerLayer;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;
    public float cooldown = 2f;

    private HashSet<NavmeshController> cooldownPlayers = new HashSet<NavmeshController>();

    void Update()
    {
        if (targetTransform == null || ScreenFader.Instance == null) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, playerLayer);

        foreach (var hit in hits)
        {
            var controller = hit.GetComponent<NavmeshController>();
            if (controller != null && !cooldownPlayers.Contains(controller))
            {
                StartCoroutine(FadeTeleport(controller));
                cooldownPlayers.Add(controller);
            }
        }
    }

    IEnumerator FadeTeleport(NavmeshController controller)
    {
        ScreenFader.Instance.FadeOut(fadeDuration);
        yield return new WaitForSeconds(fadeDuration + 0.1f);

        controller.Teleport(targetTransform.position, targetTransform.rotation);

        yield return new WaitForSeconds(0.1f);
        ScreenFader.Instance.FadeIn(fadeDuration);

        yield return new WaitForSeconds(cooldown);
        cooldownPlayers.Remove(controller);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        if (targetTransform != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(targetTransform.position, 0.3f);
        }
    }
}
