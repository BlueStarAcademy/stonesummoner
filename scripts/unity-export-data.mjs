#!/usr/bin/env node
/**
 * Pure-JS export of monster + stage catalogs for Unity (no tsx).
 * Parses packages/data roster + scenario area tables.
 */
import { mkdirSync, readFileSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const __dirname = dirname(fileURLToPath(import.meta.url));
const root = join(__dirname, "..");
const outDir = join(root, "unity/StoneSummoner/Assets/Resources/Data");

const ELEMENTS = ["fire", "water", "wind", "light", "dark"];

function baseStatsFor(stars, role) {
  const s = Math.max(1, Math.min(5, stars));
  const tier = {
    1: { hp: 2600, atk: 135, def: 120, spd: 95 },
    2: { hp: 3200, atk: 170, def: 145, spd: 97 },
    3: { hp: 3900, atk: 215, def: 175, spd: 100 },
    4: { hp: 4800, atk: 270, def: 215, spd: 102 },
    5: { hp: 5900, atk: 340, def: 260, spd: 105 },
  }[s];
  const bias = {
    attacker: { atk: 32, hp: -250, critRate: 8, spd: 2 },
    support: { atk: -63, hp: 500, def: 30, critRate: -5 },
    tank: { atk: -45, hp: 700, def: 90, spd: -4 },
    debuffer: { atk: -9, spd: 3 },
    stonesage: { atk: -18, spd: 1, def: 20 },
    capturer: { spd: 6, critRate: 5 },
  }[role] || {};
  return {
    hp: tier.hp + (bias.hp || 0),
    atk: tier.atk + (bias.atk || 0),
    def: tier.def + (bias.def || 0),
    spd: tier.spd + (bias.spd || 0),
    critRate: 20 + (bias.critRate || 0),
    critDmg: 55 + (role === "attacker" ? 10 : 0),
  };
}

function defaultSkills(role, stars) {
  const heal = role === "support";
  return [
    { id: "s1", name: "기본", coeff: 1.0, cooldown: 0, heal: false },
    { id: "s2", name: "스킬", coeff: heal ? 0.85 : 1.35, cooldown: 2, heal },
    { id: "s3", name: "각성기", coeff: heal ? 1.1 : 1.8 + stars * 0.02, cooldown: 3, heal: false },
  ];
}

function parseRoster(src) {
  const re =
    /\{\s*familyId:\s*"([^"]+)",\s*nameKo:\s*"([^"]+)",\s*naturalStars:\s*(\d+),\s*role:\s*"([^"]+)"/g;
  const families = [];
  let m;
  while ((m = re.exec(src))) {
    families.push({
      familyId: m[1],
      nameKo: m[2],
      naturalStars: Number(m[3]),
      role: m[4],
    });
  }
  return families;
}

const rosterSrc = readFileSync(join(root, "packages/data/src/monsters/roster.ts"), "utf8");
const families = parseRoster(rosterSrc);
const monsters = [];
for (const f of families) {
  const stats = baseStatsFor(f.naturalStars, f.role);
  const skills = defaultSkills(f.role, f.naturalStars);
  for (const el of ELEMENTS) {
    const id = `${f.familyId}_${el}`;
    monsters.push({
      id,
      name: f.nameKo,
      familyId: f.familyId,
      artKey: id,
      element: el,
      stars: f.naturalStars,
      role: f.role,
      baseStats: stats,
      skills,
    });
  }
}

// Main quest stages (mirror scenario.ts MQ areas + enemy pool)
const AREAS = [
  { map: 1, slug: "garen", areaKo: "월영숲" },
  { map: 2, slug: "tower", areaKo: "용맹의 탑" },
  { map: 3, slug: "ruins", areaKo: "고대 유적" },
  { map: 4, slug: "mist", areaKo: "안개 습지" },
  { map: 5, slug: "flame", areaKo: "화염 협곡" },
  { map: 6, slug: "frost", areaKo: "서리 고원" },
  { map: 7, slug: "thunder", areaKo: "천둥 산맥" },
  { map: 8, slug: "abyss", areaKo: "심연 해안" },
  { map: 9, slug: "seal", areaKo: "봉인 성채" },
  { map: 10, slug: "dune", areaKo: "황금 사막" },
  { map: 11, slug: "star", areaKo: "별빛 정글" },
  { map: 12, slug: "obsidian", areaKo: "흑요 지하" },
  { map: 13, slug: "end", areaKo: "종언의 신전" },
];
const MQ_ENEMY_POOL = [
  "cinder_imp_fire",
  "dew_slime_water",
  "gale_bat_wind",
  "magic_archer_fire",
  "capture_hound_dark",
  "seal_apprentice_light",
  "scout_sniper_wind",
  "dew_healer_water",
  "wolf_fighter_fire",
  "steel_armor_water",
  "lotus_dancer_wind",
  "flame_warrior_fire",
  "seal_elder_light",
  "storm_spearmaster_light",
  "abyss_priest_dark",
  "glacier_mage_water",
  "dragon_knight_fire",
];
const LEVEL_START = [1, 3, 8, 13, 16, 19, 22, 24, 27, 30, 32, 35, 37];
const LEVEL_OFF = [0, 1, 1, 2, 2, 3, 4];

function mqEnemyPoolCap(map, stage) {
  const unlocked = 2 + (map - 1) * 2 + Math.floor((stage - 1) / 2);
  return Math.min(MQ_ENEMY_POOL.length - 1, unlocked);
}
function mqEnemies(map, stage) {
  const count = Math.min(4, 1 + Math.floor((stage - 1) / 2) + (map >= 8 ? 1 : 0));
  const pool = MQ_ENEMY_POOL.slice(0, mqEnemyPoolCap(map, stage) + 1);
  const start = (map * 3 + stage) % pool.length;
  return Array.from({ length: count }, (_, i) => pool[(start + i) % pool.length]);
}

const stages = [];
for (const area of AREAS) {
  for (let stage = 1; stage <= 7; stage++) {
    const boss = stage === 7;
    stages.push({
      id: `${area.slug}_${area.map}_${stage}`,
      name: boss ? `${area.areaKo} ${area.map}-${stage} · 시련` : `${area.areaKo} ${area.map}-${stage}`,
      area: area.areaKo,
      map: area.map,
      stage,
      energy: boss ? 7 : 5,
      boardSize: area.map === 1 && stage <= 3 ? 5 : 7,
      enemies: mqEnemies(area.map, stage),
      enemyLevel: LEVEL_START[area.map - 1] + LEVEL_OFF[stage - 1],
      battleBg: `map-${String(area.map).padStart(2, "0")}`,
    });
  }
}

mkdirSync(outDir, { recursive: true });
writeFileSync(join(outDir, "monsters.json"), JSON.stringify({ monsters }), "utf8");
writeFileSync(join(outDir, "stages.json"), JSON.stringify({ stages }), "utf8");
console.log(`Wrote ${monsters.length} monsters (${families.length} families), ${stages.length} stages`);
