using UnityEngine;

public class toppingButton : MonoBehaviour{
    public string topping;
    public string action = "click";   // click, shake, drop, or pour
    public GameObject toppingVisual;
    public AudioClip toppingSound;
    public toppingController game;

    public void ClickTopping(){
        game.PickTopping(topping, toppingVisual, toppingSound, action);
    }
}