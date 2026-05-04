using TMPro;
using UnityEngine;

/// <summary>
/// Класс отвечает за отображение прогресса отсчёта времени таймером
/// </summary>    
public class TimerView : MonoBehaviour
{
    // Поле со ссылкой на компонент вывода текста на экран
    [SerializeField] private TMP_Text _textField;

    /// <summary>
    /// Метод отображает текущее состояние таймера
    /// </summary>
    /// <param name="timeLimit">Интервал времени, который отсчитывает таймер</param>
    /// <param name="time">Оставшееся время, которое нужно отсчитать</param>
    public void Display(float timeLimit, float time)
    {
        // Обращаемся к свойству 'text' компонента TMP_Text
        // для вывода значения в текстовое поле на экране с одним знаком после запятой
        _textField.text = $"{time:F1}";
    }
}

