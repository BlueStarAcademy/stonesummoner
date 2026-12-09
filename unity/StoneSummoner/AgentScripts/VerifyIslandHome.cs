using UnityEngine;
using StoneSummoner.Loop;
using StoneSummoner.Core;
using StoneSummoner.UI;
using StoneSummoner.Home;

if (!Application.isPlaying) return "FAIL: not playing";
var dir = GameDirector.Instance;
if (dir == null) return "FAIL: no director";
GameLoop.Instance.GoHome();
dir.Island.TickProduction();
var pond = dir.Island.CollectPond();
dir.Island.Roster.Scrolls = Mathf.Max(2, dir.Island.Roster.Scrolls);
var summon = dir.TrySummon();
var tri = ArtSprites.HomeIsland();
var spots = IslandLayout.Spots.Count;
return $"OK home spots={spots} tri={(tri!=null)} pond={pond} summon={summon} gold={dir.Island.Gold}";
