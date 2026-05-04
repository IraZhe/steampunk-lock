using UnityEngine;

/// <summary>
/// Класс, отвечающий за одно значение комбинации
/// </summary>
public class Number : MonoBehaviour
{
    // Поле со ссылкой на компонент, отвечающий за отображение одного значения комбинации
    [SerializeField] private NumberView _view;

    // Поле с начальным значением запертого замка
    [SerializeField] private int _lockValue;

    // Поле со значением, которое не блокирует замок
    [SerializeField] private int _unlockValue;

    // Поле с текущим значением
    private int _value;

    // Свойство возвращает true, если значение комбинации не блокирует замок,
    // иначе false
    public bool IsUnlocked => _value == _unlockValue;

    /// <summary>
    /// Метод вызывается для установки начального значения запирания замка 
    /// </summary>
    public void Lock()
    {
        _value = 0;
        _view.UpdateDisplay(_value);
    }

    /// <summary>
    /// Метод вызывается для изменения значения на указанную величину
    /// </summary>
    /// <param name="amount">Величина, на которую нужно изменить значение</param>
    public void Change(int delta)
    {
        _value = (_value + delta + 10) % 10;
        _view.UpdateDisplay(_value);
    }


}

