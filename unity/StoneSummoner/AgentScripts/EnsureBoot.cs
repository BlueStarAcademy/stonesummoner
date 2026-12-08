using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StoneSummoner.UI;

var scene = EditorSceneManager.GetActiveScene();
var boot = Object.FindFirstObjectByType<GameBootstrap>();
if (boot == null)
{
    var go = new GameObject("GameBootstrap");
    go.AddComponent<GameBootstrap>();
    EditorSceneManager.MarkSceneDirty(scene);
    EditorSceneManager.SaveScene(scene);
}
return $"scene={scene.path} boot={(Object.FindFirstObjectByType<GameBootstrap>()!=null)}";
