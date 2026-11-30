using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private TMP_Text _finalCommonText;
    [SerializeField] private TMP_Text _finalUncommonText;
    [SerializeField] private TMP_Text _finalRareText;
    [SerializeField] private TMP_Text _finalScoreText;
    // Add member variables to store references to the Text Components for the
    //      various points texts.

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _finalCommonText.text = $"Common: {commonPoints}";
        _finalUncommonText.text = $"Uncommon: {uncommonPoints}";
        _finalRareText.text = $"Rare: {rarePoints}";
        _finalScoreText.text = $"Final score: {finalPoints}";

        gameObject.SetActive(true);
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
