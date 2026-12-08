using StoneSummoner.Core;
using StoneSummoner.Loop;
using UnityEngine;

namespace StoneSummoner.UI
{
    /// <summary>Boots palette-backed shell: Title → Home → Battle loop.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        void Awake()
        {
            if (FindFirstObjectByType<GameLoop>() == null)
                new GameObject("GameLoop").AddComponent<GameLoop>();
            if (FindFirstObjectByType<GameDirector>() == null)
                new GameObject("GameDirector").AddComponent<GameDirector>();

            if (Camera.main != null)
            {
                Camera.main.backgroundColor = Palette.Floor;
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
                Camera.main.orthographic = true;
            }

            var ui = gameObject.GetComponent<GameShellUI>();
            if (ui == null) ui = gameObject.AddComponent<GameShellUI>();
            ui.Build();
            GameLoop.Instance.GoTitle();
            Debug.Log("StoneSummoner Unity remake boot");
        }
    }
}
