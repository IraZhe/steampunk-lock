using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuScreen;
    [SerializeField] private GameObject _gamePlayScreen;
    [SerializeField] private GameObject _playerWinScreen;
    [SerializeField] private GameObject _playerLoseScreen;
    [SerializeField] private Timer _timer;
    [SerializeField] private Lock _lock;

    private void Start()
    {
        SwitchToMainMenuScreen();
    }
  
    public void OnStartNewGame()
    {
        
        SwitchToGamePlayScreen();
        ResetGame();
        _timer.Restart();

    }

    public void OnPlayerWon()
    {
        _timer.Stop();
        _lock.Lockup();
        SwitchToPlayerWinScreen();
    }

    public void OnPlayerLost()
    {
        _lock.Lockup();
        SwitchToPlayerLoseScreen();
    }

    public void OnBackToMainMenu()
    {
        _timer.Stop();
        _lock.Lockup();        // сбрасываем замок при выходе в меню
        SwitchToMainMenuScreen();
    }

    private void ResetGame()
    {
        _lock.Lockup();
        _timer.gameObject.SetActive(true);
        _timer.Stop();
    }

    private void SwitchToMainMenuScreen()
    {
        _mainMenuScreen.SetActive(true);
        _gamePlayScreen.SetActive(false);
        _playerWinScreen.SetActive(false);
        _playerLoseScreen.SetActive(false);
    }

    private void SwitchToGamePlayScreen()
    {
        _gamePlayScreen.SetActive(true);
        _mainMenuScreen.SetActive(false);
        _playerWinScreen.SetActive(false);
        _playerLoseScreen.SetActive(false);
    }

    private void SwitchToPlayerWinScreen()
    {
        _playerWinScreen.SetActive(true);
        _gamePlayScreen.SetActive(false);
    }

    private void SwitchToPlayerLoseScreen()
    {
        _playerLoseScreen.SetActive(true);
        _gamePlayScreen.SetActive(false);
    }
}