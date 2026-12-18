# Projekti Aura | 18.12.2026 | P5.5A → P5.5B

Antigravity toteutti P5.5A-geodatapohjan ja georeferoi omistajan toimittaman Mercator 1913–1914 -asemakartan yhtenäiseksi kokonaisuudeksi GitHub-haaraan `mechanics/p5.5` (PR avoinna `main`-haaraan omistajan katselmusta varten). Lähtöversio on P5:n yhdistänyt `origin/main` commit `a734a737111c576168cdd2975dd6d6cae6e29d5d` (`c0930340acc042e1d6b8d579b0ff6ad850423474` `graphics/p5`). Kaikki P1–P5:n hyväksytyt ominaisuudet ja pääskene (`TuomiokirkkoMain.tscn`) säilyivät koskemattomina.

**Seuraava työ on P5.5B ChatGPT Astrassa.** Hae tuore `mechanics/p5.5` (tai sen yhdistävä `main`), varmista `check_p3`, `walk_p2`, `handoff_m0`, `check_p5` ja `check_p55`, ja tee P5.5B:n visuaalinen tarkistus:

1. Tarkista `tools/visual_review/GeodataStudy.tscn` (F6, kamerat `1`–`5`, näppäin **`M`** kytkee georeferoidun Mercator 1913–1914 -asemakarttatason päälle/pois): arvioi `N2000`-maastoverkon muoto, karttasovituksen visuaalinen osuvuus, ruutusaumojen tekstuurivaihe (`c_2_-3 | c_3_-3` ja 2–4 km etäisyydet) sekä 1:1-näkymäakselit Auransillalta Tuomiokirkolle, Tuomiokirkkosillalta Tuomiokirkontorille ja Vartiovuorelle.
2. Tarkista P4.5:n `AurajokiSurface` (`quay_west`, `quay_east`, `deck_span`, `1.9 / 2.9 m`) suhteessa varmennettuihin Turun ranta- ja siltamittoihin.
3. Mittaa 720p Radeon 740M -suorituskyky ja päivitä `docs/siirto/vaiheet/P5.5B.md` (tai `P5.5.md`) sekä tämä tiedosto ennen P6:tta. Älä aloita P6:ta tai muuta `EventBus.cs`-, `WorldState.cs`- tai `PlayerController.cs`-sopimuksia.

**P5.5A:n varmennettu perusta (`core_cs/Geodata/`, `expansions/zone_tuomiokirkko/geodata/`, `docs/geodata/SOURCES_1911.md`):**
- **Koordinaattisopimus:** `EPSG:3067` `double`-tarkkuus, `1:1` (1 yksikkö = 1 m), `X` itään, `Z` etelään, `N2000`-korkeus erillään kerrostasosta (`-1…2`). Vahvistettu Auransillan origo (Turku WFS `GIS:Katualueet`, 3 osaa, 1907): `E0 = 239889.012`, `N0 = 6710714.999` (epävarmuus keskeiseen kanteen `94155143` 0,935 m).
- **Kontrollipisteet (Turku WFS vs. OSM/Nominatim):** Auransilta `0,184 m`, Kaupungintalo `1,771 m`, Tuomiokirkko `3,806 m`, Tuomiokirkkosilta `5,807 m`, Kauppatori `9,735 m`, Vanha Akatemiatalo (`103371569R`, Turku WFS).
- **Georeferoitu Mercator 1913–1914 -asemakartta:** `expansions/zone_tuomiokirkko/geodata/maps/turku_mercator_1913_1914.jpg` (`2000 × 1146 px`, SHA-256 `5c09aaecefb83f971b77b861a963a654d8deb264483455635d584396c1378fb6`), QGIS-sivutiedostot `.jgw`/`.prj` ja `_georef.json` (`10` WFS-kontrollipistettä, `RMSE = 3,539 m / 1,360 px`, `max = 6,629 m`, pohjoinen `29,53°` myötäpäivään). Ladattu `HistoricalMapGeoref.cs`:ään.
- **Harva ruudutus ja lataus:** 20 harvaa `150 × 150 m` ruutua (`c_-1_-3`…`c_3_0`), 65 säilynyttä `<= 1911` rakennusta (`vtj_prt:*`), 2 siltaa, 5 vesialuetta, `10 m` saumaton `N2000`-korkeusruudukko (`0,000000 m` saumaero 31 saumalla), tiukka `3 × 3` lähilataus (`ChunkNeighborhoodLoader`) ja ruutupaikallinen `double`-vaiheinen UV.
- **Testitulokset (Linux x86_64, Godot 4.8.stable.mono, .NET 10.0.115):** `ExportRelease` ja `Debug` 0 varoitusta / 0 virhettä; `check_p3` 14/14 PASS; `walk_p2` 16/16 true; `handoff_m0` molemmat haarat 18/18 PASS; `check_p5` 21/21 PASS; `check_p55` 24/24 PASS (0 ObjectDB-vuotoa); `build_p55_turku_geodata.py --verify-only` PASS (`mercator_gcps=10`, `mercator_rmse_m=3.539`).

**Avoinna ennen P6:ta:** Mercator 1913–1914 -kartan vektoridigitointi (puretut vuoden 1911 rakennukset ja 1911 rantaviiva — toteutetaan P6:ssa), MML 2 m / 10 m DEM (vaatii API-avaimen tai omistajan tiedoston; `.asc`-tuontivalmius on `N2000ElevationTile`:ssä), Aurajoen 1911 historiallinen vedenpinta (`water_surface_n2000_m = null`, ei lukittu nollaan), Radeon 740M GPU-mittaus, P5:n käsin tehtävä pelitesti sekä Windows-vienti.

[P5.5-raportti](vaiheet/P5.5.md) · [Lähteet](../geodata/SOURCES_1911.md) · [P5](vaiheet/P5.md) · [P4.5](vaiheet/P4.5.md) · [P4](vaiheet/P4.md) · [M0](vaiheet/M0.md)
