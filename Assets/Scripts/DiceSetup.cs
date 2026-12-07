
using UnityEngine;

public class DiceSetup : MonoBehaviour
{
    [Header("Imported Models")]
    public Transform dice1;
    public Transform dice2;

    [Header("Dimensions")]
    public float diceSize = 0.20f;
    public float tableHeight = 0.85f;

    private void Start()
    {
        SetupDice();
    }

    [ContextMenu("Setup Dice")]
    public void SetupDice()
    {
        ConfigureDie(dice1, -0.48f, -0.05f);
        ConfigureDie(dice2, -0.20f, -0.05f);
    }

    private void ConfigureDie(
        Transform die, float x, float z)
    {
        if (die == null)
            return;

        die.localRotation = Quaternion.identity;
        die.localScale = Vector3.one;
        die.localPosition = Vector3.zero;

        Renderer[] renderers =
            die.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.LogWarning("No dice mesh found.");
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        float largestDimension = Mathf.Max(
            bounds.size.x,
            bounds.size.y,
            bounds.size.z);

        if (largestDimension <= 0f)
            return;

        float scale = diceSize / largestDimension;

        die.localScale = Vector3.one * scale;

        bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        Vector3 center =
            transform.InverseTransformPoint(bounds.center);

        float bottom =
            transform.InverseTransformPoint(
                new Vector3(
                    bounds.center.x,
                    bounds.min.y,
                    bounds.center.z)).y;

        die.localPosition += new Vector3(
            x - center.x,
            tableHeight + 0.005f - bottom,
            z - center.z);

        Debug.Log(die.name + " positioned successfully.");
    }
}
