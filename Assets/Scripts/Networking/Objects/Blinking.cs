using System.Collections;
using UnityEngine;

public class Blinking : MonoBehaviour
{
    public Renderer headRenderer;
    public Texture2D blinkMaterial;
    public Texture2D normalMaterial;
    public Texture2D iris;

    public float blinkDuration = 0.1f;
    public float minBlinkDelay = 2f;
    public float maxBlinkDelay = 5f;

    private Material blinkMatInstance;
    private Material irisMatInstance;

    void Start()
    {
        // Cache material instances to avoid modifying shared materials
        if (headRenderer.materials.Length >= 3)
        {
            blinkMatInstance = headRenderer.materials[1];
            irisMatInstance = headRenderer.materials[2];
        }

        StartCoroutine(BlinkRoutine());
    }

    void SetBlinkState(bool isBlinking)
    {
        if (blinkMatInstance != null && irisMatInstance != null)
        {
            blinkMatInstance.SetTexture("_Overlay", isBlinking ? blinkMaterial : normalMaterial);
            irisMatInstance.SetTexture("_Overlay", isBlinking ? null : iris);
        }
    }

    IEnumerator BlinkOnce()
    {
        SetBlinkState(true);
        yield return new WaitForSeconds(blinkDuration);
        SetBlinkState(false);
    }

    IEnumerator BlinkRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minBlinkDelay, maxBlinkDelay));
            yield return BlinkOnce();
        }
    }
}