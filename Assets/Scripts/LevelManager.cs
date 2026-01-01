using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    // Создаем "одиночку" (Singleton), чтобы к менеджеру можно было 
    // обратиться из любого другого скрипта в любое время.
    public static LevelManager instance;

    private void Awake()
    {
        // Настройка Singleton
        if (instance == null)
        {
            instance = this;
            // Делаем так, чтобы этот объект не уничтожался при загрузке новой сцены
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Если менеджер уже существует, уничтожаем дубликат
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Проверяет, разблокирован ли уровень.
    /// </summary>
    /// <param name="levelBuildIndex">Индекс сцены уровня, который нужно проверить</param>
    /// <returns>true, если разблокирован, false, если заблокирован</returns>
    public bool IsLevelUnlocked(int levelBuildIndex)
    {
        // ------ ВАЖНО ------
        // Предполагаем, что ваш *первый* игровой уровень имеет индекс 1 в Build Settings.
        // Уровень с индексом 0 - это обычно Главное Меню.

        // Первый уровень (индекс 1) всегда разблокирован
        if (levelBuildIndex == 1)
        {
            return true;
        }

        // Создаем ключ для PlayerPrefs, например "LevelUnlocked_2"
        string key = "LevelUnlocked_" + levelBuildIndex;

        // PlayerPrefs.GetInt(key, 0) 
        // 1. Пытается найти значение по ключу 'key'.
        // 2. Если ключ не найден, возвращает значение по умолчанию (в нашем случае 0).
        // 3. 0 означает 'false' (заблокировано), 1 означает 'true' (разблокировано).
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    /// <summary>
    /// Вызывается при успешном прохождении уровня.
    /// Разблокирует *следующий* уровень.
    /// </summary>
    public void CompleteLevel()
    {
        // Получаем индекс *текущей* сцены (пройденного уровня)
        int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;

        // Рассчитываем индекс *следующего* уровня
        int nextLevelIndex = currentLevelIndex + 1;

        // Создаем ключ для следующего уровня
        string key = "LevelUnlocked_" + nextLevelIndex;

        // Сохраняем 1 (true) по этому ключу, 
        // что означает "уровень разблокирован"
        PlayerPrefs.SetInt(key, 1);

        // Немедленно сохраняем изменения на диске
        PlayerPrefs.Save();

        Debug.Log("Уровень " + nextLevelIndex + " разблокирован!");
    }

    // --- (Бонус) Функция для сброса прогресса (для тестов) ---
    public void ResetAllProgress()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Весь прогресс сброшен!");
        // Перезагружаем меню, чтобы кнопки обновились
        // Замените "MainMenu" на имя вашей сцены с выбором уровней
        SceneManager.LoadScene("MainMenu");
    }
}