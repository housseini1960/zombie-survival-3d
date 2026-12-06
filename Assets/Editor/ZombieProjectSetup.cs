#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieSurvival.Editor
{
    public static class ZombieProjectSetup
    {
        [MenuItem("Zombie Survival/Créer la scène principale")]
        public static void CreateMainScene()
        {
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject marker = new GameObject("Runtime Builder creates the game when Play starts");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
            Selection.activeObject = marker;
            Debug.Log("Scène prête. Clique sur Play pour lancer Zombie Survival 3D.");
        }
    }
}
#endif
