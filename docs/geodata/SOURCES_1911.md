# Turku 1911 / P5.5 — Historialliset ja paikkatietolähteet

Tämä dokumentti kirjaa Projekti Auran P5.5-geodatapohjan varmennetut lähdeaineistot, koordinaattimuunnoksen, kontrollipisteiden mitatut virheet sekä puuttuvat historialliset aineistot (`ADR-005` ja `ADR-007`).

---

## 1. Koordinaattijärjestelmä ja muunnosyhtälöt

- **Tasokoordinaatisto:** `EPSG:3067` (ETRS89 / TM35FIN, metrit, `double`-tarkkuus).
- **Korkeusjärjestelmä:** `N2000` (`height_m` metreinä merenpinnasta), erillisenä kokonaislukuisesta rakennuksen kerrosindeksistä (`floor_level` `-1…2`).
- **Mittakaava:** `1 Godot-yksikkö = 1.0 metri`.
- **Akselit:** Paikallinen `X` itään, `Z` etelään, `Y` ylös (`N2000` metriä).
- **Vahvistettu paikallisorigo (Auransilta, avattu liikenteelle 1907):**
  - Lähde: Turun kaupunki `GIS:Katualueet` (`Kadunnimi = "Auransilta"`, kohteet `94156130`, `94156066`, `94155143`, pinta-alapainotettu keskipiste 626,02 m²:n silta-alueelta).
  - `E0 = 239889.012`, `N0 = 6710714.999`
  - Epävarmuus: keskeisen ajoratakannen `94155143` keskipiste on `(239889.097, 6710715.930)`, ero yhdistettyyn keskipisteeseen **0,935 m**.
- **Muunnokset (`GeoCoordinateContract.cs`):**
  - Maailmaan: `X = E - E0`, `Z = N0 - N`
  - Paluumuunnos: `E = E0 + X`, `N = N0 - Z`
  - Ruutuindeksointi (150 × 150 m): `chunkX = floor(X / 150.0)`, `chunkZ = floor(Z / 150.0)`
  - Ruutupaikallinen UV-vaihe (`ComputeChunkLocalUv`): `phase = PositiveMod(chunkOrigin, period) / period` lasketaan `double`-tarkkuudella ennen paikallisen `0…150 m` UV-koordinaatin lisäystä, jotta 2–4 km etäisyydellä ei synny katkaistun modulon derivaattavirheitä tai ruutusaumojen tekstuurihyppyjä.

---

## 2. Varmennetut avoimet lähteet

