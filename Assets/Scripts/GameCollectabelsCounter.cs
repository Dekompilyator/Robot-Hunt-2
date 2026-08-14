using UnityEngine;
using UnityEngine.UI;

public class GameCollectabelsCounter : MonoBehaviour
{
    [Header("Player Stats")]
    public int shellsCount;
    public int magazineCount;

    [Header("Text")]
    [SerializeField] Text shellsText, magazinesText;
    private void Start()
    {
        updateDisplay();
    }
    public void updateDisplay()
    {
        shellsText.text = shellsCount.ToString();
        magazinesText.text = magazineCount.ToString();
    }

}
