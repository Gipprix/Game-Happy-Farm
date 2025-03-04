using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TabbedButton : MonoBehaviour
{
    #region Members

    [SerializeField] private Button _button;
    [SerializeField] private GameObject _imageSelected;
    [SerializeField] private GameObject _imageUnselected;

    #endregion

    #region Properties

    public UnityEvent onClick;

    #endregion

    #region Class Methods

    private void Awake()
    {
        _button.onClick.AddListener(Button_OnClick);
    }

    private void Button_OnClick()
    {
        onClick?.Invoke();
    }

    public void SetSelected(bool isSelected)
    {
        _imageSelected.SetActive(isSelected);
        _imageUnselected.SetActive(!isSelected);
    }

    #endregion
}