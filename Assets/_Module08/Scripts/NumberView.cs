using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// Класс отвечает за способ вывода значения комбинации на экран
/// </summary>
public class NumberView : MonoBehaviour
{
    [SerializeField] private RectTransform _wheelSprites;
    [SerializeField] private float _digitHeight = 200f;
    private float _initialY;
    private void Start()
    {

        _initialY = _wheelSprites.anchoredPosition.y;
    }

    public void UpdateDisplay(int digit)
    {
        float targetY = _initialY + digit * _digitHeight;
        _wheelSprites.DOAnchorPosY(targetY, 0.15f).SetEase(Ease.OutCubic);
    }
}

