using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClaimItemView : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private TMP_Text _itemNameText;
    [SerializeField] private FormattedText _countText;
    [SerializeField] private Button _continueButton;

    private Queue<ItemCountPair> _items = new();

    private void OnEnable()
    {
        _continueButton.onClick.AddListener(Next);
    }

    private void OnDisable()
    {
        _continueButton.onClick.RemoveListener(Next);
    }

    public void Show(ItemCountPair pair)
    {
        _items.Enqueue(pair);
        Next();
    }

    private void ShowItem(ItemCountPair pair)
    {
        gameObject.SetActive(true);

        _itemImage.sprite = pair.Item.Icon;
        _itemImage.SetNativeSize();

        _itemNameText.text = pair.Item.Name;
        _countText.SetValue<int>(pair.Count);
    }

    private void Next()
    {
        if (_items.TryDequeue(out ItemCountPair pair))
        {
            ShowItem(pair);
        }
        else
        {
            Close();
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
