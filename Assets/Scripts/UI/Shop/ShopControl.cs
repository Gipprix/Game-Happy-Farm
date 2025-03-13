using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Shop
{
    public class ShopControl : MonoBehaviour
    {
        [SerializeField] private TMP_Text _priceText;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private Button _buyButton;
        [SerializeField] private Image _iconResource;

        public void Init(ResourceData resourceData)
        {

        }


    }
}