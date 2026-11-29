
using UnityEngine;
using TMPro;

public class controller : MonoBehaviour
{
    public TMP_Text timerTxt;
    public TMP_Text mesgTxt;

    public LeftShelf leftShelf;
    public FrontShelfInteraction frontShelf;
    public RightShelf rightShelf;

    public MonoBehaviour playerMove;
    public MonoBehaviour mouseLook;

    public float timeLeft = 60f;
    public string correctFlavor = "Strawberry";

    bool gameOver = false;

    void Start()
    {
        timerTxt.text = "Time: 60";
        mesgTxt.text = "Find a full Strawberry tub in each wall shelf!";
    }

    void Update()
    {
        if (gameOver)
            return;

        // Countdown timer
        timeLeft -= Time.deltaTime;

        timerTxt.text = "Time: " +
            Mathf.CeilToInt(Mathf.Max(0, timeLeft));

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            timerTxt.text = "Time: 0";
            EndGame(false);
        }
    }

    // Check if any shelf is currently being inspected
    public bool AnyShelfInspecting()
    {
        return leftShelf.IsInspecting() ||
               frontShelf.IsInspecting() ||
               rightShelf.IsInspecting();
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    // Called when the player clicks an ice cream tub
    public void CheckTub(string flavor, bool empty)
    {
        if (gameOver || !AnyShelfInspecting())
            return;

        if (empty)
        {
            mesgTxt.text = "This tub is empty!";
        }
        else if (flavor != correctFlavor)
        {
            mesgTxt.text = "Wrong flavor!";
        }
        else
        {
            // Complete the shelf currently being inspected
            if (leftShelf.IsInspecting())
                leftShelf.CompleteShelf();
            else if (frontShelf.IsInspecting())
                frontShelf.CompleteShelf();
            else if (rightShelf.IsInspecting())
                rightShelf.CompleteShelf();

            mesgTxt.text =
                "Find a full Strawberry tub in each wall shelf!";

            // Check if all three shelves are completed
            if (leftShelf.IsCompleted() &&
                frontShelf.IsCompleted() &&
                rightShelf.IsCompleted())
            {
                EndGame(true);
            }
        }
    }

    // Called when the player wins or loses
    void EndGame(bool won)
    {
        gameOver = true;

        // Close shelf cameras and hide interaction messages
        leftShelf.StopShelf();
        frontShelf.StopShelf();
        rightShelf.StopShelf();

        // Stop player movement
        if (playerMove != null)
            playerMove.enabled = false;

        if (mouseLook != null)
            mouseLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Show final result in existing upper-left text
        if (won)
        {
            mesgTxt.text =
                "Good job, you are able to refill the ice cream !";
        }
        else
        {
            mesgTxt.text =
                "Times up, unable to refill ice cream";
        }
    }
}
