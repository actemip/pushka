using UnityEngine; // Подключает пространство имён для использования классов Unity или .NET.
using UnityEngine.InputSystem; // Подключает пространство имён для использования классов Unity или .NET.

namespace CannonTargets // Объединяет связанные классы проекта в пространство имён.
{ // Начинает блок класса, метода или условия.
    public class CannonController : MonoBehaviour // Объявляет компонент игры, который можно добавить к объекту сцены.
    { // Начинает блок класса, метода или условия.
        public Transform Muzzle; // Объявляет доступное поле, свойство или метод этого компонента.
        public Transform AimPivot; // Объявляет доступное поле, свойство или метод этого компонента.
        public TrajectoryRenderer Trajectory; // Объявляет доступное поле, свойство или метод этого компонента.
        public float MoveSpeed = 12f; // Объявляет доступное поле, свойство или метод этого компонента.
        public float TurnSpeed = 75f; // Объявляет доступное поле, свойство или метод этого компонента.
        public float ElevationSpeed = 45f; // Объявляет доступное поле, свойство или метод этого компонента.
        public float MinElevation = -5f; // Объявляет доступное поле, свойство или метод этого компонента.
        public float MaxElevation = 50f; // Объявляет доступное поле, свойство или метод этого компонента.
        public float LaunchSpeed = 35f; // Объявляет доступное поле, свойство или метод этого компонента.
        public float MinMass = 2f, MaxMass = 6f, MinRadius = 0.1f, MaxRadius = 0.2f; // Объявляет доступное поле, свойство или метод этого компонента.
        public float NextMass { get; private set; } // Объявляет доступное поле, свойство или метод этого компонента.
        public float NextRadius { get; private set; } // Объявляет доступное поле, свойство или метод этого компонента.
        private float shootCooldown; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private float elevation = 12f; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private Camera followCamera; // Объявляет внутреннее поле или метод, используемый этим компонентом.

        private void Start() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            ConfigureAimPivot(); // Эта строка выполняет часть логики скрипта.
            AttachCamera(); // Эта строка выполняет часть логики скрипта.
            RollNextRound(); // Эта строка выполняет часть логики скрипта.
        } // Завершает текущий блок кода.

