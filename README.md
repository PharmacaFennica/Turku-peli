# Projekti Aura — Turun tuomiokirkon alue (1911)
**Aloituspohja Godot 4.8 (.NET 10) + GPT-6.3 Astra (Keskitaso) -työnkululle**

Tämä paketti sisältää välittömästi testattavan, modulaarisen Godot 4.8 -projektin, jossa on:
- **Skarven-tyylinen Texel-Space PBR -shader** (`shaders/texel_snapped_pbr.gdshader`): `LIGHT_VERTEX` + `NORMAL` tekselinapsautus, 48/64 px/m tekselitiheys, ei normal-karttoja, dynaaminen märkyys (`world_wetness`).
- **Turun tuomiokirkon alue (1911)** (`expansions/zone_tuomiokirkko/`): Turun tuomiokirkko Unikankareella, Tuomiokirkontori, Vanha Akatemiatalo, Tuomiokirkkopuisto & Brahen jalusta, Aurajoki, Tuomiokirkkosilta, välkkyvät kaasulamput, torikoju ja yhteyshenkilö sekä partioiva santarmi.
- **Konseptikuvan mukainen HUD** (`ui/HudController.cs`): Turun vaakuna, kello/paikka, reaaliaikainen minikartta, `TEHTÄVÄ`/`PEITE`, 6-portainen `EPÄILYS`-mittari ja 3D-projektoitu `[E] LUOVUTA OIKOVEDOS`.
- **Laajennettava C# (.NET 10) -ydin** (`core_cs/`): `EventBus`, `WorldState` (JSON-tallennus), `ExpansionLoader` (`.pck`-tuki).
- **Valmiit GPT-6.3 Astra -dokumentit ja promptit** (`docs/CONTEXT_ANCHOR_48.md` ja `docs/ASTRA_PROMPTS_TUOMIOKIRKKO.md`).

## Pikakäynnistys Godot 4.8 (.NET) -editorissa
1. Varmista, että koneellasi on **Godot 4.8 .NET** sekä **.NET 10 SDK**.
2. Pura `.zip` ja avaa `project.godot` Godot 4.8:ssa.
3. (Suositus) Aja kerran `tools/ApplyAuraTextureImports.gd` (avaa skripti -> *File -> Run*), jotta kaikki tekstuurit tuodaan häviöttömänä ilman mipmappeja.
4. Paina **Build** (vasaraikoni oikeassa yläkulmassa) ja käynnistä peli (**F5**).
   - *Huom:* Jos Godot 4.8 -versiosi SDK-numero on esim. `4.8.1`, päivitä ensimmäinen rivi tiedostossa `ProjektAura.csproj`.

## Testausohjaimet pelissä
- `W A S D` — Liikkuminen
- `Shift` — Juoksu
- `Hiiri` — Kamera (`Esc` vapauttaa/lukitsee hiiren)
- `E` — Luovuta oikovedos kirjapainon yhteyshenkilölle torikojulla (kokeile sekä santarmin selän takana että hänen nähdensä!)
- `V` — Vaihda 3. persoonan (over-the-shoulder) ja 1. persoonan kameran välillä
- `C` — Testaa peitteen vaihtoa (`KIRJAPAINON LÄHETTI` / `YLIOPISTON KANSLISTI`)
- `R` — Vaihda syyssateen (märät kiiltävät mukulakivet) ja kuivan sään välillä reaaliajassa
- `F9` — Tallenna maailmantila JSON-tiedostoon (`user://aura_save_v1.json`)
