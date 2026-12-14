
using UnityEngine;
using System.Collections;

public class tub : MonoBehaviour
{
    public string flavor;
    public bool empty;
    public controller game;

    // Jump animation settings
    public float jumpHeight = 0.15f;
    public float jumpDuration = 0.25f;

    private bool jumping = false;
    private Vector3 originalPosition;

    void OnMouseDown()
    {
        // Only allow clicks while inspecting a shelf
        if (game == null || game.IsGameOver())
            return;

        if (!game.AnyShelfInspecting() || jumping)
            return;

        StartCoroutine(Jump());
    }

    // Make the tub jump once
    IEnumerator Jump()
    {
        jumping = true;

        // Save the current randomized position
        originalPosition = transform.position;

        // Remember which shelf is being inspected
        bool left = game.leftShelf.IsInspecting();
        bool front = game.frontShelf.IsInspecting();
        bool right = game.rightShelf.IsInspecting();

        float elapsed = 0f;

        while (elapsed < jumpDuration)
        {
            // Cancel if the player leaves the shelf
            if (game.IsGameOver() ||
                left != game.leftShelf.IsInspecting() ||
                front != game.frontShelf.IsInspecting() ||
                right != game.rightShelf.IsInspecting())
            {
                transform.position = originalPosition;
                jumping = false;
                yield break;
            }

            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / jumpDuration
            );

            // Smooth upward and downward movement
            float height = Mathf.Sin(progress * Mathf.PI)
                * jumpHeight;

            transform.position =
                originalPosition + Vector3.up * height;

            yield return null;
        }

        // Return to the original position
        transform.position = originalPosition;

        jumping = false;

        // Check flavor after the animation finishes
        game.CheckTub(flavor, empty);
    }

    void OnDisable()
    {
        if (jumping)
        {
            StopAllCoroutines();
            transform.position = originalPosition;
            jumping = false;
        }
    }
}
