using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Налаштування")]
    public GameObject pauseMenuPanel; // Сюди в інспекторі перетягуємо PauseMenuPanel

    private bool isPaused = false;

    void Start()
    {
        // На початку гри панель паузи обов'язково ховаємо
        if (pauseMenuPanel != null) 
            pauseMenuPanel.SetActive(false);
            
        // Перевіряємо, що час іде нормально
        Time.timeScale = 1f; 
    }

    void Update()
    {
        // Відслідковуємо натискання Esc для паузи
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);
            
        Time.timeScale = 0f; // Повністю зупиняємо фізику та рух у грі
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
            
        Time.timeScale = 1f; // Повертаємо нормальний хід часу
    }
    public void RestartGame()
    {
        Time.timeScale = 1f; // Вмикаємо час назад
        
        // Очищаємо пам'ять і завантажуємо спочатку Головне Меню
        SceneManager.LoadScene("MainMenu");
        
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Обов'язково вмикаємо час НАЗАД перед виходом!
        
        // Завантажуємо сцену головного меню Романа
        SceneManager.LoadScene("MainMenu"); 
    }
}