| Lähdetunniste | Tuottaja ja palvelu | Ajankohta | Lisenssi | Tarkkuus ja rajaus |
|---|---|---|---|---|
| `turku_wfs_katualueet` | Turun kaupunki, Kaupunkiympäristö (`turku.asiointi.fi/TeklaOGCWeb/WFS.ashx`, `GIS:Katualueet`) | Kantakartta 2026 (sillat: Auransilta 1907, Tuomiokirkkosilta 1904) | CC BY 4.0 | ~0,05–0,3 m sijaintitarkkuus |
| `turku_wfs_rakennukset` | Turun kaupunki (`GIS:Rakennukset`, `EPSG:3067`) | Nykyinen rekisteri, suodatettu `Valmistunut <= 1911` (65 säilynyttä rakennusta) | CC BY 4.0 | VTJ-PRT pysyvät tunnukset; ei sisällä vuoden 1911 jälkeen purettuja rakennuksia |
| `turku_wfs_korkeuspiste_korkeuskayra` | Turun kaupunki (`GIS:Kanta_Korkeuspiste` & `GIS:Kanta_Korkeuskayra`) | Kantakartta (`N2000`, 436 korkeuspistettä + 8 595 käyräpistettä) | CC BY 4.0 | 10 m ruudukko interpoloitu globaalilla IDW:llä (`0,000 m` saumaero); paikallinen epävarmuus `0,25–2,5 m` |
| `turku_wfs_vesikohde` | Turun kaupunki (`GIS:Kanta_Vesikohde_alueet`) | Nykyinen vesialuerajaus | CC BY 4.0 | Nykyinen uoma; 1911 rantatäyttöjen oikaisu avoinna |
| `osm_nominatim` | OpenStreetMap / Nominatim | 2026-12-18 | ODbL 1.0 | Riippumaton `WGS84 -> EPSG:3067` vertailu kontrollipisteille |
| `mercator_1913_1914_asemakartta` | *Mercators Handels- och Industri-Kalender* (omistajan toimittama skannaus, [turku_mercator_1913_1914.jpg](file:///home/antigravity/PharmacaFennica/Turku-peli/expansions/zone_tuomiokirkko/geodata/maps/turku_mercator_1913_1914.jpg)) | 1913–1914 | Public domain | `2000 × 1146 px` JPEG, SHA-256 `5c09aaecefb83f971b77b861a963a654d8deb264483455635d584396c1378fb6`, QGIS-yhteensopivat `.jgw` + `.prj` + `_georef.json` |

---

## 3. Riippumattomien kontrollipisteiden ristitarkistus

Vertailu Turun kaupungin WFS-aineiston (`EPSG:3067`) ja riippumattoman OpenStreetMap/Nominatim-haun (`WGS84` muunnettuna 4. asteen Krügerin TM35FIN-kaavalla) välillä:

| Kohde | Päälähde (`EPSG:3067`) | Paikallinen `(X, Z)` | Ruutu | Vertailupiste (`OSM`) | Ero (m) | Huomio |
|---|---|---|---|---|---|---|
| Auransilta (origo, 1907) | `239889.012, 6710714.999` | `(0.000, 0.000)` | `c_0_0` | `way/526219736` (`239888.835, 6710714.950`) | **0,184 m** | Käytetty origo |
| Turun kaupungintalo (1811) | `239828.938, 6710746.835` (`1032958849`) | `(-60.074, -31.836)` | `c_-1_-1` | `way/22495091` (`239830.352, 6710745.769`) | **1,771 m** | Negatiivinen ruutu |
| Turun tuomiokirkko (1300) | `240395.502, 6711111.641` (`103371570S`) | `(506.490, -396.642)` | `c_3_-3` | `way/437169589` (`240398.352, 6711114.164`) | **3,806 m** | Pinta-alapainopiste vs. bounding box |
| Tuomiokirkkosilta (1904) | `240205.159, 6711100.977` | `(316.147, -385.978)` | `c_2_-3` | `way/529165089` (`240201.863, 6711105.758`) | **5,807 m** | Koko silta-alue vs. ajoradan keskilinja |
| Turun kauppatori | `239759.591, 6711070.630` | `(-129.421, -355.631)` | `c_-1_-3` | `way/621404185` (`239755.263, 6711079.350`) | **9,735 m** | ~180 × 178 m toriaukio |
| Vanha Akatemiatalo (1816) | `240457.000, 6711034.613` (`103371569R`) | `(567.988, -319.614)` | `c_3_-3` | *Ei suoraa Nominatim-osumaa* | *—* | Varmistettu osoite Hämeenkatu 11 (`VTJ-PRT 103371569R`) |

---

## 4. Mercator 1913–1914 -asemakartan georeferointi (`EPSG:3067`)

Omistajan toimittama historiallinen asemakartta *Plankarta öfver Åbo Stad / Turun kaupungin asemakartta* (`1913–1914`) on georeferoitu `EPSG:3067`-koordinaatistoon 2D-affiinimuunnoksella (`turku_mercator_1913_1914.jgw`, `.prj` ja `_georef.json`, skeema [historical_map_georef.schema.json](file:///home/antigravity/PharmacaFennica/Turku-peli/schemas/historical_map_georef.schema.json)) kymmenen Turun WFS-kontrollipisteen avulla (`0`-pohjainen pikselikeskuksen konventio `px ∈ 0..1999`, `py ∈ 0..1145`):

- **Pikselimittakaava:** `sx = 2.6015 m/px`, `sy = 2.5719 m/px` (karttaan painettu mittakaavajana `~2.609 m/px`).
- **Pohjoisen suunta:** `29.53°` myötäpäivään kuvan yläreunasta (vastaa kartan omaa pohjoisnuolta).
- **Sovitustarkkuus:** `RMSE = 3.539 m` (`1.360 px`), suurin virhe `6.629 m` (Kauppatori).
- **Kattavuus (kulmapisteet, paikallinen `(X, Z)`):** vasen ylä `(-3810.895, 228.680)`, oikea ylä `(696.388, -2365.176)`, vasen ala `(-2348.499, 2784.779)`, oikea ala `(2158.785, 190.923)`.

| Kohde | Karttaselite | Lähde (`EPSG:3067`) | Mitattu `(E, N)` | Pikseli `(px, py)` | Residuaali `dE / dN` (m) | Virhe (m) |
|---|---|---|---|---|---|---|
| Auransilta (1907) | — | `turku_wfs_katualueet:94156130,94156066,94155143` | `239889.012, 6710714.999` | `(1315.5, 661.5)` | `+0.123 / +1.549` | **1.554 m** |
| Tuomiokirkkosilta (1904) | — | `turku_wfs_katualueet` | `240205.159, 6711100.977` | `(1494.5, 592.5)` | `-0.548 / +1.873` | **1.951 m** |
| Turun kauppatori (Aleksanterintori) | — | `turku_wfs_katualueet` | `239759.591, 6711070.630` | `(1337.5, 518.0)` | `-4.130 / -5.186` | **6.629 m** |
| Turun kaupungintalo (1811) | `35` | `turku_wfs_rakennukset:1032958849` | `239828.938, 6710746.835` | `(1300.0, 638.0)` | `-4.767 / +2.062` | **5.193 m** |
| Turun tuomiokirkko (1300) | `48 (sv) / 46 (fi)` | `turku_wfs_rakennukset:103371570S` | `240395.502, 6711111.641` | `(1562.0, 627.0)` | `+5.370 / +1.778` | **5.656 m** |
| Vanha Akatemiatalo (1816) | `49` | `turku_wfs_rakennukset:103371569R` | `240457.000, 6711034.613` | `(1565.5, 665.5)` | `+0.936 / -2.600` | **2.764 m** |
| Vartiovuoren tähtitorni (1819) | `59` | `turku_wfs_rakennukset:103446958M` | `240270.003, 6710711.089` | `(1441.5, 737.5)` | `+0.300 / -0.709` | **0.770 m** |
| Turun taidemuseo (1904) | `3` | `turku_wfs_rakennukset:103321634X` | `239497.648, 6711361.077` | `(1308.0, 368.0)` | `-0.283 / +0.949` | **0.990 m** |
| Mikaelinkirkko (1905) | `6` | `turku_wfs_rakennukset:103371568P` | `238692.860, 6710819.720` | `(937.0, 395.0)` | `+2.470 / +0.630` | **2.549 m** |
| Turun linna (1280) | `45` | `turku_wfs_rakennukset:103371526B` | `237533.357, 6709408.971` | `(280.0, 645.5)` | `+0.529 / -0.345` | **0.632 m** |

---

## 5. Puuttuvat aineistot ja tietoiset rajoitukset

1. **Mercatorin 1913–1914 kartan vektoridigitointi (P6):**
   - **Tila:** Georeferoitu referenssirasteri on nyt mukana P5.5A:ssa (`GeodataStudy.tscn`-näppäin `M` sekä QGIS-yhteensopivat `.jgw`/`.prj`-sivutiedostot).
   - **Vaikutus:** Nykyinen korridoridata sisältää 65 rakennusta, jotka ovat säilyneet vuoden 1911 tai sitä aiemmalta ajalta. Vuoden 1911 jälkeen purettujen puutalojen ja vuoden 1911 rantaviivan vektoridigitointi siirtyy suunnitelman mukaisesti **P6-korttelivaiheeseen**.
2. **Maanmittauslaitoksen Korkeusmalli 2 m / 10 m (`GeoTIFF` / `ASCII Grid`):**
   - **Tila:** MML:n WCS/WMTS-rajapinta palautti `HTTP 401` (vaatii käyttäjäkohtaisen API-avaimen).
   - **Vaikutus ja valmis liitäntä:** Maasto käyttää nyt Turun kantakartan N2000-pisteitä ja -käyriä (`10 m` ruudukko). Kun MML:n 2 m tai 10 m `.asc`-tiedosto toimitetaan, [`N2000ElevationTile.LoadFromEsriAsciiGrid`](file:///home/antigravity/PharmacaFennica/Turku-peli/core_cs/Geodata/N2000ElevationTile.cs) tuo sen suoraan saman `150 × 150 m` ruudukkosopimuksen mukaisesti.
3. **Aurajoen vedenpinta (`water_surface_n2000_m`):**
   - **Tila:** Jätetty tietoisesti arvoon `null` (`turku_geodata_contract.json`), jotta vedenpintaa ei lukita automaattisesti arvoon `0.0 m`. Viitteellinen vertailupinta P5.5-tutkielmassa on `0.35 m`, mutta Itämeren vuorovesi/vedenkorkeusvaihtelu (~−0,5…+1,0 m) ja ~0,5 m maankohoaminen vuoden 1911 jälkeen pidetään erillisenä hydrografisena parametrina.
   - **Huomio P5.5B / P4.5:** P4.5:n `AurajokiSurface` käyttää `aurajoki_surface.gdshader`-varjostimen paikallisia vakioita (`quay_west`, `quay_east`, `deck_span`, `1.9` / `2.9 m`), jotka tarkistetaan P5.5B:ssä visuaalisen sovituksen yhteydessä.
4. **Rakennuskorkeudet:** `estimated_roof_height_m` on arvioitu `Kerrosluku`-tiedosta (`max(4.0, floors * 3.5)`, Tuomiokirkolla massapaikkamerkki `24.0 m`). Todelliset harjakorkeudet tarkentuvat P6:ssa.
