using UnityEngine;
using System.Collections;

public class DamageFlash : MonoBehaviour
{
    public Color baseColor = Color.red;
    public Color shade1 = Color.red;
    public Color shade2 = Color.red;
    public float flashDuration = 0.15f;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int Shade1 = Shader.PropertyToID("_1st_ShadeColor");
    private static readonly int Shade2 = Shader.PropertyToID("_2nd_ShadeColor");

    private Renderer[] renderers;
    private MaterialPropertyBlock block;
    private Coroutine flashRoutine;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        block = new MaterialPropertyBlock();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        flashRoutine = null;
        ResetColors();
    }

    public void FlashRed()
    {
        if (!isActiveAndEnabled)
            return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        ApplyFlashColors();
        yield return new WaitForSeconds(flashDuration);
        ResetColors();
        flashRoutine = null;
    }

    private void ApplyFlashColors()
    {
        block.Clear();
        block.SetColor(BaseColor, baseColor);
        block.SetColor(Shade1, shade1);
        block.SetColor(Shade2, shade2);

        foreach (Renderer rend in renderers)
            rend.SetPropertyBlock(block);
    }

    private void ResetColors()
    {
        block.Clear();

        foreach (Renderer rend in renderers)
            rend.SetPropertyBlock(block);
    }
}