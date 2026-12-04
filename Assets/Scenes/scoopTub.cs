using UnityEngine;
using UnityEngine.UI;

public class scoopTub : MonoBehaviour{
    public string flavor;
    public Color flavorColor = Color.white;
    public Image tintTarget;      // the ice cream image to color; leave empty to color the tub itself
    public scoopController game;

    void Start(){
        if(tintTarget != null){
            tintTarget.color = flavorColor;
        } else {
            GetComponent<Image>().color = flavorColor;
        }
    }

    public void ClickTub(){
        game.PickTub(flavor, flavorColor, GetComponent<RectTransform>());
    }
}