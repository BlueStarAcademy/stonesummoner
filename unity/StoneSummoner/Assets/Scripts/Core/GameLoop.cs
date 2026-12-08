using System;
using UnityEngine;

namespace StoneSummoner.Core
{
    public enum RunState
    {
        Title,
        Home,
        Battle,
        Won,
        Lost,
        Paused
    }

    /// <summary>Single owner of app/run flow for shell + battle loop.</summary>
    public sealed class GameLoop : MonoBehaviour
    {
        public static GameLoop Instance { get; private set; }

        public RunState State { get; private set; } = RunState.Title;
        public event Action<RunState> StateChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void GoTitle() => Set(RunState.Title);
        public void GoHome() => Set(RunState.Home);
        public void StartBattle() => Set(RunState.Battle);
        public void Win() { if (State == RunState.Battle) Set(RunState.Won); }
        public void Lose() { if (State == RunState.Battle) Set(RunState.Lost); }
        public void Pause() { if (State == RunState.Battle || State == RunState.Home) Set(RunState.Paused); }
        public void Resume(RunState backTo) => Set(backTo);

        void Set(RunState s)
        {
            State = s;
            StateChanged?.Invoke(s);
        }
    }
}
