using UnityEngine; // Подключает пространство имён для использования классов Unity или .NET.
using System.Collections; // Подключает пространство имён для использования классов Unity или .NET.
using System.Collections.Generic; // Подключает пространство имён для использования классов Unity или .NET.

namespace CannonTargets // Объединяет связанные классы проекта в пространство имён.
{ // Начинает блок класса, метода или условия.
    public class TargetSpawner : MonoBehaviour // Объявляет компонент игры, который можно добавить к объекту сцены.
    { // Начинает блок класса, метода или условия.
        public int MaxTargets = 5; // Объявляет доступное поле, свойство или метод этого компонента.
        public Vector2 Distance = new Vector2(30f, 45f); // Объявляет доступное поле, свойство или метод этого компонента.
        public Vector2 Height = new Vector2(6f, 11f); // Объявляет доступное поле, свойство или метод этого компонента.
        public Vector2 MassRange = new Vector2(1f, 5f); // Объявляет доступное поле, свойство или метод этого компонента.
        public Vector2 RadiusRange = new Vector2(0.4f, 1f); // Объявляет доступное поле, свойство или метод этого компонента.
        public Vector2 SpeedRange = new Vector2(2f, 5f); // Объявляет доступное поле, свойство или метод этого компонента.
        public float WallHeight = 20f; // Объявляет доступное поле, свойство или метод этого компонента.
        public float WallThickness = 1f; // Объявляет доступное поле, свойство или метод этого компонента.
        private Transform cannon; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private float innerMinX = -59f; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private float innerMaxX = 59f; // Объявляет внутреннее поле или метод, используемый этим компонентом.
        private readonly HashSet<TargetBehaviour> activeTargets = new HashSet<TargetBehaviour>(); // Объявляет внутреннее поле или метод, используемый этим компонентом.

        private void Start() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            MaxTargets = 5; // Эта строка выполняет часть логики скрипта.
            var controller = FindObjectOfType<CannonController>(); // Находит нужный компонент или объект сцены.
            if (controller) cannon = controller.transform; // Выполняет следующий блок только при выполнении указанного условия.
            CreateSideWalls(); // Эта строка выполняет часть логики скрипта.
            for (int i = 0; i < MaxTargets; i++) Spawn(); // Повторяет блок заданное число раз.
        } // Завершает текущий блок кода.

