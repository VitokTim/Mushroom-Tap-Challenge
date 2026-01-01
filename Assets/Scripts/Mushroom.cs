using UnityEngine;

public class Mushroom : MonoBehaviour
{
    public float fallSpeed = 3f;
    public bool isGood = true;

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        // Падение
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // Проверка, долетел ли до низа экрана
        if (transform.position.y < -5f)
        {
            if (isGood)
            {
                // Хороший гриб дошёл до низа -> конец игры
                GameManager.Instance.GameOver();
            }
            Destroy(gameObject);
        }
    }

    private void OnMouseDown() // срабатывает при тапе/клике
    {
        if (GameManager.Instance.isGameOver) return;

        if (isGood)
        {
            GameManager.Instance.AddScore(1);
            Destroy(gameObject);
        }
        else
        {
            // Тапнули по плохому грибу -> конец игры
            GameManager.Instance.GameOver();
            Destroy(gameObject);
        }
    }
}
