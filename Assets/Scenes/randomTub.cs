
using UnityEngine;

public class randomTub : MonoBehaviour
{
    public tub[] tubs;

    public Material strawberryMat;
    public Material chocolateMat;
    public Material vanillaMat;

    // Lid renderer for each tub, in the same order as tubs
    public Renderer[] lids;

    void Start()
    {
        string[] flavors = { "Strawberry", "Chocolate", "Vanilla" };

        // Randomize tub positions
        for (int i = 0; i < tubs.Length; i++)
        {
            int random = Random.Range(i, tubs.Length);

            Vector3 temp = tubs[i].transform.position;
            tubs[i].transform.position = tubs[random].transform.position;
            tubs[random].transform.position = temp;
        }

        // Randomize flavors, lid colors, and empty status
        for (int i = 0; i < tubs.Length; i++)
        {
            int random = Random.Range(0, 3);

            tubs[i].flavor = flavors[random];
            tubs[i].empty = Random.value < 0.5f;

            if (random == 0)
                lids[i].material = strawberryMat;
            else if (random == 1)
                lids[i].material = chocolateMat;
            else
                lids[i].material = vanillaMat;
        }

        // Make all Strawberry tubs empty
        for (int i = 0; i < tubs.Length; i++)
        {
            if (tubs[i].flavor == "Strawberry")
                tubs[i].empty = true;
        }

        // Guarantee exactly one full Strawberry tub
        int correct = Random.Range(0, tubs.Length);

        tubs[correct].flavor = "Strawberry";
        tubs[correct].empty = false;
        lids[correct].material = strawberryMat;
    }
}
