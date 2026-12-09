using UnityEngine;
using StoneSummoner.Core;
using StoneSummoner.Loop;
using StoneSummoner.UI;
using StoneSummoner.Home;

if (!Application.isPlaying) return "FAIL not playing";
var tri = ArtSprites.HomeIsland();
var sky = ArtSprites.HomeSky();
var hub = ArtSprites.Hub("bldg-summon");
if (GameLoop.Instance != null) GameLoop.Instance.GoHome();
var tw = tri != null ? tri.rect.width : 0;
var th = tri != null ? tri.rect.height : 0;
return $"OK tri={(tri!=null)} {tw}x{th} sky={(sky!=null)} hub={(hub!=null)} spots={IslandLayout.Spots.Count} loop={(GameLoop.Instance!=null)}";
