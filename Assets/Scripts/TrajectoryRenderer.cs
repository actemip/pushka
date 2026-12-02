using UnityEngine; // Подключает пространство имён для использования классов Unity или .NET.

namespace CannonTargets // Объединяет связанные классы проекта в пространство имён.
{ // Начинает блок класса, метода или условия.
    public class TrajectoryRenderer : MonoBehaviour // Объявляет компонент игры, который можно добавить к объекту сцены.
    { // Начинает блок класса, метода или условия.
        public Transform Muzzle; // Объявляет доступное поле, свойство или метод этого компонента.
        public LineRenderer Line; // Объявляет доступное поле, свойство или метод этого компонента.
        public float WindX = 0.25f; // Объявляет доступное поле, свойство или метод этого компонента.
        [Range(0.02f, 0.15f)] public float Step = 0.05f; // Задаёт диапазон значения в инспекторе Unity.
        public int MaxSteps = 240; // Объявляет доступное поле, свойство или метод этого компонента.
        private float mass = 4f, radius = 0.15f, speed = 35f; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private TargetBehaviour[] targets = System.Array.Empty<TargetBehaviour>(); // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private float targetRefreshTimer; // Объявляет внутреннее поле или метод, используемый этим компонентом.

        public void SetPreview(float m, float r, float launchSpeed) // Объявляет доступное поле, свойство или метод этого компонента.
        { mass = m; radius = r; speed = launchSpeed; } // Эта строка выполняет часть логики скрипта.

        private void LateUpdate() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            if (!Muzzle || !Line) return; // Выполняет следующий блок только при выполнении указанного условия.
            Vector3[] points = Ballistics.Predict(Muzzle.position, Muzzle.forward * speed, // Обновляет точки и отображение расчётной траектории.
                mass, radius, new Vector3(WindX, 0f, 0f), Step, MaxSteps, 0f); // Эта строка выполняет часть логики скрипта.
            Line.positionCount = points.Length; // Обновляет точки и отображение расчётной траектории.
            Line.SetPositions(points); // Обновляет точки и отображение расчётной траектории.

            targetRefreshTimer -= Time.deltaTime; // Эта строка выполняет часть логики скрипта.
            if (targetRefreshTimer <= 0f) // Выполняет следующий блок только при выполнении указанного условия.
            { // Начинает блок класса, метода или условия.
                targets = FindObjectsOfType<TargetBehaviour>(); // Находит нужный компонент или объект сцены.
                targetRefreshTimer = 0.2f; // Эта строка выполняет часть логики скрипта.
            } // Завершает текущий блок кода.

            foreach (TargetBehaviour target in targets) // Обрабатывает каждый элемент коллекции по очереди.
            { // Начинает блок класса, метода или условия.
                if (!target) continue; // Выполняет следующий блок только при выполнении указанного условия.
                float radiusWithLine = target.Radius + Line.startWidth * 0.5f; // Объявляет и инициализирует переменную для текущего расчёта.
                bool intersects = false; // Объявляет и инициализирует переменную для текущего расчёта.
                for (int i = 0; i < points.Length - 1; i++) // Повторяет блок заданное число раз.
                { // Начинает блок класса, метода или условия.
                    Vector3 segment = points[i + 1] - points[i]; // Обновляет точки и отображение расчётной траектории.
                    float lengthSquared = segment.sqrMagnitude; // Объявляет и инициализирует переменную для текущего расчёта.
                    float t = lengthSquared > 0f // Объявляет и инициализирует переменную для текущего расчёта.
                        ? Mathf.Clamp01(Vector3.Dot(target.transform.position - points[i], segment) / lengthSquared) // Читает или изменяет положение объекта в сцене.
                        : 0f; // Эта строка выполняет часть логики скрипта.
                    Vector3 closest = points[i] + segment * t; // Обновляет точки и отображение расчётной траектории.
                    if ((target.transform.position - closest).sqrMagnitude <= radiusWithLine * radiusWithLine) // Выполняет следующий блок только при выполнении указанного условия.
                    { // Начинает блок класса, метода или условия.
                        intersects = true; // Эта строка выполняет часть логики скрипта.
                        break; // Эта строка выполняет часть логики скрипта.
                    } // Завершает текущий блок кода.
                } // Завершает текущий блок кода.
                target.SetTrajectoryHighlighted(intersects); // Настраивает цвет или визуальное состояние объекта.
            } // Завершает текущий блок кода.
        } // Завершает текущий блок кода.
    } // Завершает текущий блок кода.
} // Завершает текущий блок кода.
