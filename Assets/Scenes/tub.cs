
using UnityEngine;

public class tub : MonoBehaviour
{
    public string flavor;
    public bool empty;

    public controller game;

    void OnMouseDown()
    {
        if (game != null)
            game.CheckTub(flavor, empty);
    }
}
