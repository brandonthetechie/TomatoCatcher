using UnityEngine;

public class timeDestroyer : MonoBehaviour
{

    // публичная переменная: время жизни нашего помидора
    public float aliveTimer;

    // исполняется 1 раз при старте
    void Start()
    {
        // Уничтожаем объект (gameObject) через время (aliveTimer). Иначе компьютер зависнет от лишнего мусора!
        Destroy(gameObject, aliveTimer);
    }
}