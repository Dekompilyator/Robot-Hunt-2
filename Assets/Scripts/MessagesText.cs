using UnityEngine;
using UnityEngine.UI;

public class MessagesText : MonoBehaviour
{
    [SerializeField] Animation Animation;

    [SerializeField] Image Display;
    [SerializeField] Sprite ammunitionText;

    public void DisplayMessage(string targetVivod)
    {
        switch (targetVivod)
        {
            case "AmmunitionPickup":
                Display.sprite = ammunitionText;
                Animation.Play();
                break;
        }
    }
}
