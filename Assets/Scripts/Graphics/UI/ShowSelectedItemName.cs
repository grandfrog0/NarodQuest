using System.Collections;
using TMPro;
using UnityEngine;
using Zenject;

public class ShowSelectedItemName : MonoBehaviour
{
    private Mainhand _mainhand;

    [SerializeField] private float _showTime;
    [SerializeField] private float _fadeTime;
    [SerializeField] private TMP_Text _text;
    private Color _startColor;
    private Color _endColor;
    private Coroutine _showRoutine;

    [Inject]
    private void Construct(Mainhand mainhand)
    {
        _mainhand = mainhand;
        _mainhand.OnCurrentChanged += OnItemChanged;
    }

    private void Awake()
    {
        _startColor = _text.color;
        _endColor = new Color(_startColor.r, _startColor.g, _startColor.b, 0f);
        _text.color = _endColor;
    }

    private void OnItemChanged(IInteractiveItem item)
    {
        if (item is INamed namedItem)
        {
            Show(namedItem.Name);
        }
    }

    private void Show(string itemName)
    {
        _text.text = itemName;

        if (!isActiveAndEnabled)
        {
            return;
        }

        if (_showRoutine != null)
        {
            StopCoroutine(_showRoutine);
        }

        _showRoutine = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        _text.color = _startColor;

        yield return new WaitForSeconds(_showTime);

        for (float t = 0; t <= 1; t += Time.deltaTime / _fadeTime)
        {
            _text.color = Color.Lerp(_startColor, _endColor, t);
            yield return null;
        }

        _text.color = _endColor;
    }
}
