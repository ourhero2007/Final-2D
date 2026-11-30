using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TextMeshProUGUI _timeText;
    [SerializeField] private TextMeshProUGUI _commonText;
    [SerializeField] private TextMeshProUGUI _rareText;
    [SerializeField] private TextMeshProUGUI _epicText;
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
            Debug.Log("item");
            ChecklistItemUI createItem = Instantiate(_checklistItemPrefab);
            createItem.transform.SetParent(_checklistParent.transform);
            createItem.SetItem(item);
            _checklistItems.Add(createItem);

        }
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        foreach(ChecklistItemUI checklistItem in _checklistItems)
        {
            if(checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
                Debug.Log("found it!");
            }

        }

    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int rarePoints, int epicPoints)
    {
        // Update all of the text.
        _commonText.text = "common: " + commonPoints;
        _rareText.text = "rare: " + rarePoints;
        _epicText.text = "epic: " + epicPoints;
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        // Update the timer text.
        _timeText.text = "" + timeLeft;
    }
}