using UnityEngine;

public class ItemSpawn : MonoBehaviour
{

    // правая граница, чтобы помидоры не падали мимо кухни
    public GameObject RightSide;

    // массив (список) для наших префабов (синий помидор внизу)
    public GameObject[] items;

    // переменные времени: старт и частота (как часто падает)
    public float startDelay;
    public float repeatRate;

    // срабатывает один раз при старте игры
    void Start()
    {
        // Юнити: пожалуйста, вызывай функцию "Spawn" постоянно!
        InvokeRepeating("Spawn", startDelay, repeatRate);
    }

    // эта функция рождает новый помидор из пустоты!
    void Spawn()
    {
        // находим случайную точку X (между Спавнером слева и границей RightSide справа)
        float randomX = Random.Range(gameObject.transform.position.x, RightSide.transform.position.x);

        // сохраняем эту 3D точку (по правилам 2D игры ось Z равна 0)
        Vector3 pos = new Vector3(randomX, gameObject.transform.position.y, 0);

        // рождаем (Instantiate) наш помидор на этой случайной позиции
        Instantiate(items[Random.Range(0, items.Length)], pos, gameObject.transform.rotation);
    }
}
