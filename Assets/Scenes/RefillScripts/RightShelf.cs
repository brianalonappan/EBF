
using UnityEngine;
using TMPro;

public class RightShelf : MonoBehaviour
{
    public GameObject playerCamera;
    public GameObject rightCamera;
    public MonoBehaviour playerMove;
    public MonoBehaviour mouseLook;
    public TMP_Text interactText;
    public MeshRenderer playerRenderer;

    public controller game;
    public LeftShelf leftShelf;
    public FrontShelfInteraction frontShelf;

    bool nearby = false;
    bool inspecting = false;
    bool completed = false;

    void Start()
    {
        rightCamera.SetActive(false);
        interactText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (game.IsGameOver())
            return;

        // Press E to inspect right shelf
        if (nearby && !completed && !inspecting &&
            !game.AnyShelfInspecting() &&
            Input.GetKeyDown(KeyCode.E))
        {
            inspecting = true;

            // Hide other completed shelf messages
            leftShelf.ShowCompletedText(false);
            frontShelf.ShowCompletedText(false);

            // Hide capsule and switch cameras
            playerRenderer.enabled = false;
            playerCamera.SetActive(false);
            rightCamera.SetActive(true);

            playerMove.enabled = false;

            if (mouseLook != null)
                mouseLook.enabled = false;

            interactText.gameObject.SetActive(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Press Escape to leave the shelf
        if (inspecting && Input.GetKeyDown(KeyCode.Escape))
            CloseShelf();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !game.IsGameOver())
        {
            nearby = true;

            if (!completed && !inspecting)
            {
                interactText.text = "Press E to Inspect Right Shelf";
                interactText.gameObject.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            nearby = false;

            if (!completed)
                interactText.gameObject.SetActive(false);
        }
    }

    // Return to normal exploration
    public void CloseShelf()
    {
        inspecting = false;

        rightCamera.SetActive(false);
        playerCamera.SetActive(true);

        playerRenderer.enabled = true;
        playerMove.enabled = true;

        if (mouseLook != null)
            mouseLook.enabled = true;

        leftShelf.ShowCompletedText(true);
        frontShelf.ShowCompletedText(true);

        if (completed)
        {
            interactText.text = "Right Shelf Completed!";
            interactText.gameObject.SetActive(true);
        }
        else
        {
            interactText.gameObject.SetActive(nearby);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Mark the right shelf completed
    public void CompleteShelf()
    {
        if (!inspecting || completed)
            return;

        completed = true;
        CloseShelf();

        Debug.Log("Right Shelf Completed!");
    }

    public bool IsInspecting()
    {
        return inspecting;
    }

    public bool IsCompleted()
    {
        return completed;
    }

    public void ShowCompletedText(bool show)
    {
        if (completed)
            interactText.gameObject.SetActive(show);
    }

    // Stop interaction after winning or losing
    public void StopShelf()
    {
        if (inspecting)
            CloseShelf();

        interactText.gameObject.SetActive(false);
    }
}
