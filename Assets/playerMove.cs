using UnityEngine;

public class playerMove : MonoBehaviour
{

    // Публичная переменная для настройки скорости в окне Unity
    public float speed;

    // Внутренние переменные, чтобы компьютер знал, кто он
    private Rigidbody2D rb;
    private float x;
    private Vector2 move;

    // Эта функция работает один раз, когда мы нажимаем ПУСК (PLAY)
    void Start()
    {
        // Мы берем компонент гравитации с нашего объекта (со сковородки)
        rb = GetComponent<Rigidbody2D>();
    }

    // FixedUpdate нужно использовать, когда мы работаем с физикой 2D
    void FixedUpdate()
    {
        // Unity сама понимает клавиши А и Д (или стрелки) на клавиатуре (это Horizontal)
        x = Input.GetAxis("Horizontal");

        // Математика: умножаем направление на скорость! Позиция Y остается старой, чтобы мы не летали вверх
        move = new Vector2(x * speed, rb.linearVelocity.y);

        // Говорим сковородке ехать с этой новой скоростью
        rb.linearVelocity = move;
    }
}