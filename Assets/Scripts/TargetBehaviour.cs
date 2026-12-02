using UnityEngine; // Подключает пространство имён для использования классов Unity или .NET.

namespace CannonTargets // Объединяет связанные классы проекта в пространство имён.
{ // Начинает блок класса, метода или условия.
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))] // Гарантирует наличие нужных физических компонентов на объекте.
    public class TargetBehaviour : MonoBehaviour // Объявляет компонент игры, который можно добавить к объекту сцены.
    { // Начинает блок класса, метода или условия.
        public float Mass { get; private set; } // Объявляет доступное поле, свойство или метод этого компонента.
        public float Radius { get; private set; } // Объявляет доступное поле, свойство или метод этого компонента.
        public System.Action<TargetBehaviour> HitCallback; // Объявляет доступное поле, свойство или метод этого компонента.
        private Renderer targetRenderer; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private Color originalColor; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private bool hit; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private bool trajectoryHighlighted; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private float directionX; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private float speedX; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private Rigidbody body; // Объявляет внутреннее поле или метод, используемый этим компонентом.

        public void Initialize(float mass, float radius, Vector3 velocity) // Объявляет доступное поле, свойство или метод этого компонента.
        { // Начинает блок класса, метода или условия.
            Mass = mass; // Эта строка выполняет часть логики скрипта.
            Radius = radius; // Эта строка выполняет часть логики скрипта.
            body = GetComponent<Rigidbody>(); // Находит нужный компонент или объект сцены.
            body.mass = mass; // Эта строка выполняет часть логики скрипта.
            body.useGravity = false; // Эта строка выполняет часть логики скрипта.
            body.linearVelocity = velocity; // Читает или задаёт скорость движущегося тела.
            body.linearDamping = 0f; // Эта строка выполняет часть логики скрипта.
            body.interpolation = RigidbodyInterpolation.Interpolate; // Эта строка выполняет часть логики скрипта.
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // Эта строка выполняет часть логики скрипта.
            body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation; // Эта строка выполняет часть логики скрипта.
            GetComponent<SphereCollider>().radius = radius; // Находит нужный компонент или объект сцены.
            directionX = Mathf.Sign(velocity.x); // Читает или задаёт скорость движущегося тела.
            speedX = Mathf.Abs(velocity.x); // Читает или задаёт скорость движущегося тела.
            targetRenderer = GetComponent<Renderer>(); // Находит нужный компонент или объект сцены.
            originalColor = targetRenderer.material.color; // Настраивает цвет или визуальное состояние объекта.
        } // Завершает текущий блок кода.

        private void OnCollisionEnter(Collision collision) // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            if (!collision.collider.GetComponent<TargetWall>()) return; // Выполняет следующий блок только при выполнении указанного условия.
            directionX = -directionX; // Эта строка выполняет часть логики скрипта.
            body.linearVelocity = Vector3.right * directionX * speedX; // Читает или задаёт скорость движущегося тела.
        } // Завершает текущий блок кода.

        public bool TryHit() // Объявляет доступное поле, свойство или метод этого компонента.
        { // Начинает блок класса, метода или условия.
            if (hit) return false; // Выполняет следующий блок только при выполнении указанного условия.
            hit = true; // Эта строка выполняет часть логики скрипта.
            HitCallback?.Invoke(this); // Эта строка выполняет часть логики скрипта.
            return true; // Возвращает рассчитанное значение или завершает текущий метод.
        } // Завершает текущий блок кода.

        public void SetTrajectoryHighlighted(bool highlighted) // Объявляет доступное поле, свойство или метод этого компонента.
        { // Начинает блок класса, метода или условия.
            if (!targetRenderer) targetRenderer = GetComponent<Renderer>(); // Выполняет следующий блок только при выполнении указанного условия.
            if (!targetRenderer || trajectoryHighlighted == highlighted) return; // Выполняет следующий блок только при выполнении указанного условия.
            trajectoryHighlighted = highlighted; // Эта строка выполняет часть логики скрипта.
            targetRenderer.material.color = highlighted ? Color.white : originalColor; // Настраивает цвет или визуальное состояние объекта.
        } // Завершает текущий блок кода.
    } // Завершает текущий блок кода.
} // Завершает текущий блок кода.
