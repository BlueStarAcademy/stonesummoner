#!/usr/bin/env node
/**
 * Sync curated web art → Unity Assets/Resources/Art as PNG (mobile Resources.Load).
 * Full roster art is huge; sync starters + MQ enemy pool + a few summon families.
 */
import {
  existsSync,
  mkdirSync,
  readdirSync,
  rmSync,
  writeFileSync,
} from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const __dirname = dirname(fileURLToPath(import.meta.url));
const root = join(__dirname, "..");
const srcArt = join(root, "apps/web/public/art");
const dstArt = join(root, "unity/StoneSummoner/Assets/Resources/Art");
const sharp = (await import("sharp")).default;

const ELEMENTS = ["fire", "water", "wind", "light", "dark"];
const FAMILIES = [
  // starters / hub
  "wolf_fighter",
  "forest_sprite",
  "cinder_imp",
  // MQ enemy pool
  "dew_slime",
  "gale_bat",
  "magic_archer",
  "capture_hound",
  "seal_apprentice",
  "scout_sniper",
  "dew_healer",
  "steel_armor",
  "lotus_dancer",
  "flame_warrior",
  "seal_elder",
  "storm_spearmaster",
  "abyss_priest",
  "glacier_mage",
  "dragon_knight",
  // extra summon flavor
  "stone_golem",
  "shadow_thief",
  "mace_soldier",
  "heal_priest",
];

function ensureDir(p) {
  mkdirSync(p, { recursive: true });
}

async function toPng(from, to, size) {
  if (!existsSync(from)) return false;
  ensureDir(dirname(to));
  let pipeline = sharp(from).ensureAlpha();
  if (size) pipeline = pipeline.resize(size, size, { fit: "inside" });
  await pipeline.png({ compressionLevel: 9 }).toFile(to);
  return true;
}

async function copyDirWebpAsPng(relSrc, relDst, pred, size) {
  const fromDir = join(srcArt, relSrc);
  if (!existsSync(fromDir)) return 0;
  let n = 0;
  for (const name of readdirSync(fromDir)) {
    if (pred && !pred(name)) continue;
    if (!/\.webp$/i.test(name)) continue;
    const out = name.replace(/\.webp$/i, ".png");
    if (await toPng(join(fromDir, name), join(dstArt, relDst, out), size)) n++;
  }
  return n;
}

ensureDir(dstArt);
// wipe previous monster dump if present (avoid 1GB commits)
for (const sub of ["Monster"]) {
  const p = join(dstArt, sub);
  if (existsSync(p)) rmSync(p, { recursive: true, force: true });
}

console.log(`hub: ${await copyDirWebpAsPng("hub", "Hub", null, 512)}`);
console.log(
  `battle/bg: ${await copyDirWebpAsPng(
    "battle/bg",
    "Battle/Bg",
    (n) => /^(map-\d+|arena)/i.test(n),
    1280,
  )}`,
);

let resN = 0;
const resDir = join(srcArt, "ui/res");
if (existsSync(resDir)) {
  for (const name of readdirSync(resDir)) {
    const from = join(resDir, name);
    if (/\.(webp|svg)$/i.test(name)) {
      const out = name.replace(/\.(webp|svg)$/i, ".png");
      if (await toPng(from, join(dstArt, "UI/Res", out), 128)) resN++;
    }
  }
}
console.log(`ui/res: ${resN}`);

const artKeys = new Set();
for (const f of FAMILIES) for (const e of ELEMENTS) artKeys.add(`${f}_${e}`);

let portrait = 0;
let battle = 0;
let skill = 0;
for (const key of artKeys) {
  if (
    await toPng(
      join(srcArt, "monster", `${key}.webp`),
      join(dstArt, "Monster", `${key}.png`),
      512,
    )
  )
    portrait++;
  if (
    await toPng(
      join(srcArt, "monster/battle", `${key}-front.webp`),
      join(dstArt, "Monster/Battle", `${key}-front.png`),
      768,
    )
  )
    battle++;
  const fam = key.replace(/_(fire|water|wind|light|dark)$/, "");
  const el = key.split("_").pop();
  for (let s = 1; s <= 3; s++) {
    const sk = `${fam}-${el}-s${s}.webp`;
    if (
      await toPng(
        join(srcArt, "monster/skill", sk),
        join(dstArt, "Monster/Skill", sk.replace(/\.webp$/i, ".png")),
        192,
      )
    )
      skill++;
  }
}
console.log(`monster portraits: ${portrait}, battle: ${battle}, skills: ${skill}`);
writeFileSync(join(dstArt, ".synced"), new Date().toISOString(), "utf8");
console.log("done");
