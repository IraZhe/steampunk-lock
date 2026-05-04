using UnityEngine;


/// <summary>
/// Класс отвечает за логику работы инструмента
/// </summary>
public class Action : MonoBehaviour
{
    // Поле со ссылкой на компонент, отвечающий за отображение инструмента
    //[SerializeField] private ActionView _view;

    // Поле со ссылкой на компонент, отвечающий за логику работы замка
    [SerializeField] private Lock _lock;

    // Поле с названием инструмента
    [SerializeField] private string _name;

    //Величина, на которую изменится первое значение комбинации
    [SerializeField, Range(-3, 3)] private int _amount1;

    // Величина, на которую изменится второе значение комбинации
    [SerializeField, Range(-3, 3)] private int _amount2;

    // Величина, на которую изменится третье значение комбинации
    [SerializeField, Range(-3, 3)] private int _amount3;

    /// <summary>
    /// Метод вызывается, когда игровой объект становится
    /// активным первый раз
    /// </summary>
    private void Start()
    {
        //// Вызываем метод DisplayName и передаём название инструмента
        //_view.DisplayName(_name);
        //// Вызываем метод DisplayInfo и передаём информацию о действии
        //_view.DisplayInfo(_amount1, _amount2, _amount3);
    }

    /// <summary>
    /// Метод вызывается при нажатии на кнопку инструмента
    /// </summary>
    public void OnClickButton()
    {
        // Вызываем метод замка ChangeCombination и передаём информацию о действии
        _lock.ChangeCombination(_amount1, _amount2, _amount3);
    }
}

