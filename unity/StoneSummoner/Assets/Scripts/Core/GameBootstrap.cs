using UnityEngine;

namespace StoneSummoner.Core
{
    /// <summary>
    /// Entry stub for the Unity remake. Expand into scene flow / DI later.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private bool logOnAwake = true;

        private void Awake()
        {
            if (logOnAwake)
            {
                Debug.Log("StoneSummoner Unity bootstrap ready");
            }
        }
    }
}