        private void CreateSideWalls() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            GameObject ground = GameObject.Find("Ground"); // Объявляет и инициализирует переменную для текущего расчёта.
            Bounds groundBounds = ground ? ground.GetComponent<Collider>().bounds // Находит нужный компонент или объект сцены.
                : new Bounds(new Vector3(0f, -0.5f, 25f), new Vector3(120f, 1f, 100f)); // Эта строка выполняет часть логики скрипта.
            float leftCenter = groundBounds.min.x + WallThickness * 0.5f; // Объявляет и инициализирует переменную для текущего расчёта.
            float rightCenter = groundBounds.max.x - WallThickness * 0.5f; // Объявляет и инициализирует переменную для текущего расчёта.
            innerMinX = groundBounds.min.x + WallThickness; // Эта строка выполняет часть логики скрипта.
            innerMaxX = groundBounds.max.x - WallThickness; // Эта строка выполняет часть логики скрипта.
            float wallY = groundBounds.max.y + WallHeight * 0.5f; // Объявляет и инициализирует переменную для текущего расчёта.
            CreateWall("Purple Wall Left", new Vector3(leftCenter, wallY, groundBounds.center.z), // Эта строка выполняет часть логики скрипта.
                new Vector3(WallThickness, WallHeight, groundBounds.size.z)); // Эта строка выполняет часть логики скрипта.
            CreateWall("Purple Wall Right", new Vector3(rightCenter, wallY, groundBounds.center.z), // Эта строка выполняет часть логики скрипта.
                new Vector3(WallThickness, WallHeight, groundBounds.size.z)); // Эта строка выполняет часть логики скрипта.
        } // Завершает текущий блок кода.

        private void CreateWall(string wallName, Vector3 position, Vector3 scale) // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            if (GameObject.Find(wallName)) return; // Выполняет следующий блок только при выполнении указанного условия.
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube); // Создаёт объект, нужный для работы игровой сцены.
            wall.name = wallName; // Эта строка выполняет часть логики скрипта.
            wall.transform.position = position; // Читает или изменяет положение объекта в сцене.
            wall.transform.localScale = scale; // Эта строка выполняет часть логики скрипта.
            wall.GetComponent<Renderer>().material.color = new Color(0.58f, 0.16f, 0.82f); // Находит нужный компонент или объект сцены.
            wall.AddComponent<TargetWall>(); // Эта строка выполняет часть логики скрипта.
        } // Завершает текущий блок кода.

        private void Spawn() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            Vector3 origin = cannon ? cannon.position : Vector3.zero; // Объявляет и инициализирует переменную для текущего расчёта.
            Vector3 direction = cannon ? cannon.forward : Vector3.forward; // Объявляет и инициализирует переменную для текущего расчёта.
            Vector3 position = origin + direction * Random.Range(Distance.x, Distance.y) // Выбирает случайное значение в указанном диапазоне.
                + Vector3.up * Random.Range(Height.x, Height.y); // Выбирает случайное значение в указанном диапазоне.
            float radius = Random.Range(RadiusRange.x, RadiusRange.y); // Выбирает случайное значение в указанном диапазоне.
            float minX = innerMinX + radius + 0.05f; // Объявляет и инициализирует переменную для текущего расчёта.
            float maxX = innerMaxX - radius - 0.05f; // Объявляет и инициализирует переменную для текущего расчёта.
            position.x = Mathf.Clamp(position.x + Random.Range(-12f, 12f), minX, maxX); // Выбирает случайное значение в указанном диапазоне.

            var target = GameObject.CreatePrimitive(PrimitiveType.Sphere); // Создаёт объект, нужный для работы игровой сцены.
            target.name = "Flying Target"; // Эта строка выполняет часть логики скрипта.
            target.transform.position = position; // Читает или изменяет положение объекта в сцене.
            target.GetComponent<Renderer>().material.color = new Color(0.95f, 0.28f, 0.12f); // Находит нужный компонент или объект сцены.
            target.AddComponent<Rigidbody>(); // Эта строка выполняет часть логики скрипта.
            var behaviour = target.AddComponent<TargetBehaviour>(); // Объявляет и инициализирует переменную для текущего расчёта.
            float velocityX = Random.Range(SpeedRange.x, SpeedRange.y) * (Random.value < 0.5f ? -1f : 1f); // Читает или задаёт скорость движущегося тела.
            behaviour.Initialize(Random.Range(MassRange.x, MassRange.y), radius, Vector3.right * velocityX); // Читает или задаёт скорость движущегося тела.
            behaviour.HitCallback = HandleTargetHit; // Эта строка выполняет часть логики скрипта.
            activeTargets.Add(behaviour); // Эта строка выполняет часть логики скрипта.
        } // Завершает текущий блок кода.

        private void HandleTargetHit(TargetBehaviour target) // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            activeTargets.Remove(target); // Эта строка выполняет часть логики скрипта.
            StartCoroutine(RefillAfterTargetIsGone()); // Запускает или продолжает отложенное действие игры.
        } // Завершает текущий блок кода.

        private IEnumerator RefillAfterTargetIsGone() // Объявляет внутреннее поле или метод, используемый этим компонентом.
        { // Начинает блок класса, метода или условия.
            yield return null; // Запускает или продолжает отложенное действие игры.
            if (activeTargets.Count < MaxTargets) Spawn(); // Выполняет следующий блок только при выполнении указанного условия.
        } // Завершает текущий блок кода.
    } // Завершает текущий блок кода.
} // Завершает текущий блок кода.
