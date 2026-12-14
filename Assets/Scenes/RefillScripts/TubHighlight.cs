
using UnityEngine;

public class TubHighlight : MonoBehaviour
{
    // Gold ring settings
    public Material goldMaterial;
    public float ringSize = 1.2f;
    public float ringThickness = 0.04f;

    // Enlargement settings
    public float hoverScale = 1.08f;
    public float scaleSpeed = 12f;

    private LineRenderer ring;
    private tub tubScript;
    private Collider tubCollider;

    private Vector3 originalScale;
    private bool hovering = false;
    private bool initialized = false;

    void Start()
    {
        tubScript = GetComponent<tub>();
        tubCollider = GetComponent<Collider>();

        // Save the tub's original size
        originalScale = transform.localScale;

        // Create the gold selection ring
        GameObject ringObject = new GameObject("GoldRing");

        ringObject.transform.SetParent(transform, false);

        ring = ringObject.AddComponent<LineRenderer>();

        ring.material = goldMaterial;
        ring.loop = true;
        ring.useWorldSpace = true;
        ring.positionCount = 48;

        ring.startColor = Color.white;
        ring.endColor = Color.white;

        ring.enabled = false;
        initialized = true;
    }

    // Detect mouse hovering
    void OnMouseOver()
    {
        hovering = true;
    }

    // Detect mouse leaving the tub
    void OnMouseExit()
    {
        hovering = false;
    }

    void LateUpdate()
    {
        if (!initialized)
            return;

        // Check if the player is inspecting a shelf
        bool inspecting =
            tubScript != null &&
            tubScript.game != null &&
            !tubScript.game.IsGameOver() &&
            tubScript.game.AnyShelfInspecting();

        // Reset when leaving a shelf or ending the game
        if (!inspecting)
        {
            hovering = false;
            transform.localScale = originalScale;
            ring.enabled = false;
            return;
        }

        // Determine the desired tub size
        Vector3 targetScale = hovering
            ? originalScale * hoverScale
            : originalScale;

        // Smoothly enlarge or shrink the tub
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * scaleSpeed
        );

        // Show the gold ring while hovering
        if (hovering && tubCollider != null &&
            goldMaterial != null)
        {
            ring.enabled = true;
            DrawRing();
        }
        else
        {
            ring.enabled = false;
        }
    }

    // Draw the gold ring around the tub
    void DrawRing()
    {
        Bounds bounds = tubCollider.bounds;

        float radiusX = bounds.extents.x * ringSize;
        float radiusZ = bounds.extents.z * ringSize;

        float height = bounds.min.y +
            bounds.size.y * 0.12f;

        ring.startWidth =
            bounds.size.x * ringThickness;

        ring.endWidth = ring.startWidth;

        for (int i = 0; i < ring.positionCount; i++)
        {
            float angle = i * 2f * Mathf.PI /
                ring.positionCount;

            float x = bounds.center.x +
                Mathf.Cos(angle) * radiusX;

            float z = bounds.center.z +
                Mathf.Sin(angle) * radiusZ;

            ring.SetPosition(
                i,
                new Vector3(x, height, z)
            );
        }
    }

    // Reset the highlight when disabled
    void OnDisable()
    {
        hovering = false;

        if (initialized)
            transform.localScale = originalScale;

        if (ring != null)
            ring.enabled = false;
    }
}
