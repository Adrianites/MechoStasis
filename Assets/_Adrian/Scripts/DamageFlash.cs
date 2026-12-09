
using UnityEngine;
using System.Collections;

public class DamageFlash : MonoBehaviour
{
    private Renderer[] renderers;
    private MaterialPropertyBlock block;
    private Coroutine flashRoutine;

    public Color baseColor = Color.red;
    public Color shade1 = Color.red;
    public Color shade2 = Color.red;

    public float flashDuration = 0.15f;

    private static readonly int BaseColor =
        Shader.PropertyToID("_BaseColor");

    private static readonly int Shade1 =
        Shader.PropertyToID("_1st_ShadeColor");

    private static readonly int Shade2 =
        Shader.PropertyToID("_2nd_ShadeColor");

    private Color[][] originalColors;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        block = new MaterialPropertyBlock();


        originalColors = new Color[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = new Color[3];

            Material mat = renderers[i].sharedMaterial;

            if (mat.HasProperty(BaseColor))
                originalColors[i][0] = mat.GetColor(BaseColor);

            if (mat.HasProperty(Shade1))
                originalColors[i][1] = mat.GetColor(Shade1);

            if (mat.HasProperty(Shade2))
                originalColors[i][2] = mat.GetColor(Shade2);
        }
    }

    public void FlashRed()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        foreach (Renderer rend in renderers)
        {
            rend.GetPropertyBlock(block);

            block.SetColor(BaseColor, baseColor);
            block.SetColor(Shade1, shade1);
            block.SetColor(Shade2, shade2);

            rend.SetPropertyBlock(block);
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer rend = renderers[i];

            rend.GetPropertyBlock(block);

            block.SetColor(BaseColor, originalColors[i][0]);
            block.SetColor(Shade1, originalColors[i][1]);
            block.SetColor(Shade2, originalColors[i][2]);

            rend.SetPropertyBlock(block);
        }

        flashRoutine = null;
    }
}
