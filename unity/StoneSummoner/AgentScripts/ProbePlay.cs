using UnityEngine;
using UnityEngine.SceneManagement;
using StoneSummoner.Loop;
using StoneSummoner.UI;

var scene = SceneManager.GetActiveScene().name;
var playing = Application.isPlaying;
var dir = GameDirector.Instance;
var boot = Object.FindFirstObjectByType<GameBootstrap>();
var all = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
return $"playing={playing} scene={scene} dir={(dir!=null)} boot={(boot!=null)} mb={all.Length}";
