# CONTEXT_ANCHOR — PROJEKTI AURA (GODOT 4.8 + .NET 10)
*Liitä tämä tiedosto JOKAISEN uuden GPT-6.3 Astra (Keskitaso) -keskustelun alkuun.*

## 1. GODOT 4.8 (.NET 10) -SÄÄNNÖT (KRIITTINEN — TIETOKATKAISU 5/2026)
- Projekti käyttää Godot 4.8.0 (.NET) + `<TargetFramework>net10.0</TargetFramework>`. ÄLÄ generoi `.NET 8` -asetuksia.
- Node3D:ssä ei ole `_EnterWorld()` / `_ExitWorld()` -metodeja → käytä `_Notification()` + `NotificationEnterWorld`.
- GDScriptissä luokka ei saa periä omaa sisäluokkaansa, eikä `"""`-merkkijonoja käytetä kommentteina (käytä `#`).
- Kaikki Godot C# -luokat ovat `public partial class`.

## 2. SKARVEN-TYYLIMÄÄRITELMÄ (LUKITTU)
- Kaikki 3D-materiaalit käyttävät shaderia `res://shaders/texel_snapped_pbr.gdshader`.
- EI normal-karttoja. Vain `albedo_tex` + `roughness_tex` (+ tarvittaessa `emission_tex`).
- Tekselitiheys: 48 px/m (rakennukset/mukulakivet), 64 px/m (hahmot/rekvisiitta). Suodatus: `filter_nearest`, ei mipmappeja.
- Ei TAA:ta (käytössä MSAA 4x), Hard Shadows (`soft_shadow_filter_quality = 0`), AgX tonemapping, Volumetric Fog.

## 3. NYKYINEN PROJEKTITILA
- Alue: `expansions/zone_tuomiokirkko/` (Turun tuomiokirkko, Tuomiokirkontori, Vanha Akatemiatalo, Tuomiokirkkopuisto, Aurajoki & Tuomiokirkkosilta, vuosi 1911).
- Toimivat järjestelmät: `EventBus.cs`, `WorldState.cs`, `ExpansionLoader.cs`, `PlayerController.cs`, `HudController.cs`, `ContactNpc.cs`, `PatrolGuard.cs`, `SuspicionSensorComponent.cs`, `TuomiokirkkoBlockBuilder.cs`.

## 4. Jatkoankkuri 17.12.2026

**Lähtötila.** A+B on yhdistetty. HorseCartAmbient, TuomiokirkkoAudioAmbience ja AuraLightPreview luodaan rakentajassa kerran. L vaihtaa oletuksena käynnistyvän B-valokokeilun ja alkuperäisen A:n välillä. Älä lisää instansseja uudelleen. Pääkohtaus on TuomiokirkkoMain.tscn. Pidä EventBus.cs, WorldState.cs ja PlayerController.cs ennallaan. Käsittele Aura1911_Astra.md alkuperäisenä suunnitelmana, jota ADR-004–008 täydentävät.

**Työjärjestys.** Ohita D. P0-vertailu on erillinen tools/visual_review/review.gd. Käynnistysohje on saman kansion README.md:ssä. Seuraava keskustelu toteuttaa vain P1:n olkapääkameran erilliseen HandoverStudy-kohtaukseen. Älä muuta vapaata pelikameraa. Jatka uusissa keskusteluissa P2 shader → P3 kiveys → P4 pilvinen syyspäivä → P5 kolme hahmoa → P5.5 oikea Turku-data → P6 korttelit → P7 luovutus → P8 liikenne ja väkijoukko → P9 HUD ja minikartta → P10 Kauppatori .pck.

**Kuvallinen lukitus.** Päivänvalo on kylmänharmaa, pilvitaivas vaalea ja lähilyhdyt lämpimiä. Säilytä syvä musta kosketusvarjoissa ja erottele tummien vaatteiden muodot. 48 px/m ympäristölle, 64 px/m hahmoille ja lähiesineille. Tarkista nykyiset 32 px/m poikkeukset P2:ssa. Muutos hyväksytään saman näkymän ja märkyyden kuvaparilla sekä ruutuajoilla.

