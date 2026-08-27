using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBox : MonoBehaviour
{
    public GameObject fire; // »ðÑæÔ¤ÖÆÌå

    public void ShowFire()
    {
        fire.SetActive(true);
    }

    public void HideFire()
    {
        fire.SetActive(false);
    }
}
