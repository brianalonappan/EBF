using UnityEngine;

public class randomTub : MonoBehaviour
{
    public tub[] tubs;

    public Material strawberryMat;
    public Material chocolateMat;
    public Material vanillaMat;

    // Reference to GameManager
    public controller gameManager;

    // Lid renderer for each tub, in the same order as tubs
    public Renderer[] lids;

    void Start()
    {
        string[] flavors = { "Strawberry", "Chocolate", "Vanilla" };

        // Get required flavor from GameManager
        string correctFlavor = gameManager.correctFlavor;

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

            SetLidColor(i, tubs[i].flavor);
        }

        // Make all tubs of the required flavor empty
        for (int i = 0; i < tubs.Length; i++)
        {
            if (tubs[i].flavor == correctFlavor)
            {
                tubs[i].empty = true;
            }
        }

        // Guarantee exactly one full tub of the required flavor
        int correct = Random.Range(0, tubs.Length);

        tubs[correct].flavor = correctFlavor;
        tubs[correct].empty = false;

        SetLidColor(correct, correctFlavor);
    }

    // Assign the correct material based on flavor
    void SetLidColor(int index, string flavor)
    {
        if (flavor == "Strawberry")
        {
            lids[index].material = strawberryMat;
        }
        else if (flavor == "Chocolate")
        {
            lids[index].material = chocolateMat;
        }
        else if (flavor == "Vanilla")
        {
            lids[index].material = vanillaMat;
        }
    }
}