**P5.5 • Kopioitava työprompti P5:n hyväksynnän jälkeen**

> Lue ADR-007 ja käyttäjän toimittama historiallinen Turku-aineisto. Tee ensin aineistoluettelo, valitse dokumentoitu koordinaattimuunnos ja vertaa vähintään kolmea toisistaan erillistä tunnettua pistettä. Raportoi virheet metreinä ja epävarmuudet. Jos aineisto tai koordinaattiviite puuttuu, yksilöi puute ennen sijaintien vaihtoa. Toteuta palautettava aluekohtainen tuonti mittakaavassa 1:1, 150 × 150 m ruudut, pysyvät tunnukset ja yhteinen maailma–kartta-muunnos. Testaa negatiiviset koordinaatit, rajat, naapuriruutujen saumat, päällekkäisyydet ja mittakaava. Säilytä P0:n vanhat kamerat vertailua varten, lisää uudet samojen maamerkkien suhteen ja versioi vertailu. Jätä käyttöliittymän viimeistely P9:ään.

**Luovutus.** Kerro seuraavalle keskustelulle toteutettu vaihe, muuttuneet tiedostot, vertailukuvat, ruutuajat, avoimet virheet ja seuraava yksittäinen tehtävä. Mittaa koko pelin teho erikseen ennen geodatasiirtymää.

## 5. P1 • Uusin tilanne 17.12.2026

P1 on tehty erillisenä tools/visual_review/HandoverStudy.tscn-kohtauksena. Testaa F6 ja 1/2/3. Valinta on 50°. Pääpelissä F5 käyttää edelleen vapaata kameraa. Kävely ja juoksu on mitattu 1,8 ja 4,6 m/s. Ajankulun myöhempi tavoite on 3–4× ja keskusteluissa sekä hiiviskelyssä 1×. Seuraava vaihe on vain P2. Älä korvaa P0-vertailua. Vuosien 1916–1918 tarina on ehdotus. Vuosi 1911 on edelleen testivuosi.

ADR-005:n täydennys lukitsee 1:1-mittakaavan, EPSG:3067-origon Auransillan keskipisteeseen ja harvan 150 m ruudukon kantakaupungista länteen ja lounaaseen Ruissaloon, Hirvensaloon ja Airistolle. P5.5 toteuttaa vain koordinaattisopimuksen ja 3 × 3 latauksen. Syötä 1913–1914 kartan rinnalla MML:n 2 m tai 10 m DEM, N2000 height_m. Vanha Z on rakennuksen kerros. Pidä maailmaprojektion UV ruutupaikallisena yhteisellä vaiheella. Testaa 2–4 km etäisyydellä. Yli 225 m HLOD-siluetit ilman napsautusta ja dynaamisia varjoja kuuluvat myöhempään toteutukseen. Ei karttakoodia ennen P5.5:tä.

## 6. P2 • Uusin tilanne

P1:n kamera ja nopeudet hyväksytty. P2:ssa tehtiin kirkon portaiden kulkupinta, sillan itäpään kiviliuska, santarmin pään paikallinen UV, materiaalikohtaiset siirtymärajat ja erillinen testipiha. Katso tools/visual_review/P2.md. Seuraava vaihe on P3 eli märän kiveyksen kartat ja materiaalikoe. Säilytä myös P0:n vertailu ja walk_p2.gd. Älä aloita geodatatyötä ennen P5.5:tä.

## P2.1 – Kiveyksen vakaus
Kiveyksen kahdessa kartassa sallitaan mipmapit. Säilytä lähellä nearest ja valon alkuperäinen tekselilukitus. Katso tools/visual_review/P21.md. P3:n märkämateriaalia ei ole vielä muutettu.

## 7. P3 – graniittikiveys
ADR-006:n lisäosatäydennys on hyväksytty. P3 käyttää 192×192 karttoja, 48 px/m, 4 m toistoa ja P2.1:n suodatusta. Katso docs/P3.md ja docs/ADDON_REGISTRY.md. F7 näyttää debug-ruudukon ja santarmin havaintosektorin. Ulkoisten työkalujen hyväksyntä on kesken. P4 ei ole alkanut.
