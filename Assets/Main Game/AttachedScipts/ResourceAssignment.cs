using TMPro;
using UnityEngine;

public class ResourceAssignment : MonoBehaviour
{
    public void descisionOneClicked()
    {
        GlobalValues.corporate_royalty += 2;
        GlobalValues.morality -= 1;
    }

    public void descisionTwoClicked()
    {
        GlobalValues.corporate_royalty -= 0;
        GlobalValues.morality += 1;
    }

    public void descisionThreeClicked()
    {
        GlobalValues.corporate_royalty -= 2;
        GlobalValues.morality += 2;
    }

    public void descisionOneDroneClicked()
    {
        GlobalValues.corporate_royalty += 2;
        GlobalValues.morality -= 1;
    }

    public void descisionTwoDroneClicked()
    {
        GlobalValues.corporate_royalty -= 0;
        GlobalValues.morality += 1
            ;
    }

    public void descisionThreeDroneClicked()
    {
        GlobalValues.corporate_royalty -= 2;
        GlobalValues.morality += 2;
    }
}
