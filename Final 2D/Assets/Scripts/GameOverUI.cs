using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TextMeshProUGUI _commonPointsText;
    [SerializeField] private TextMeshProUGUI _rarePointsText;
    [SerializeField] private TextMeshProUGUI _epicPointsText;
    [SerializeField] private TextMeshProUGUI _finalPointsText; 

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int rarePoints, int epicPoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _commonPointsText.text = "common: " + commonPoints;
        _rarePointsText.text = "rare: " + rarePoints;
        _epicPointsText.text = "epic: " + epicPoints;
        _finalPointsText.text = _itemString.ToString() + finalPoints;
        
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
