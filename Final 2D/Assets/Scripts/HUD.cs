using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    [SerializeField] private TMP_Text _commonCountText;
    [SerializeField] private TMP_Text _uncommonCountText;
    [SerializeField] private TMP_Text _rareCountText;

    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        foreach (GameObject item in items)
        {
            if (item == null)
            {
                continue;
            }

            ChecklistItemUI row = Instantiate(_checklistItemPrefab, _checklistParent);
            row.SetItem(item);
            _checklistItems.Add(row);
        }
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        foreach (ChecklistItemUI row in _checklistItems)
        {
            if (row._requiredItem == item)
            {
                row.FoundItem();
                return;
            }
        }
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.
        _commonCountText.text = $"common: {commonPoints}";
        _uncommonCountText.text = $"uncommon: {uncommonPoints}";
        _rareCountText.text = $"rare: {rarePoints}";
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        // Update the timer text.
        int totalSeconds = Mathf.CeilToInt(Mathf.Max(0f, timeLeft));
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        _timerText.text = $"{minutes}:{seconds:00}";
    }
}