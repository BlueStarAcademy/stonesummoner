using UnityEngine;
using StoneSummoner.Core;
using StoneSummoner.Loop;
using StoneSummoner.UI;
using StoneSummoner.Home;

if (!Application.isPlaying) return "FAIL not playing";
GameLoop.Instance.GoHome();
yield return null;
