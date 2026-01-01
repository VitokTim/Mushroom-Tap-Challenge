using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Требуем, чтобы на объекте был компонент Button
[RequireComponent(typeof(Button))]
public class LevelButton : MonoBehaviour
{
    [Header("Настройки Уровня")]
    [Tooltip("Индекс сцены (из Build Settings), которую эта кнопка должна загрузить.")]
    public int levelBuildIndex;

    [Header("Объекты")]
    [Tooltip("Объект с 'замком', который будет скрываться, если уровень открыт.")]
    public GameObject lockIcon; // Необязательно, можно оставить пустым

    private Button button;

    void Start()
    {
        button = GetComponent<Button>();

        // Проверяем, существует ли LevelManager
        if (LevelManager.instance == null)
        {
            Debug.LogError("LevelManager не найден на сцене!");
            return;
        }

        // Проверяем статус разблокировки
        bool isUnlocked = LevelManager.instance.IsLevelUnlocked(levelBuildIndex);

        if (isUnlocked)
        {
            // Уровень РАЗБЛОКИРОВАН
            button.interactable = true; // Кнопка активна
            if (lockIcon != null)
            {
                lockIcon.SetActive(false); // Прячем "замок"
            }

            // Назначаем функции LoadLevel() на нажатие кнопки
            button.onClick.AddListener(LoadLevel);
        }
        else
        {
            // Уровень ЗАБЛОКИРОВАН
            button.interactable = false; // Кнопка неактивна (серая)
            if (lockIcon != null)
            {
                lockIcon.SetActive(true); // Показываем "замок"
            }
        }
    }

    /// <summary>
    /// Загружает сцену, индекс которой указан в 'levelBuildIndex'
    /// </summary>
    void LoadLevel()
    {
        SceneManager.LoadScene(levelBuildIndex);
    }
}