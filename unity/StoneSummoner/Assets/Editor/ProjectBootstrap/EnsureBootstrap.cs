using StoneSummoner.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ProjectBootstrap
{
    public static class EnsureBootstrap
    {
        [MenuItem("StoneSummoner/Ensure Bootstrap In Scene")]
        public static void Run()
        {
            if (Object.FindFirstObjectByType<GameBootstrap>() == null)
            {
                var go = new GameObject("GameBootstrap");
                go.AddComponent<GameBootstrap>();
            }

            EditorSceneManager.MarkAllScenesDirty();
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("StoneSummoner bootstrap ensured");
        }

        // -executeMethod ProjectBootstrap.EnsureBootstrap.RunQuiet
        public static void RunQuiet()
        {
            Run();
        }
    }
}
