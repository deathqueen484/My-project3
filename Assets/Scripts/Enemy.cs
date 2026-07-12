using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform[] waypoints; // Маршрут — массив точек
    public float speed = 2f; // Скорость перемещения
    private int currentWaypointIndex = 0;
    private bool isActive = false; // Враг активен или нет
    private int direction = 1; // Направление обхода маршрута: 1 — вперед, -1 — назад

    void Update()
    {
        if (isActive && waypoints.Length > 0)
        {
            MoveAlongRoute();
        }
    }

    // Метод для активации врага
    public void ActivateEnemy()
    {
        if (!isActive)
        {
            isActive = true;
            transform.position = waypoints[0].position;
            currentWaypointIndex = 0;
            direction = 1; // Обход по маршруту вперед
        }
    }

    private void MoveAlongRoute()
    {
        Transform targetWaypoint = waypoints[currentWaypointIndex];
        Vector3 directionToWaypoint = targetWaypoint.position - transform.position;

        // Поворачиваем врага в сторону движения
        if (directionToWaypoint.x != 0)
        {
            Vector3 localScale = transform.localScale;
            localScale.x = Mathf.Abs(localScale.x) * (directionToWaypoint.x > 0 ? 1 : -1);
            transform.localScale = localScale;
        }

        // Двигаемся к точке
        transform.position = Vector3.MoveTowards(transform.position, targetWaypoint.position, speed * Time.deltaTime);

        // Проверяем, достигли ли точки
        if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.1f)
        {
            // Меняем индекс точки
            currentWaypointIndex += direction;

            // Зацикливание маршрута
            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = 0;
            }
            else if (currentWaypointIndex < 0)
            {
                currentWaypointIndex = waypoints.Length - 1;
            }
        }
    }
}