#if UNITY_EDITOR
using Cheprasov.Gameplay;
using Cheprasov.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cheprasov.Editor
{
    [InitializeOnLoad]
    public static class ProjectBootstrap
    {
        static ProjectBootstrap()
        {
            EditorApplication.delayCall += EnsureScene;
        }

        [MenuItem("Cheprasov/Create Starter City Scene")]
        public static void EnsureScene()
        {
            const string scenePath = "Assets/Scenes/City.unity";
            if (System.IO.File.Exists(scenePath)) return;

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var world = new GameObject("City World");
            world.AddComponent<CityWorld>();

            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Vladimir Cheprasov - Player";
            player.transform.position = new Vector3(0, 1.1f, 0);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            player.AddComponent<CharacterController>();
            player.AddComponent<ThirdPersonPlayer>();
            player.AddComponent<DistrictMission>();

            var cameraObject = new GameObject("Third Person Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 4, -6);
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 65;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<ThirdPersonCamera>().SetTarget(player.transform);

            var lightObject = new GameObject("Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);

            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Cheprasov starter city scene created.");
        }
    }
}
#endif