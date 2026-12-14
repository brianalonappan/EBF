using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class controller : MonoBehaviour
{
    public TMP_Text timerTxt;
    public TMP_Text mesgTxt;

    public Image timerBarFill;

    public GameObject tryAgainButton;
    public GameObject returnToShopButton;

    public string shopSceneName;

    public Light emergencyLight;
    public float slowFlashSpeed = 1f;
    public float fastFlashSpeed = 2f;

    public AudioSource backgroundMusic;
    public float normalMusicSpeed = 1f;
    public float mediumMusicSpeed = 1.5f;
    public float fastMusicSpeed = 2f;

    public AudioSource soundEffects;
    public AudioClip correctSound;
    public AudioClip incorrectSound;

    public LeftShelf leftShelf;
    public FrontShelfInteraction frontShelf;
    public RightShelf rightShelf;

    public MonoBehaviour playerMove;
    public MonoBehaviour mouseLook;

    public float timeLeft = 30f;
    public string correctFlavor = "Strawberry";

    private float totalTime;
    private float fullBarWidth;
    private RectTransform barRect;

    private bool gameOver = false;

    void Start()
    {
        totalTime = timeLeft;

        if (tryAgainButton != null)
        {
            tryAgainButton.SetActive(false);
        }

        if (returnToShopButton != null)
        {
            returnToShopButton.SetActive(false);
        }

        if (timerBarFill != null)
        {
            barRect = timerBarFill.rectTransform;
            fullBarWidth = barRect.rect.width;
        }

        if (emergencyLight != null)
        {
            emergencyLight.enabled = false;
        }

        if (backgroundMusic != null)
        {
            backgroundMusic.pitch = normalMusicSpeed;
            backgroundMusic.loop = true;
            backgroundMusic.Play();
        }

        timerTxt.text = "Time: " + Mathf.CeilToInt(timeLeft);

        ShowInstructions();
        UpdateTimerBar();
    }

    void Update()
    {
        if (gameOver)
            return;

        timeLeft -= Time.deltaTime;
        timeLeft = Mathf.Max(0, timeLeft);

        timerTxt.text = "Time: " + Mathf.CeilToInt(timeLeft);

        UpdateTimerBar();
        UpdateEmergencyLight();
        UpdateBackgroundMusic();

        if (timeLeft <= 0)
        {
            EndGame(false);
        }
    }

    void ShowInstructions()
    {
        mesgTxt.text = "Find A Full " + correctFlavor +
                       " Tub In Each Wall Shelf!";
    }

    void UpdateTimerBar()
    {
        if (barRect == null)
            return;

        float percent = totalTime > 0
            ? timeLeft / totalTime
            : 0f;

        barRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullBarWidth * percent
        );

        if (timeLeft > 20f)
        {
            timerBarFill.color = Color.green;
        }
        else if (timeLeft > 10f)
        {
            timerBarFill.color = Color.yellow;
        }
        else
        {
            timerBarFill.color = Color.red;
        }
    }

    void UpdateEmergencyLight()
    {
        if (emergencyLight == null)
            return;

        if (timeLeft > 20f || timeLeft <= 0f)
        {
            emergencyLight.enabled = false;
        }
        else if (timeLeft > 10f)
        {
            emergencyLight.enabled =
                Mathf.Sin(Time.time * slowFlashSpeed *
                2f * Mathf.PI) > 0f;
        }
        else
        {
            emergencyLight.enabled =
                Mathf.Sin(Time.time * fastFlashSpeed *
                2f * Mathf.PI) > 0f;
        }
    }

    void UpdateBackgroundMusic()
    {
        if (backgroundMusic == null)
            return;

        if (timeLeft > 20f)
        {
            backgroundMusic.pitch = normalMusicSpeed;
        }
        else if (timeLeft > 10f)
        {
            backgroundMusic.pitch = mediumMusicSpeed;
        }
        else
        {
            backgroundMusic.pitch = fastMusicSpeed;
        }
    }

    void PlayCorrectSound()
    {
        if (soundEffects != null && correctSound != null)
        {
            soundEffects.PlayOneShot(correctSound);
        }
    }

    void PlayIncorrectSound()
    {
        if (soundEffects != null && incorrectSound != null)
        {
            soundEffects.PlayOneShot(incorrectSound);
        }
    }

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

    public void CheckTub(string flavor, bool empty)
    {
        if (gameOver || !AnyShelfInspecting())
            return;

        if (empty)
        {
            PlayIncorrectSound();

            mesgTxt.text = "This Tub Is Empty, Find Another!";
        }
        else if (flavor != correctFlavor)
        {
            PlayIncorrectSound();

            mesgTxt.text = "Wrong Flavor, Find Another!";
        }
        else
        {
            PlayCorrectSound();

            if (leftShelf.IsInspecting())
            {
                leftShelf.CompleteShelf();
            }
            else if (frontShelf.IsInspecting())
            {
                frontShelf.CompleteShelf();
            }
            else if (rightShelf.IsInspecting())
            {
                rightShelf.CompleteShelf();
            }

            ShowInstructions();

            if (leftShelf.IsCompleted() &&
                frontShelf.IsCompleted() &&
                rightShelf.IsCompleted())
            {
                EndGame(true);
            }
        }
    }

    void EndGame(bool won)
    {
        gameOver = true;

        if (emergencyLight != null)
        {
            emergencyLight.enabled = false;
        }

        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        leftShelf.StopShelf();
        frontShelf.StopShelf();
        rightShelf.StopShelf();

        if (playerMove != null)
            playerMove.enabled = false;

        if (mouseLook != null)
            mouseLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (won)
        {
            mesgTxt.text =
                "Good Job! You Are Now Able To Refill The Ice Cream!";

            if (returnToShopButton != null)
            {
                returnToShopButton.SetActive(true);
            }
        }
        else
        {
            mesgTxt.text =
                "Times Up! Unable To Refill Ice Cream! Try Again!";

            if (tryAgainButton != null)
            {
                tryAgainButton.SetActive(true);
            }
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    // TODO: Assign the main shop scene name in the Inspector.
    // Update the shop's inventory for correctFlavor before returning.
    public void ReturnToShop()
    {
        if (string.IsNullOrEmpty(shopSceneName))
        {
            Debug.LogWarning("Shop Scene Name Has Not Been Assigned!");
            return;
        }

        SceneManager.LoadScene(shopSceneName);
    }
}