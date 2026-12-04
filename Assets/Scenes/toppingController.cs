using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class toppingController : MonoBehaviour{
    public GameObject toppingPanel;
    public bool openOnStart = true;
    public TMP_Text instructTxt;
    public TMP_Text mesgTxt;
    public List<string> neededToppings = new List<string>{"Sprinkles", "Cherry"};
    public GameObject[] allVisuals;

    // Shake (sprinkles)
    public int shakesNeeded = 6;          // left/right shakes to finish
    public float shakeThreshold = 3f;     // how far the mouse must move to count

    // Drop (cherry)
    public float dropHeight = 150f;       // how high above the ice cream the cherry slides
    public float dropSlideRange = 100f;   // how far left/right it slides
    public float dropSlideSpeed = 200f;   // how fast it slides
    public float dropRange = 20f;         // this close to center = it lands
    public float fallSpeed = 600f;        // how fast it falls

    // Pour (syrup)
    public float pourTime = 1.5f;         // seconds of holding to fill

    // Sounds (all optional, leave empty for no sound)
    public AudioSource sfx;
    public AudioClip addSound;    // used if a button has no Topping Sound
    public AudioClip wrongSound;  // wrong or repeated topping
    public AudioClip doneSound;   // not used, each topping plays its own sound

    List<string> added = new List<string>();
    Dictionary<GameObject, Vector2> startPos = new Dictionary<GameObject, Vector2>();
    string step = "closed";               // closed, pick, shake, drop, falling, pour, done

    string curTopping;
    GameObject curVisual;
    AudioClip curSound;
    Image curImage;
    RectTransform curRect;
    int shakeCount = 0;
    int lastDir = 0;
    float slideTime = 0f;
    float offset = 0f;
    float pourAmount = 0f;
    string curAction = "click";
    float lastShakeTime = 0f;

    void Start(){
        if(openOnStart){
            OpenMinigame();
        } else {
            CloseMinigame();
        }
    }

    public void OpenMinigame(){
        toppingPanel.SetActive(true);
        added.Clear();
        foreach(GameObject v in allVisuals){
            if(!startPos.ContainsKey(v)){
                startPos[v] = v.GetComponent<RectTransform>().anchoredPosition;
            }
            v.GetComponent<RectTransform>().anchoredPosition = startPos[v];
            v.SetActive(false);
        }
        step = "pick";
        mesgTxt.text = "";
        UpdateInstruct();
    }

    public void CloseMinigame(){
        toppingPanel.SetActive(false);
        step = "closed";
    }

    public bool IsDone(){
        return step == "done";
    }

    public void PickTopping(string topping, GameObject visual, AudioClip sound, string action){
        if(step != "pick"){
            return;
        }
        if(!neededToppings.Contains(topping)){
            mesgTxt.text = "Wrong topping!";
            PlaySound(wrongSound);
            return;
        }
        if(added.Contains(topping)){
            mesgTxt.text = "Already added!";
            PlaySound(wrongSound);
            return;
        }

        curTopping = topping;
        curVisual = visual;
        curSound = sound;
        curAction = action;
        mesgTxt.text = "";

        if(visual == null){
            FinishTopping();
            return;
        }

        curImage = visual.GetComponent<Image>();
        curRect = visual.GetComponent<RectTransform>();
        visual.SetActive(true);

        if(action == "shake"){
            shakeCount = 0;
            lastDir = 0;
            SetAlpha(0f);
            step = "shake";
            instructTxt.text = "Shake the mouse left and right!";
        } else if(action == "drop"){
            slideTime = 0f;
            step = "drop";
            instructTxt.text = "Click to drop the " + topping + "!";
        } else if(action == "pour"){
            pourAmount = 0f;
            curImage.type = Image.Type.Filled;
            curImage.fillMethod = Image.FillMethod.Vertical;
            curImage.fillOrigin = (int)Image.OriginVertical.Top;
            curImage.fillAmount = 0f;
            step = "pour";
            instructTxt.text = "Hold the mouse button to pour!";
        } else {
            FinishTopping();
        }
    }

    void Update(){
        if(Mouse.current == null){
            return;
        }

        if(step == "shake"){
            float dx = Mouse.current.delta.ReadValue().x;
            if(Mathf.Abs(dx) > shakeThreshold){
                lastShakeTime = Time.time;
                StartLoop();               // sound plays while shaking
                int dir = dx > 0 ? 1 : -1;
                if(lastDir != 0 && dir != lastDir){
                    shakeCount++;
                    SetAlpha((float)shakeCount / shakesNeeded);
                }
                lastDir = dir;
            }
            if(Time.time - lastShakeTime > 0.15f){
                StopLoop();                // stopped shaking, stop the sound
            }
            if(shakeCount >= shakesNeeded){
                FinishTopping();
            }
        }
        else if(step == "drop"){
            slideTime += Time.deltaTime;
            offset = Mathf.PingPong(slideTime * dropSlideSpeed, dropSlideRange * 2) - dropSlideRange;
            curRect.anchoredPosition = startPos[curVisual] + new Vector2(offset, dropHeight);

            if(Mouse.current.leftButton.wasPressedThisFrame){
                if(Mathf.Abs(offset) <= dropRange){
                    curRect.anchoredPosition = startPos[curVisual] + new Vector2(0, dropHeight);
                    step = "falling";
                    instructTxt.text = "";
                } else {
                    mesgTxt.text = "Missed! Try again.";
                    PlaySound(wrongSound);
                }
            }
        }
        else if(step == "falling"){
            Vector2 target = startPos[curVisual];
            curRect.anchoredPosition = Vector2.MoveTowards(curRect.anchoredPosition, target, fallSpeed * Time.deltaTime);
            if(curRect.anchoredPosition == target){
                FinishTopping();
            }
        }
        else if(step == "pour"){
            if(Mouse.current.leftButton.isPressed){
                StartLoop();               // sound plays while holding
                pourAmount += Time.deltaTime / pourTime;
                curImage.fillAmount = Mathf.Clamp01(pourAmount);
            } else {
                StopLoop();                // let go, stop the sound
            }
            if(pourAmount >= 1f){
                curImage.fillAmount = 1f;
                FinishTopping();
            }
        }
    }

    void FinishTopping(){
        added.Add(curTopping);
        if(curVisual != null){
            curVisual.SetActive(true);
            curRect.anchoredPosition = startPos[curVisual];
            SetAlpha(1f);
        }
        if(curAction == "shake" || curAction == "pour"){
            StopLoop();                    // already played while shaking or pouring
        } else if(curSound != null){
            PlaySound(curSound);
        } else {
            PlaySound(addSound);
        }

        if(added.Count == neededToppings.Count){
            step = "done";
            instructTxt.text = "";
            mesgTxt.text = "Toppings done!";
        } else {
            step = "pick";
            mesgTxt.text = "Added " + curTopping + "!";
            UpdateInstruct();
        }
    }

    void SetAlpha(float a){
        if(curImage == null){
            return;
        }
        Color c = curImage.color;
        c.a = a;
        curImage.color = c;
    }

    void UpdateInstruct(){
        List<string> left = new List<string>();
        foreach(string t in neededToppings){
            if(!added.Contains(t)){
                left.Add(t);
            }
        }
        instructTxt.text = "Add: " + string.Join(", ", left);
    }

    void StartLoop(){
        if(sfx == null || curSound == null){
            return;
        }
        if(sfx.isPlaying && sfx.clip == curSound){
            return;
        }
        sfx.clip = curSound;
        sfx.loop = true;
        sfx.Play();
    }

    void StopLoop(){
        if(sfx != null && sfx.clip == curSound && sfx.isPlaying){
            sfx.Stop();
        }
        if(sfx != null){
            sfx.loop = false;
            sfx.clip = null;
        }
    }

    void PlaySound(AudioClip clip){
        if(sfx != null && clip != null){
            sfx.PlayOneShot(clip);
        }
    }
}