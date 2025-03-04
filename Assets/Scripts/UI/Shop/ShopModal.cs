using UnityEngine;

public class ShopModal : MonoBehaviour
{
    [SerializeField] private TabbedButton[] _tabButtons;
    [SerializeField] private GameObject[] _tabContents;

    private void Awake()
    {
        InitTabButtons();
    }

    private void InitTabButtons()
    {
        for (int i = 0; i < _tabButtons.Length; i++)
        {
            var index = i;
            _tabButtons[i].onClick.RemoveAllListeners();
            _tabButtons[i].onClick.AddListener(() => OnTabButtonClicked(index));
        }
    }

    private void OnTabButtonClicked(int tabIndex)
    {
        SelectTabContent(tabIndex);
    }

    private void SelectTabContent(int tabIndex)
    {
        for (int i = 0; i < _tabButtons.Length; i++)
        {
            _tabButtons[i].SetSelected(tabIndex == i);
        }

        for (int i = 0; i < _tabContents.Length; i++)
        {
            _tabContents[i].SetActive(tabIndex == i);

            if (tabIndex != i)
            {
                continue;
            }

            var iTab = _tabContents[i].GetComponent<ITabbedContent>();

            if (iTab != null)
            {
                iTab.UpdateContent();
            }
        }
    }
}