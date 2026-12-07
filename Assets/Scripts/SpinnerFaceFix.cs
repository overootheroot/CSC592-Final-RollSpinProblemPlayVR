
using UnityEngine;

[ExecuteAlways]
public class SpinnerFaceFix : MonoBehaviour
{
    public Material spinnerFaceMaterial;

    [Header("Texture Correction")]
    public bool flipHorizontal = true;
    public bool flipVertical = false;

    private void OnEnable()
    {
        FixTexture();
    }

    private void OnValidate()
    {
        FixTexture();
    }

    [ContextMenu("Fix Spinner Face")]
    public void FixTexture()
    {
        if (spinnerFaceMaterial == null)
            return;

        Vector2 tiling = new Vector2(
            flipHorizontal ? -1f : 1f,
            flipVertical ? -1f : 1f
        );

        Vector2 offset = new Vector2(
            flipHorizontal ? 1f : 0f,
            flipVertical ? 1f : 0f
        );

        spinnerFaceMaterial.SetTextureScale(
            "_BaseMap", tiling
        );

        spinnerFaceMaterial.SetTextureOffset(
            "_BaseMap", offset
        );
    }
}