        private void AttachCamera() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            followCamera = Camera.main; // Эта строка выполняет часть логики скрипта.
            if (!followCamera) return; // Выполняет следующий блок только при выполнении указанного условия.
            followCamera.transform.SetParent(transform, false); // Настраивает поворот или связь объекта с пушкой.
            followCamera.transform.localPosition = new Vector3(0f, 8f, -18f); // Эта строка выполняет часть логики скрипта.
            followCamera.transform.localRotation = Quaternion.Euler(8f, 0f, 0f); // Настраивает поворот или связь объекта с пушкой.
        } // Завершает текущий блок кода.

        private void ConfigureAimPivot() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            if (!AimPivot) // Выполняет следующий блок только при выполнении указанного условия.
            { // Начинает блок класса, метода или условия.
                AimPivot = new GameObject("Aim Pivot").transform; // Создаёт объект, нужный для работы игровой сцены.
                AimPivot.SetParent(transform, false); // Настраивает поворот или связь объекта с пушкой.

                Transform barrel = transform.Find("Barrel"); // Объявляет и инициализирует переменную для текущего расчёта.
                if (barrel) barrel.SetParent(AimPivot, true); // Выполняет следующий блок только при выполнении указанного условия.
                if (Muzzle && Muzzle.parent != AimPivot) Muzzle.SetParent(AimPivot, true); // Выполняет следующий блок только при выполнении указанного условия.
            } // Завершает текущий блок кода.

            AimPivot.localRotation = Quaternion.Euler(-elevation, 0f, 0f); // Настраивает поворот или связь объекта с пушкой.
        } // Завершает текущий блок кода.
        private void Update() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            float x = (Keyboard.current != null && Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current != null && Keyboard.current.aKey.isPressed ? 1f : 0f); // Объявляет и инициализирует переменную для текущего расчёта.
            float z = (Keyboard.current != null && Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current != null && Keyboard.current.sKey.isPressed ? 1f : 0f); // Объявляет и инициализирует переменную для текущего расчёта.
            Vector3 localMove = transform.right * x + transform.forward * z; // Формирует направление движения относительно поворота самой пушки.
            localMove.y = 0f; // Убирает вертикальную составляющую, чтобы пушка двигалась только по земле.
            transform.position += localMove.normalized * MoveSpeed * Time.deltaTime; // Перемещает пушку в выбранном локальном направлении с учётом времени кадра.
            float yaw = (Keyboard.current != null && Keyboard.current.eKey.isPressed ? 1f : 0f) - (Keyboard.current != null && Keyboard.current.qKey.isPressed ? 1f : 0f); // Объявляет и инициализирует переменную для текущего расчёта.
            transform.Rotate(Vector3.up, yaw * TurnSpeed * Time.deltaTime, Space.World); // Настраивает поворот или связь объекта с пушкой.
            float pitch = (Keyboard.current != null && Keyboard.current.upArrowKey.isPressed ? 1f : 0f) // Объявляет и инициализирует переменную для текущего расчёта.
                        - (Keyboard.current != null && Keyboard.current.downArrowKey.isPressed ? 1f : 0f); // Эта строка выполняет часть логики скрипта.
            elevation = Mathf.Clamp(elevation + pitch * ElevationSpeed * Time.deltaTime, MinElevation, MaxElevation); // Эта строка выполняет часть логики скрипта.
            if (AimPivot) AimPivot.localRotation = Quaternion.Euler(-elevation, 0f, 0f); // Выполняет следующий блок только при выполнении указанного условия.
            if (shootCooldown > 0f) shootCooldown -= Time.deltaTime; // Выполняет следующий блок только при выполнении указанного условия.
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && shootCooldown <= 0f) Fire(); // Выполняет следующий блок только при выполнении указанного условия.
            if (Trajectory) Trajectory.SetPreview(NextMass, NextRadius, LaunchSpeed); // Выполняет следующий блок только при выполнении указанного условия.
        } // Завершает текущий блок кода.

        private void RollNextRound() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            NextMass = Random.Range(MinMass, MaxMass); // Выбирает случайное значение в указанном диапазоне.
            NextRadius = Random.Range(MinRadius, MaxRadius); // Выбирает случайное значение в указанном диапазоне.
            if (Trajectory) Trajectory.SetPreview(NextMass, NextRadius, LaunchSpeed); // Выполняет следующий блок только при выполнении указанного условия.
        } // Завершает текущий блок кода.

        private void Fire() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            if (!Muzzle) return; // Выполняет следующий блок только при выполнении указанного условия.
            var shell = GameObject.CreatePrimitive(PrimitiveType.Sphere); // Создаёт объект, нужный для работы игровой сцены.
            shell.name = "Cannonball"; // Эта строка выполняет часть логики скрипта.
            shell.transform.position = Muzzle.position; // Читает или изменяет положение объекта в сцене.
            shell.transform.localScale = Vector3.one; // Эта строка выполняет часть логики скрипта.
            var renderer = shell.GetComponent<Renderer>(); // Находит нужный компонент или объект сцены.
            renderer.material.color = new Color(0.18f, 0.2f, 0.24f); // Настраивает цвет или визуальное состояние объекта.
            var body = shell.AddComponent<Rigidbody>(); // Объявляет и инициализирует переменную для текущего расчёта.
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // Эта строка выполняет часть логики скрипта.
            body.interpolation = RigidbodyInterpolation.Interpolate; // Эта строка выполняет часть логики скрипта.
            var drag = shell.AddComponent<QuadraticDrag>(); // Рассчитывает или применяет физическую силу.
            drag.SetPhysicalParams(NextMass, NextRadius); // Рассчитывает или применяет физическую силу.
            drag.Launch(Muzzle.forward * LaunchSpeed); // Рассчитывает или применяет физическую силу.
            GameStats.RegisterShot(); // Обновляет счётчик выстрелов или попаданий.
            shootCooldown = 0.25f; // Эта строка выполняет часть логики скрипта.
            RollNextRound(); // Эта строка выполняет часть логики скрипта.
        } // Завершает текущий блок кода.
    } // Завершает текущий блок кода.
} // Завершает текущий блок кода.



