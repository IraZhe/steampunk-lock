using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Класс отвечает за логику работы кодового замка
/// </summary>
public class Lock : MonoBehaviour
{
    // Поле со ссылкой на компонент "первое значение комбинации замка"
    [SerializeField] private Number _number1;

    // Поле со ссылкой на компонент "второе значение комбинации замка"
    [SerializeField] private Number _number2;

    // Поле со ссылкой на компонент "третье значение комбинации замка"
    [SerializeField] private Number _number3;

    // Поле со ссылкой на событие, которое будет вызвано при открытии замка
    [SerializeField] private UnityEvent _doorUnlocked;

    // Свойство проверяет каждое значение комбинации и возвращает true, если замок открыт,
    // в ином случае возвращает false
    public bool IsUnlocked => _number1.IsUnlocked && _number2.IsUnlocked && _number3.IsUnlocked;

    /// <summary>
    /// Метод запирает замок
    /// </summary>
    public void Lockup()
    {
        // Выставляем в состояние "Заперто" первое значение комбинации замка
        _number1.Lock();
        // Выставляем в состояние "Заперто" второе значение комбинации замка
        _number2.Lock();
        // Выставляем в состояние "Заперто" третье значение комбинации замка
        _number3.Lock();
    }

    /// <summary>
    /// Метод изменяет каждое значение комбинации замка
    /// </summary>
    /// <param name="amount1">Величина, на которую изменится первое значение комбинации</param>
    /// <param name="amount2">Величина, на которую изменится второе значение комбинации</param>
    /// <param name="amount3">Величина, на которую изменится третье значение комбинации</param>
    public void ChangeCombination(int amount1, int amount2, int amount3)
    {
        // Изменяем каждое значение комбинации на указанную величину
        ChangeNumbers(amount1, amount2, amount3);
        // Если замок открыт, сообщаем об этом
        NotifyIfUnlocked();
    }

    /// <summary>
    /// Метод проверяет состояние замка и сообщает об открытии
    /// </summary>
    private void NotifyIfUnlocked()
    {
        // Если замок открыт
        if (IsUnlocked)
        {
            // Вызываем событие, сообщаем о том, что замок открыт
            _doorUnlocked.Invoke();
        }
    }

    /// <summary>
    /// Метод изменяет каждое значение комбинации замка
    /// </summary>
    /// <param name="amount1">Величина, на которую изменится первое значение комбинации</param>
    /// <param name="amount2">Величина, на которую изменится второе значение комбинации</param>
    /// <param name="amount3">Величина, на которую изменится третье значение комбинации</param>
    private void ChangeNumbers(int amount1, int amount2, int amount3)
    {
        // Изменяем первое значение комбинации на указанную величину
        _number1.Change(amount1);
        // Изменяем второе значение комбинации на указанную величину
        _number2.Change(amount2);
        // Изменяем третье значение комбинации на указанную величину
        _number3.Change(amount3);
    }
}

