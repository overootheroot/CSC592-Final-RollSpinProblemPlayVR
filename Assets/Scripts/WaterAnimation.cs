
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class WaterAnimation : MonoBehaviour
{
    [Header("Water Flow Speed")]
    public float speedX = 0.035f;
    public float speedY = 0.020f;

    [Header("Normal Map Speed")]
    public float normalSpeedX = -0.025f;
    public float normalSpeedY = 0.015f;

    private Material waterMaterial;

    void Start()
    {
        waterMaterial = GetComponent<Renderer>().material;
    }

    void Update()
    {
        float time = Time.time;

        Vector2 waterOffset = new Vector2(
            Mathf.Repeat(time * speedX, 1f),
            Mathf.Repeat(time * speedY, 1f)
        );

        Vector2 normalOffset = new Vector2(
            Mathf.Repeat(time * normalSpeedX, 1f),
            Mathf.Repeat(time * normalSpeedY, 1f)
        );

        waterMaterial.SetTextureOffset(
            "_BaseMap", waterOffset
        );

        waterMaterial.SetTextureOffset(
            "_BumpMap", normalOffset
        );
    }

    void OnDestroy()
    {
        if (waterMaterial != null)
            Destroy(waterMaterial);
    }
}
