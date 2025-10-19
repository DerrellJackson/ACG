using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCircle : MonoBehaviour
{
    private LineRenderer lineRenderer;
    public int segments = 100;
    public float radius = 3f;
    public float blinkSpeed = 2f;

    private Color baseColor = new Color(0.5f, 0.8f, 1f, 1f);
    private bool fadingOut = true;

    void Start()
    {
        // Create LineRenderer via code
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = segments + 1;
        lineRenderer.loop = true;
        lineRenderer.useWorldSpace = false;
        lineRenderer.widthMultiplier = 0.05f;

        // Set default material and color
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = baseColor;
        lineRenderer.endColor = baseColor;

        DrawCircle();
    }

    public IEnumerator BlinkCircleCoroutine()
    {
        float alpha = 1f; // Start fully visible or tweak as needed

        while (true)
        {
            float delta = blinkSpeed * Time.deltaTime;
            alpha += fadingOut ? -delta : delta;

            if (alpha <= 0f)
            {
                alpha = 0f;
                fadingOut = false;
            }
            else if (alpha >= 1f)
            {
                alpha = 1f;
                fadingOut = true;
            }

            Color blinkColor = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            lineRenderer.startColor = blinkColor;
            lineRenderer.endColor = blinkColor;

            yield return null; // Wait for next frame
        }
    }

    public void DrawCircle()
    {
        float angle = 0f;
        for (int i = 0; i <= segments; i++)
        {
            float x = Mathf.Cos(Mathf.Deg2Rad * angle) * radius;
            float z = Mathf.Sin(Mathf.Deg2Rad * angle) * radius;
            lineRenderer.SetPosition(i, new Vector3(x, 0f, z));
            angle += 360f / segments;
        }
    }
    private Coroutine blinkRoutine;

    public void StartBlinking()
    {
        if (blinkRoutine == null)
            blinkRoutine = StartCoroutine(BlinkCircleCoroutine());
    }
    public void StopBlinking()
    {
        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
            SetBlinkAlpha(0f); // Make invisible
        }
    }
    public void SetBlinkAlpha(float alpha)
    {
        Color blinkColor = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
        lineRenderer.startColor = blinkColor;
        lineRenderer.endColor = blinkColor;
    }
}
