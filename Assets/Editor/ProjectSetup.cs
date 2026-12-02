using UnityEditor; // Подключает пространство имён для использования классов Unity или .NET.
using UnityEditor.SceneManagement; // Подключает пространство имён для использования классов Unity или .NET.
using UnityEngine; // Подключает пространство имён для использования классов Unity или .NET.
using UnityEngine.SceneManagement; // Подключает пространство имён для использования классов Unity или .NET.
using CannonTargets; // Подключает пространство имён для использования классов Unity или .NET.

[InitializeOnLoad] // Эта строка выполняет часть логики скрипта.
public static class ProjectSetup // Объявляет общий класс вспомогательной логики без экземпляра компонента.
{ // Начинает блок класса, метода или условия.
    static ProjectSetup() // Эта строка выполняет часть логики скрипта.
    { // Начинает блок класса, метода или условия.
        EditorApplication.delayCall += () => // Эта строка выполняет часть логики скрипта.
        { // Начинает блок класса, метода или условия.
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty) return; // Выполняет следующий блок только при выполнении указанного условия.
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Main.unity")) return; // Выполняет следующий блок только при выполнении указанного условия.
            CreateProjectScene(); // Эта строка выполняет часть логики скрипта.
        }; // Эта строка выполняет часть логики скрипта.
    } // Завершает текущий блок кода.

    [MenuItem("Cannon Targets/Rebuild demo scene")] // Эта строка выполняет часть логики скрипта.
    public static void CreateProjectScene() // Объявляет доступное поле, свойство или метод этого компонента.
    { // Начинает блок класса, метода или условия.
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes"); // Выполняет следующий блок только при выполнении указанного условия.
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // Объявляет и инициализирует переменную для текущего расчёта.
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube); // Создаёт объект, нужный для работы игровой сцены.
        ground.name = "Ground"; ground.transform.position = new Vector3(0, -0.5f, 25); ground.transform.localScale = new Vector3(120, 1, 100); // Читает или изменяет положение объекта в сцене.
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial("Ground Material", new Color(0.24f, 0.32f, 0.28f)); // Находит нужный компонент или объект сцены.

        var cannon = new GameObject("Cannon"); cannon.transform.position = new Vector3(0, 1.1f, 0); // Читает или изменяет положение объекта в сцене.
        var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder); baseObj.name = "Base"; baseObj.transform.SetParent(cannon.transform, false); baseObj.transform.localPosition = new Vector3(0, -0.45f, 0); baseObj.transform.localScale = new Vector3(1.3f, 0.45f, 1.3f); Object.DestroyImmediate(baseObj.GetComponent<Collider>()); baseObj.GetComponent<Renderer>().sharedMaterial = MakeMaterial("Cannon Material", new Color(0.12f, 0.16f, 0.2f)); // Создаёт объект, нужный для работы игровой сцены.
        var aimPivot = new GameObject("Aim Pivot").transform; aimPivot.SetParent(cannon.transform, false); aimPivot.localRotation = Quaternion.Euler(-12f, 0f, 0f); // Создаёт объект, нужный для работы игровой сцены.
        var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder); barrel.name = "Barrel"; barrel.transform.SetParent(aimPivot, false); barrel.transform.localPosition = new Vector3(0, 0, 1.15f); barrel.transform.localRotation = Quaternion.Euler(90, 0, 0); barrel.transform.localScale = new Vector3(0.38f, 1.2f, 0.38f); Object.DestroyImmediate(barrel.GetComponent<Collider>()); barrel.GetComponent<Renderer>().sharedMaterial = baseObj.GetComponent<Renderer>().sharedMaterial; // Создаёт объект, нужный для работы игровой сцены.
        var muzzle = new GameObject("Muzzle").transform; muzzle.SetParent(aimPivot, false); muzzle.localPosition = new Vector3(0, 0, 2.35f); // Создаёт объект, нужный для работы игровой сцены.
        var lineObj = new GameObject("Trajectory"); lineObj.transform.SetParent(cannon.transform, false); var line = lineObj.AddComponent<LineRenderer>(); line.useWorldSpace = true; line.startWidth = 0.08f; line.endWidth = 0.025f; line.material = MakeMaterial("Trajectory Material", new Color(1f, 0.8f, 0.15f)); line.numCapVertices = 4; // Создаёт объект, нужный для работы игровой сцены.
        var trajectory = cannon.AddComponent<TrajectoryRenderer>(); trajectory.Muzzle = muzzle; trajectory.Line = line; // Объявляет и инициализирует переменную для текущего расчёта.
        var controller = cannon.AddComponent<CannonController>(); controller.Muzzle = muzzle; controller.AimPivot = aimPivot; controller.Trajectory = trajectory; // Объявляет и инициализирует переменную для текущего расчёта.

        var spawner = new GameObject("Target Spawner"); spawner.AddComponent<TargetSpawner>().MaxTargets = 5; // Создаёт объект, нужный для работы игровой сцены.
        var manager = new GameObject("HUD"); manager.AddComponent<Hud>(); // Создаёт объект, нужный для работы игровой сцены.
        var cameraObj = new GameObject("Main Camera"); cameraObj.tag = "MainCamera"; cameraObj.transform.SetParent(cannon.transform, false); cameraObj.transform.localPosition = new Vector3(0, 8, -18); cameraObj.transform.localRotation = Quaternion.Euler(8, 0, 0); var cam = cameraObj.AddComponent<Camera>(); cam.fieldOfView = 65; cameraObj.AddComponent<AudioListener>(); // Создаёт объект, нужный для работы игровой сцены.
        var lightObj = new GameObject("Directional Light"); lightObj.transform.rotation = Quaternion.Euler(50, -30, 0); lightObj.AddComponent<Light>().type = LightType.Directional; // Создаёт объект, нужный для работы игровой сцены.
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity"); // Эта строка выполняет часть логики скрипта.
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) }; // Эта строка выполняет часть логики скрипта.
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh(); // Эта строка выполняет часть логики скрипта.
        Debug.Log("Cannon Targets scene created at Assets/Scenes/Main.unity"); // Эта строка выполняет часть логики скрипта.
    } // Завершает текущий блок кода.

    private static Material MakeMaterial(string name, Color color) // Объявляет внутреннее поле или метод, используемый этим компонентом.
    { // Начинает блок класса, метода или условия.
        string path = "Assets/" + name.Replace(" ", "") + ".mat"; // Объявляет и инициализирует переменную для текущего расчёта.
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path); if (existing) { existing.color = color; return existing; } // Настраивает цвет или визуальное состояние объекта.
        var shader = Shader.Find("Universal Render Pipeline/Lit"); if (!shader) shader = Shader.Find("Standard"); // Объявляет и инициализирует переменную для текущего расчёта.
        var material = new Material(shader) { name = name, color = color }; AssetDatabase.CreateAsset(material, path); return material; // Настраивает цвет или визуальное состояние объекта.
    } // Завершает текущий блок кода.
} // Завершает текущий блок кода.
