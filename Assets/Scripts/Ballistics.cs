using UnityEngine; // Подключает пространство имён для использования классов Unity или .NET.

namespace CannonTargets // Объединяет связанные классы проекта в пространство имён.
{ // Начинает блок класса, метода или условия.
    public static class Ballistics // Объявляет общий класс вспомогательной логики без экземпляра компонента.
    { // Начинает блок класса, метода или условия.
        public const float Gravity = 9.81f; // Объявляет доступное поле, свойство или метод этого компонента.
        public const float AirDensity = 1.225f; // Объявляет доступное поле, свойство или метод этого компонента.
        public const float DragCoefficient = 0.47f; // Объявляет доступное поле, свойство или метод этого компонента.

        public static Vector3 Acceleration(Vector3 velocity, float mass, float radius, Vector3 wind) // Объявляет доступное поле, свойство или метод этого компонента.
        { // Начинает блок класса, метода или условия.
            Vector3 relative = velocity - wind; // Читает или задаёт скорость движущегося тела.
            float area = Mathf.PI * radius * radius; // Объявляет и инициализирует переменную для текущего расчёта.
            Vector3 drag = relative.sqrMagnitude > 0.0001f // Рассчитывает или применяет физическую силу.
                ? -0.5f * AirDensity * DragCoefficient * area * relative.magnitude * relative // Рассчитывает или применяет физическую силу.
                : Vector3.zero; // Эта строка выполняет часть логики скрипта.
            return Vector3.down * Gravity + drag / Mathf.Max(0.01f, mass); // Возвращает рассчитанное значение или завершает текущий метод.
        } // Завершает текущий блок кода.

        public static Vector3[] Predict(Vector3 position, Vector3 velocity, float mass, float radius, // Объявляет доступное поле, свойство или метод этого компонента.
            Vector3 wind, float step, int maxSteps, float groundY) // Эта строка выполняет часть логики скрипта.
        { // Начинает блок класса, метода или условия.
            var points = new System.Collections.Generic.List<Vector3>(maxSteps + 1) { position }; // Обновляет точки и отображение расчётной траектории.
            for (int i = 0; i < maxSteps; i++) // Повторяет блок заданное число раз.
            { // Начинает блок класса, метода или условия.
                Vector3 a = Acceleration(velocity, mass, radius, wind); // Читает или задаёт скорость движущегося тела.
                Vector3 nextVelocity = velocity + a * step; // Читает или задаёт скорость движущегося тела.
                Vector3 nextPosition = position + (velocity + nextVelocity) * (0.5f * step); // Читает или задаёт скорость движущегося тела.
                position = nextPosition; // Эта строка выполняет часть логики скрипта.
                velocity = nextVelocity; // Читает или задаёт скорость движущегося тела.
                points.Add(position); // Обновляет точки и отображение расчётной траектории.
                if (position.y <= groundY) break; // Выполняет следующий блок только при выполнении указанного условия.
            } // Завершает текущий блок кода.
            return points.ToArray(); // Возвращает рассчитанное значение или завершает текущий метод.
        } // Завершает текущий блок кода.
    } // Завершает текущий блок кода.
} // Завершает текущий блок кода.
