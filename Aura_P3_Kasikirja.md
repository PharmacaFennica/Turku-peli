# PROJEKTI AURA
## Ohjelmoinnin siirto Antigravityyn ja grafiikan paluu Astraan
18.12.2026 • P3 • Godot 4.8 .NET / Windows

Aloita nyt rajatulla M0-testillä. Anna ensimmäinen toiminnallinen muutos vasta, kun sama P3 kääntyy molemmissa ympäristöissä ja luovutuksen molemmat haarat on todennettu. Pidä yksi hyväksytty lähdeversio. Ensimmäinen visuaalinen paluu on P4.

Tämä on siirtohetken käsikirja. Uudempi projektikohtainen docs/siirto/NYT.md ja viimeisin hyväksytty muutos menevät tämän tilannekuvan edelle. Polut ovat suhteessa projektin juureen. Kopioitavat promptit ovat lopussa.

1. Aloitustilanne ja lähdeversio
2. Pelisisältö, historia, rajapinnat ja tiekartta
3. Työnkulku, Git, hyväksyntä ja testikomennot
4. Vaiheraportin pohja
5. Ensimmäinen toimeksianto, katselmointi ja paluupromptit

---

# Aloita tästä | 18.12.2026 | P3 → M0

**Tila** P3:n siirtokopio, omistajan pelitesti avoin. Pelikoodia ei ole muutettu siirtoa varten. Ei käynnissä olevaa ohjelmointitehtävää ennen käyttäjän aloitusviestiä.

**Lähtö** Aura_P3.zip, 145 tiedostoa. SHA-256 9863C11AEC289D1077844506E5B0D4B43C812F712EE38AFCA6D1D8DA97282E2E. Tämä on alkuperäisen ZIPin tunniste. Siirtopaketilla on oma tarkiste. Työtilassa ei ollut valmista Git-historiaa. Ensimmäinen tunniste-ehdotus on aura/p3-handoff-01.

**Seuraava kirjoittaja** Antigravity, yksi toteuttaja kerrallaan. Ensimmäinen tehtävä M0 tarkistaa nykytilan ja lisää testit luovutuksen haaroille erillisiin testitiedostoihin. Tarkka prompti PROMPTIT.md. Ensimmäinen paluu Astraan M0:n jälkeen P4:ään. P4 ei ole alkanut. M0 ja M1 ovat työnjakoehdotuksia eivätkä muuta ADR-järjestystä.

**Lukittu** P1-liike ja kuvakulmat, portaiden ja sillan läpäisy, P2.1-suodatus, P3:n kolmen kartan sopimus, 1:1 ja geodatan ajoitus P5.5:een. Ei Sky3D:tä, Phantom Cameraa tai geodata-ajoa M0:ssa. Säilytä P3 vertailua varten. Varmista ennen jatkoa docs/siirto/P3/perf.json ja P3/w065_hud.png.

**Avoin** Omistajan arvio kiillosta ja lähikohinasta. P3-työkalujen lataus, todellinen vientikoe, tekstikoodauksen ja lähdeaineistojen tarkistus. Tallennuksen lataus, poistumisalueet ja näkyvät asut puuttuvat. Kampanjavuosia ei lukittu.

**Viimeisin raportti** vaiheet/P3.md. Päivitä tämä tiedosto jokaisessa vaihdossa. Kirjaa päivä, lähtöcommit, omistaja, toteutettu muutos, tulokset, avoimet riskit, sallitut polut ja täsmälleen yksi seuraava tehtävä. Lopullisen commitin tunniste tulee luovutusviestiin ja ZIPin nimeen.


---

# Projekti Aura | mitä peli sisältää ja miksi | P3, 18.12.2026

## 1. Mitä pelaajan pitäisi kokea

Historiallinen Turku ja saaristo, sosiaalinen hiiviskely, vakoilu ja kaksoiselämä. Pelaaja liikkuu työroolinsa turvin, valitsee reitin, ottaa riskin ja elää seurausten kanssa. Kaupunki on pelaajan tuntema kotipaikka. Pelaaja voi nähdä saman myyjän, kirjapainon ja rantareitin vuosia myöhemmin muuttuneissa oloissa.

Ensimmäinen pelattava tilanne on syksyinen Tuomiokirkontori vuonna 1911 klo 16.42. Kirjapainon lähetti toimittaa oikovedoksen kojun yhteyshenkilölle. Santarmin katse luovutushetkellä vaikuttaa tehtävän suuntaan ja viranomaisten kiinnostukseen. Pilotilla testataan, ymmärtääkö pelaaja, mitä tapahtui ja miten välttää havaituksi tuleminen seuraavalla kerralla.

Laaja alkuperäinen aikajana oli 1899–1917. Myöhemmin ehdotettiin 1911-prologia ja pääkampanjaa 1916–1918. Historiallista aikaväliä ei ole lopullisesti päätetty. Säilytä pilotin vuosi sekä moduulin tunniste. Kuvien 1908, asemakartan 1913–1914 ja konseptien eri vuosiluvut ovat lähde- tai kuvausajankohtia.

Tavoitteena on pitkällä aikavälillä kaupungin ja saariston saumaton tutkiminen. Suunnitelmissa ovat laillinen arki, työ, asunto, alibit, pukeutuminen, kielitaito, fyysinen kantaminen, erilaiset liikkumistavat, paikalliset todistajat, tutkinta, piilevä Ohranan kansio, NPC-muisti, huhut ja vastarintasolun luottamus. Tuloksena voisi olla esimerkiksi vuoden 1911 kauppias, joka suojaa pelaajaa 1917 aikaisemman avun vuoksi. Nämä ovat suunnittelua. P3 ei vielä simuloi niitä.

## 2. Miten tähän päädyttiin

| Etappi | Ratkaisu ja peruste |
| --- | --- |
| A | Ensimmäinen tunnistettava kirkko ja Vanha Akatemiatalo korvasivat rakennuslaatikoita. Low-poly-siluetti ja materiaalit tekevät aikakaudesta luettavan pienellä GPU:lla. |
| B | Ympäristö sai hevoskärryn, lyhdyn, jokiveden, tuulen ja tasatuntikellon. HUD, santarmi ja luovutus muodostavat teknisen pilotin. A+B-varmuuskopio nimettiin v0.2_tuomiokirkko_ABC_working. |
| C | Visuaalinen diagnoosi. Liian sininen hämärä, laatikkohahmot, tasainen kiilto ja arviokoordinaatit. Yksi suuri D-muutos hylättiin, jotta vikojen aiheuttaja voidaan jäljittää. |
| P0 | Jäädytetyt kuvakulmat, märkyydet ja 8 sekunnin liikerata. Sama vertailu ennen ja jälkeen. Pilottiin jäi L-vertailu. |
| P1 | HandoverStudy-rajaukset ja liike. Käyttäjä hyväksyi kuvakulmat ja hitaamman kävelyn. Testikameran arvot eivät ole automaattisesti pelin FOV. |
| P2 | Tekselikohtainen valon ja normaalin laskenta, tiheyskohtainen siirtymäraja. Kirkon neljän näkyvän portaan alla kalteva törmäyspinta. Sillan itäpäässä 35 cm nousu 1,4 metrillä. Käyttäjän mukaan kulku toimii. Ratkaisu on paikallinen. |
| P2.1 | Videoiden kiveyksessä näkyi etäisyyden moiré-kuvio. Värin ja karheuden näytteistys vaihtuu hallitusti suodatettuun. Aiemmassa 30 ruudun otoksessa kaukoalueen luminanssiero pieneni noin 52 %. Erityistä 2×2-virhettä ei osoitettu. |
| P3 | Uusi graniitti ja erillinen veden kertymismaski. F7-diagnostiikka, testit ja lisäosien hallinta. Käyttäjän visuaalinen arvio vielä auki. |

## 3. Käynnistys ja ohjaimet

Windows, Godot 4.8 .NET, Godot.NET.Sdk/4.8.0, kohde net10.0, Forward+, Vulkan, 1280 × 720, MSAA 4×, TAA pois. Ratkaisu ProjektAura.sln ja projekti ProjektAura.csproj. Avaa project.godot .NET-editorissa, odota tuonti ja käännä C#. F5 käynnistää pelin. F6 ajaa editorissa valitun skenen.

| Syöte | Pelissä |
| --- | --- |
| WASD tai nuolet, hiiri | Liike ja katselu. Shift juoksuun, välilyönti hyppyyn. Esc vaihtaa hiiren kaappauksen. |
| V | Ensimmäinen tai kolmas persoona. Pelaajan ulkoinen malli piiloutuu ensimmäisessä. |
| E | Luovuta kerran kojun lähellä, kun kehote näkyy. |
| C | Lähetti (working) tai yliopiston kanslisti (bourgeois). Teksti ja sosiaalinen luokka vaihtuvat. Asun malli ei vielä vaihdu. |
| R | Alku 0,65. Seuraavat arvot 0,08 ja 0,85. Vaikuttaa globaaliin world_wetness-arvoon. Ei vielä sääsimulaatiota. |
| L | Vaihtaa käynnistyksessä valitun B-valon ja alkuperäisen A-valon välillä. |
| F7 | Kehityskäännöksessä 4 × 4 m mittaruudukko metrin välein, santarmin sektori ja näköyhteysjana. |
| F9 | Kirjoittaa user://aura_save_v1.json. Ei latausta. Älä korvaa käyttäjän tallennusta testissä. |

Erillinen tools/visual_review/HandoverStudy.tscn käyttää näppäimiä 1/2/3 (46°, 50°, 55°). TexelYard.tscn käyttää välilyöntiä valon pysäyttämiseen, 0–4 diagnostiikkaan, T tiheyteen, B P1-vertailuun, L/N napsautukseen, S varjoihin ja F7 mittaruudukkoon. Testipiha käyttää vanhaa vertailukiveä. P3:n graniitti arvioidaan pääskenessä ja compare_p3.gd-ajolla.

## 4. Pelikoodi ja tietovirta

`project.godot` lataa järjestyksessä `core_cs/Autoloads/EventBus.cs`, `WorldState.cs` ja `ExpansionLoader.cs`. Pääskene on `expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn`. Pidä solmut WorldEnvironment, AutumnSun1642, TuomiokirkkoBlockBuilder, Player ja Hud nimineen. Useat polut ja testit riippuvat niistä. Alueen C#-skriptit löytyvät saman moduulin scripts-kansiosta.

**Pelaaja.** core_cs/Player/PlayerController.cs rakentaa mallin ja kameran. Luokan oletukset 3,6 ja 6,2 m/s ylikirjoitetaan tscn:ssä arvoilla 1,8 ja 4,6 m/s. Spawn (−6,5, 0,1, −1,5), kamera 62°, jousivarsi 2,65 m ja kolmannen persoonan siirto (0,42, 1,62, 0). Syöte luetaan suurelta osin Key-arvoista. Älä vaihda InputMapiin sivumuutoksena.

**Tila.** WorldState käynnistyy 1911 klo 16.42. 8 tosisekuntia vastaa peliminuuttia eli 7,5×. Tunti kiertää 24 tunnin kohdalla. Päivää, kuukautta, EpochDayta tai kahta kalenteria ei vielä ylläpidetä. Ehdotettu myöhempi 3–4× ja dialogien/hiiviskelyn 1× vaativat erillisen päätöksen. SaveVersion=1 tallentaa ajan, alueen, tavoitteen, peitteen, luokan, epäilyksen, kansion, luovutuslipun, märkyyden ja ryhmäsuhteet. Pelaajan sijainti, pysyvä todistehistoria ja palautus eivät sisälly. F9-ilmoitus ei varmista kirjoituksen onnistumista.

**Vartija.** PatrolGuard.cs liikkuu nopeudella 1,65 m/s neljän XZ-pisteen (6,−10), (6,12), (−6,12), (−6,−10) välillä. core_cs/Components/SuspicionSensorComponent.cs tarkistaa anturin todellisen kantaman 20 m, puolikulman 50° ja fysiikkasäteen silmistä +1,65 m kohteeseen +1,25 m. F7:n keltainen kaari on vaakaleikkaus. Punainen/vihreä jana kertoo anturin tuloksen. Sektori ei mukaudu seiniin.

Jatkuva havainto vaatii näkyvyyden ja etäisyyden alle 10,5 m. Lisäys sekunnissa on 48 × peitekerroin × (1,35 jos alle 4,5 m, muuten 0,45). Pelaaja vähentää 6,5/s kun epäilyttävän toiminnan lippu on epätosi, myös havaintojen aikana. Epäilys rajataan 0–600. Peitekerroin alkaa yhdestä. Luokkavirhe +0,35, näkyvä veri +1,5, epäilyttävä teko +2,2. Vartija odottaa nyt kaikkialla working-luokkaa. Verelle ja epäilyttävän teon lipulle ei ole täyttä pelisilmukkaa. DisguiseComponentin paikallinen märkyys ei automaattisesti seuraa globaalia tilaa.

**Luovutus.** ContactNpc.cs käyttää pelaaja- ja vartijaryhmien ensimmäisiä jäseniä. Etäisyys enintään 3,4 m ja ProofDelivered=false aktivoi kehotteen. E asettaa lipun todeksi ja piilottaa kehotteen. Ratkaiseva tarkistus on guard.IsSeeingPlayer, ilman jatkuvan epäilyksen 10,5 m lisärajaa.

| Haara | Vaikutus nyt |
| --- | --- |
| Santarmi näkee | +320 katuepäilystä, +25 Ohranan kiinnostusta, linkedToCivilian=true tapahtumassa, EvidenceCreated tunnisteella ev_tuomiokirkko_handoff ja tyypillä witnessed_handoff. Tavoite PAKENE TUOMIOKIRKKOSILLAN YLI. |
| Ei näe | Ei kyseisiä lisäyksiä tai todistesignaalia. Tavoite PALAA AURAJOEN RANTAAN. |

Ohrana alkaa arvosta 12 ja rajataan 0–100. Linkki henkilöllisyyteen välittyy signaalissa. Sille ei ole omaa pysyvää kenttää. Tavoitteet ovat tekstejä. Maaliintuloa, palkkiota, takaa-ajoa, pidätystä tai todisteiden arkistoa ei ole toteutettu. Uusi koe tarvitsee puhtaan WorldStaten. Pelkkä alueen uudelleenlataus voi jättää autoload-tilan voimaan.

**Ryhmittymät.** FactionStandings-alkuarvot ovat aktivistit +25, kagaali +15, tyovaenliike +20, paikallispoliisi 0, ohrana −40, alamaailma +5. Nämä ovat tallennettavia numeroita, eivät vielä dynaamisia suhteita.

**HUD.** ui/HudController.cs näyttää alueen, kellon, tehtävän, peitteen, E-kehotteen, neljän sekunnin ilmoitukset ja kuusi epäilyslohkoa. Staattinen minimap_tuomiokirkko.png ja pelaajan sekä vartijan pisteet käyttävät paikallista noin −60…+60 m XZ-sovitusta ja reunarajausta. Kartta ei vielä vastaa 1:1-geografiaa.

### EventBus-rajapinta

| Signaali | Parametrit oikeassa järjestyksessä |
| --- | --- |
| WorldTimeTick | int year, int hour, int minute |
| WetnessChanged | float newWetness |
| PlayerDisguiseChanged | string coverTitle, string socialClass, float wetness |
| SuspicionChanged | float currentSuspicion, float maxSuspicion |
| EvidenceCreated | string evidenceId, string evidenceType, Vector3 location |
| OhranaDossierUpdated | float dossierHeat, bool linkedToCivilian |
| InteractPromptChanged | bool visible, string label, Vector3 worldPosition |
| ObjectiveUpdated | string objectiveTitle, string coverTitle |
| ToastNotification | string message |

Älä päättele tilaa suomenkielisestä HUD-tekstistä. Käytä tunnisteita ja tilakenttiä. Suosi WorldStaten nykyisiä muutosmetodeja ja EventBus-ilmoituksia. Pura tilaukset poistuttaessa. Koodissa on myös suoria kutsuja ja ryhmähakuja. Älä oleta kaiken jo kulkevan tapahtumaväylän kautta.

## 5. Ympäristö ja graafinen sopimus

TuomiokirkkoBlockBuilder.cs lisää suuren osan maailmasta vasta _Ready-vaiheessa. Editori voi näyttää tyhjemmältä kuin käynnistetty peli. TuomiokirkontoriPlaza, CathedralLandmark, OldAcademyBlock, PiispankatuFacadeBlock, ParkAndAurajoki, GasLamps1911 ja MarketStallInteractable ovat erillisiä osia. Katedraalin goottilaiset ikkunat, tukirakenteet, pääsisäänkäynti, torni, kupariosat ja teksturoitu kellotaulu sekä akatemiatalon klassistinen julkisivu ovat low-poly-tulkintoja. Kellotaulun tekstuuri ei todista dynaamista ajan synkronointia. Kirkko (26,1,0), akatemiatalo (22,0,34) ja koju (−2,5,0,−5,2) ovat prototyyppisijoituksia. PressContactNpc on kojun lapsi.

Hevoskärry HorseCartAmbient.cs kulkee paikallista silmukkaa sillan kautta, tavoitenopeus 2,4 m/s, pysähtyy pelaajan eteen, jatkaa ja seuraa sillan luiskaa. Mukana lyhty ja liikeanimaatiot. Ei liikenneverkkoa. TuomiokirkkoAudioAmbience.cs käyttää kolmea AudioStreamPlayer3D-lähdettä, joelle ja tuulelle silmukat, kello tasatunnilla kerran WorldTimeTickistä. Äänet voidaan korvata stream-resursseilla, oletuksena synteesi. GasLampFlicker.cs elävöittää valoja. Kuudesta katuvalosta neljä ensimmäistä varjostavat, myös kojun valo varjostaa, kärryn lyhty ei. Kaikki kirkkaus varjossa ei ole valovuotoa. Tarkista sama valonlähde ennen bias-muutosta.

Tavoitekuvien tärkeät piirteet ovat terävä HD-siluetti, havaittavat pinta-alan tekseliruudut, kosteat kivet, kylmä vaalea pilvitaivas ja paikallinen lämmin valo. Hahmo ja luovutettava paperi erottuvat etualalla. Tavoitekuvat eivät ole mittakarttoja. Kauppatorin kuva ei muuta Tuomiokirkontoria Kauppatoriksi. Kuvat kansiossa P3 ovat oikeita pelikaappauksia. Alkuperäisiä keskustelun konseptikuvia, videoita ja historiallista lähdeaineistoa ei ole tässä siirtopaketissa.

- shaders/texel_snapped_pbr.gdshader käyttää LIGHT_VERTEX- ja NORMAL-napsautusta. 48 px/m ympäristölle, tavoite 64 px/m hahmoille ja lähiesineille. Nykyisiä 32 px/m poikkeuksia on. Materiaalikohtainen max_snap_offset=0 valitsee 32/48/64 tiheyksillä 0,026/0,018/0,014 m. Ei TAA:ta eikä normal-karttoja.
- P3 granite_a on käytössä, granite_b vertailussa. Kummallakin albedo sRGB, roughness ja wetness lineaarisina, 192 × 192 px, 4 m toisto. tools/Granite.gd siemenet 1911 ja 1917. Älä aja generaattoria käsin viimeisteltyjen PNG-tiedostojen päälle. Lue docs/P3.md.
- Lähinäytteenä nearest. Vain kiveyksellä P2.1:n mipmap-poikkeus ja anisotrooppiset gradientit 0,85–1,65 tekseliä per näyttöpikseli. Veden, villan, puun ja lasin vanha kaava säilyy. P3:n graniittia käyttää myös osa rakenteista. R muuttaa globaalia world_wetness-arvoa.
- AuraLightPreview.cs käynnistää väliaikaisen B-profiilin. Aurinko energia 1,05, normal bias 0,65, ympäristövalo 0,32 ja glow 0,22. Alkuperäinen A on palautettavissa L:llä. P4:n tehtävä on tehdä tästä hallittu valaistusratkaisu. Älä aja kahta samanaikaisesti ympäristöä muuttavaa ohjainta.

## 6. Laajennukset, kartta ja etenemisjärjestys

ExpansionLoader etsii .pck-paketteja user://expansions- ja res://expansions-poluilta ja kutsuu LoadResourcePack(replaceFiles:false). Vain sisäinen Tuomiokirkon manifesti rekisteröidään nyt eksplisiittisesti. manifest.json sisältää zone_tuomiokirkko_1911, obj_deliver_proof_1911 ja npc_press_contact_tuomiokirkko. schemas sisältää expansion_manifest-, evidence_item- ja npc_profile-kuvaukset. Täydellistä automaattista manifestitulkintaa, validointia tai erillistä C#-moduulilatausta ei ole osoitettu. P10 vaatii oikean vientikokeen.

ADR-001–003 koskevat visuaalista sopimusta, aluetta ja moduulirajaa. ADR-004 on palautuspiste. ADR-005 kattaa kuvatavoitteen ja myöhemmän karttatäydennyksen. ADR-006 sisältää vaiheistuksen ja lisäosatäydennyksen. ADR-007 ja 008 rajaavat geodatan sekä laajennukset. Säilytä vanhat merkinnät. Uusi päätös saa uuden vapaan tunnisteen tai päivätyn täydennyksen.

| Vaihe | Päävastuuehdotus | Tavoite, ei valmis ominaisuus |
| --- | --- | --- |
| M0 | Antigravity | Varmista P3 ja luovutuksen molemmat haarat automaattisesti. Ei pelikoodimuutosta. |
| P4 | Astra | Pilvinen syyspäivä 16.42. Sky3D vain kokeena, yksi pelikello, ei raskaita volumetrisia tehosteita. Radiance 64–128, päivitysväli noin kaksi peliminuuttia, Turku 60,45 N / 22,27 E. Tavoite GPU-lisä ≤0,8 ms mitattuna. |
| P4.5 | Astra | Kevyt tasovesikoe. Ei Terrain3D-asennusta pelkän veden vuoksi. |
| P5 | Astra | Pelaajan, santarmin ja kontaktin 1911-siluetit, näkyvä peiteasu, korkeus ja kiinnityspisteet. Säilytä havainto- ja törmäyslogiikka. |
| P5.5 | Antigravity, sitten Astra | Varmennettu koordinaattimuunnos, DEM, harva 3 × 3 lataus. Sen jälkeen maaston, materiaalisaumojen ja näkymäakselien tarkistus. |
| P6 | Vuorotellen | Historialliset korttelit, sisäpihat ja kulkureitit. Priorisoi tutkittavat toimintapaikat. |
| P7 | Antigravity, sitten Astra | Luovutuslogiikka, tehtäväpääte ja mahdollinen dialogi. Käsi, paperi, ajoitus ja kamerasiirtymät erillisessä visuaalivaiheessa. |
| P8 | Antigravity | Reitit, väkijoukot, kärryt, NPC-päätösten harvennus, profilointi. |
| P9 | Antigravity, sitten Astra | Yhteinen karttamuunnos ja HUD-tiedot, sitten historiallinen ulkoasu. |
| P10 | Yhteinen hyväksyntä | Kauppatori omana pakettina. Testaa myös käynnistys ilman pakettia. |

**P5.5:n sopimus.** 1 Godot-yksikkö = 1 m. EPSG:3067 lasketaan double-tarkkuudella. E0/N0 Auransillan keskipisteestä vasta varmennetun aineiston perusteella. X itään, Z etelään. X=E−E0, Z=N0−N. Paluumuunnos E=E0+X ja N=N0−Z. Maanpinta N2000 height_m. Vanha kerrostason Z ei ole DEM. Vedenpintaa ei lukita automaattisesti nollaan. Siltojen alapinnat, historialliset rantamuutokset ja paikallinen talvijää ovat erillisiä jatkokysymyksiä.

Harva 150 × 150 m ruudukko. Indeksoi negatiiviset suunnat floor-jaolla sovitusta ruutuorigosta. Testaa rajat molemmista suunnista, pysyvät tunnisteet ja päällekkäiset rakennukset. Lataa ensin vain saatavilla olevat ruudut pelaajan ympäriltä 3 × 3 alueelta. Laajene keskustasta länteen ja lounaaseen kohti Ruissaloa, Hirvensaloa ja Airistoa. Ei tuhansia tyhjiä tiedostoja. Myöhemmin yli 225 m rakennuksille yhdistetyt kevyet siluetit ilman dynaamisia varjoja ja raskasta napsautusta. Paikallinen UV ja yhteinen vaihe ruuturajojen yli. Testaa 2–4 km etäisyydet. Terrain3D:n aluerakenne voi olla eri kokoinen.

Historiallinen asemakartta 1913–1914, rakennusdata, valokuvat ja MML:n 2/10 m DEM vaativat lähde-, vuosi-, lisenssi-, tarkkuus- ja muunnostiedot. Ensisijainen esikäsittely QGIS/GDAL pelin ulkopuolella. Tarkista siltojen ja rakennusten olemassaolo vuodelle 1911. Alkuperäistä HTML5 D-10-seikkailua tai sen koordinaatteja ei ole integroitu tähän Godot-peliin.

**Lisäosat.** Katso docs/ADDON_REGISTRY.md. Material Maker ei ollut saatavilla, PNG:t tuotettiin omalla generaattorilla. Debug Draw 3D:n valinnainen kutsupolku on olemassa, testissä käytettiin ImmediateMesh-varapiirtoa. GdUnit4Netin ehdollinen pakettimääritys ja testitiedosto ovat mukana, NuGet-palautus epäonnistui. Varsinaiset läpäisseet testit ovat Godot-skriptejä. Sky3D, Terrain3D, Road Generator, LimboAI, Dialogue Manager, Questify, GLoot ja muut ovat kandidaatteja. Phantom Camera aikaisintaan P7. Ei tyhjiä sovittimia varastoon.


---

# Työn siirto Antigravityn ja Astran välillä

## Ensimmäinen avaus

1. Pura Aura_P3_Antigravity.zip uuteen kansioon. Avaa kansio, jonka juuressa ovat project.godot, AGENTS.md ja ProjektAura.csproj. Älä pura vanhan projektin päälle. Säilytä Aura_P3.zip palautuspisteenä.
2. Käytä tätä yhtä kansiota molemmissa työkaluissa, jos ne voivat lukea samaa työtilaa. Nimeä yksi kirjoittaja. Sulje toinen muokkausistunto ennen vaihtoa. Jos työtilat ovat erilliset, toimita aina uusin kokonainen lähde-ZIP. Älä lähetä vanhaa P3:a uuden vaiheen lähtökohdaksi.
3. Tarkista Git ensin. Tässä ZIPissä ei ole .git-kansiota. Tee uusi paikallinen versiohistoria vain uuteen erilliseen työkansioon, jos sillä ei ole vielä omaa tietovarastoa. Älä tee sisäkkäistä Git-projektia. Älä lisää etäosoitetta automaattisesti.
4. Näytä Gitin lisäämät tiedostot ennen ensimmäistä committia. Säilytä .uid-, .import-, .gdignore-, projekti-, shader- ja lähdekuvatiedostot. Jätä .godot, bin, obj, konekohtaiset asetukset, tunnukset, pelaajan tallennukset ja yksityiset lähdeaineistot pois. Ensimmäisestä puhtaasta tilasta voi tehdä seuraavan paikallisen palautuspisteen.

~~~powershell
git init -b main
git add -- .
git diff --cached --stat
# Tarkista sisältö ja paikallinen Git-identiteetti ennen tallennusta.
git commit -m "Aura P3 – tarkistettu siirtopohja"
git tag aura/p3-handoff-01
git switch -c mechanics/m0-handoff-tests
~~~

Komennot olettavat uuden tietovaraston, eivätkä ne ole vielä tehtyjä muutoksia. Jos jatkat olemassa olevasta Git-versiosta, ota tunniste suoraan siitä. Älä hävitä käyttäjän keskeneräisiä muutoksia. Yhteinen paikallinen Git-historia säilyy vain samassa tietovarastossa. ZIP on tilannekuva eikä sisällä historiaa. Jos toinen työkalu palauttaa ZIPin, pura se rinnalle, vertaa lähtöversioon ja siirrä vain sovitut muutokset takaisin omaan haaraan. Poistot kirjataan erikseen.

## Yksi vaihe kerrallaan

1. Lue NYT.md, edellinen raportti, ADR:t ja koskettamasi toteutus. Kirjaa git rev-parse HEAD ja git status --short. Varmista lähtötestit. Jos työ pohjautuu ZIPiin, kirjaa sen SHA-256. Älä väitä aiemman mittauksen olevan oma ajosi.
2. Nimeä tehtävä, sallitut tiedostot, pysyvät rajapinnat, hyväksymisehdot ja palautuspiste. Vain yksi agentti muokkaa. Orkestroija jakaa työn ja tarkistaa lopuksi diffistä riskit. Mallin nimi voi vaihtua ilman että prosessi muuttuu.
3. Rajaa toiminnallinen muutos omaan committiin. Käsittele tiedostomuodot, koordinaattimuunnokset, signaalit ja skenerakenne yhteisinä sopimuksina. Esitä ensin vaikutukset ja siirtymäsuunnitelma, jos niiden on muututtava.
4. Kopioi VAIHEPOHJA.md tiedostoon vaiheet/<tunnus>.md. Päivitä NYT.md, tarvittaessa CONTEXT_ANCHOR_48.md, päätöksistä ADR_LOG.md ja riippuvuuksista ADDON_REGISTRY.md. Älä korvaa vanhoja raportteja tai P3-vertailukuvia.
5. Tarkista git diff --check ja git status --short. Lisää vain tarkastetut muutokset. Testien jälkeen tallenna vaihe. Hyväksy ja yhdistä main-haaraan vain tarkastettu työ. Seuraava haara alkaa viimeisestä hyväksytystä versiosta. Palautuksessa palaa aiempaan hyväksi todettuun versioon erillisessä haarassa tai käytä sovittua revert-committia. Ei reset --hard- tai clean-komentoja käyttäjän työlle.
6. Jos toinen työtila ei näe Git-kansiota, suorita puhtaassa Git-juuressa `pwsh -File docs/siirto/Paketoi.ps1 -Vaihe M0`. Työkalu tekee HEADista ZIPin ja tarkistesivutiedoston projektin ulkopuolelle. Ei verkkoa. Tarkista mukaan tulevat tiedostot ennen luovutusta. Kerro vastaanottajalle commit, ZIPin SHA-256, avoimet asiat ja yksi seuraava tehtävä. Lopullisen commitin tunnistetta ei yritetä kirjoittaa commitin omaan sisältöön.

## Vastuunjako ja törmäyskohdat

| Omistaja | Pääasiallinen työ |
| --- | --- |
| Pelin tekijä | Tavoitteet, priorisointi, historiallisten lähteiden hyväksyntä, ulkoasu ja toimivuus omalla koneella. |
| Antigravityn orkestroija | Selvittää riippuvuudet, rajaa työn, sopii testit, lukee toteuttajan muutokset ja kirjoittaa luovutuksen. |
| Neon tai muu toteuttaja | C#-mekaniikka, pelitilan säännöt, testit, tallennus, navigointi ja myöhemmin paikkatietoputki toimeksiannon mukaan. |
| Astra | P4–P5:n kuva, shaderit, materiaalit, valaistus, hahmojen siluetit, visuaaliset testit ja optimointi. |

TuomiokirkkoBlockBuilder.cs yhdistää logiikkaa ja geometriaa. Pelaajan skripti sisältää sekä syötteen että kameran. HudController.cs tuntee sekä tiedot että ulkoasun. Main-skene, project.godot, csproj, WorldState, EventBus ja alueen manifesti ovat yhteisiä. Näille yksi sovittu omistaja per vaihe. Älä anna kahden agentin kirjoittaa samaa tiedostoa yhtä aikaa.

Esimerkiksi asunvaihdossa mekaniikka päättää peitteen, Astra näyttää asun. Molemmat käyttävät PlayerDisguiseChanged-signaalia. Kokeile C-vaihtoa myös ennen visuaalisen solmun syntymistä ja sen uudelleenluonnin jälkeen. Luovutuksessa vain pelilogiikka päättää ProofDelivered-arvon ja seuraukset. Animaatio ei saa lisätä epäilystä toista kertaa.

## Toistettavat tarkistukset

PowerShellissä vaihda vain konsoliohjelman sijainti tarvittaessa. Tuloskansiot luodaan projektin ulkopuolelle. Tarkista myös tuloste, sillä pelkkä prosessin poistumiskoodi ei tunnista kaikkia Godotin virheitä.

~~~powershell
$godot = (Get-Command Godot_v4.8-stable_mono_win64_console.exe -ErrorAction Stop).Source
$run = Get-Date -Format yyyyMMdd-HHmmss
dotnet build
& $godot --headless --import
& $godot --headless --fixed-fps 60 --script res://tools/visual_review/check_p3.gd
& $godot --headless --fixed-fps 60 --script res://tools/visual_review/walk_p2.gd
dotnet build -c ExportRelease
& $godot --disable-vsync --resolution 1280x720 --script res://tools/visual_review/compare_p3.gd -- "--out=../AB-$run"
& $godot --disable-vsync --resolution 1280x720 --script res://tools/visual_review/review.gd -- "--out=../Perf-$run"
~~~

Jos Godot ei ole PATHissa, aseta $godot suoraan konsoli-exen absoluuttiseen polkuun. Käytä omistajan P3-koneella tarvittaessa sisarkansion engine sisältä löytyvää .NET-konsoliversiota. Älä käytä --fixed-fps-lippua suorituskykymittauksessa. P3:n F7-testit vaativat Debug-käännöksen. Vienti tarkoittaa erillistä viedyn pelin käynnistystä. GdUnit on opt-in, ei pakollinen.

| Vertailu, Radeon 740M, 720p | FPS | p99 ms | hitain ms | yli 16,67 ms |
| --- | ---: | ---: | ---: | ---: |
| P3 kuiva | 96,74 | 13,24 | 14,85 | 0/774 |
| P3 märkyys 0,65 | 93,20 | 14,95 | 22,38 | 1/746 |
| P3 märkyys 1 | 90,99 | 14,37 | 15,14 | 0/728 |

P0:lla 0,65-tulos oli 95,46 FPS ja P2.1:llä 93,97. P3:n vertailussa 30 ruutua, 2 mm sivusiirtymä per ruutu. P2.1 → P3a kaukaa 0,003590 → 0,002682 ja läheltä 0,007726 → 0,008848. Luminanssiero ei erota yksityiskohtia, liikettä ja välkyntää. Katso lisäksi videota. P3:n tavoitteena säilyttää 60 FPS, ei todennettu vähimmäisarvo. Kirjaa laitteisto, ajuri, asetukset, sovellukset, kerroin ja toistot. Vertaa aina myös tuoreeseen lähtöajoon. Lisää mekaniikkamuutoksille kuormitustesti aktiivisella simulaatiolla.

**Manuaalinen savutesti**. Käynnistä peli tuoreella tilalla. Tarkista kamera, portaat, silta, C, R, L, F7, kärryn pysähtyminen, äänet, HUD ja E-kehote. Kokeile luovutus ensin näkösuojassa ja uudessa ajossa vartijan nähden. Varmista oikea tavoite ja ettei toinen E tee uutta luovutusta. F9 vain erillisellä testitallennuksella. Merkitse tekemättömät kohdat avoimiksi.

**Paluu Astraan**. Anna nykyinen lähdeversio, NYT.md, vaiheraportti ja mahdollisten rajapintamuutosten esimerkit. Lisää vertailukuvat samoista kuvakulmista, uusi video, tavoitekuva ja vastaavat perf.json-luvut. Jos tarvittava aineisto on jo paketissa, pelkkä polku riittää. Jos toinen työkalu ei näe aiempaa keskustelua, nämä tiedostot muodostavat yhteisen muistin.

Antigravityn projektisäännöt: https://antigravity.google/docs/rules/ . Jos työkalu ei lue AGENTS.md:tä automaattisesti, anna PROMPTIT.md:n ensimmäinen viesti käsin.


---

# [Tunnus] — [nimi] | [päivä] | [ehdotus / testissä / hyväksytty / estynyt]

- Omistaja, toteuttaja ja katselmoija
- Lähtöcommit tai lähde-ZIPin SHA-256, haara, aiempi toimiva palautuspiste
- Tavoite pelaajalle, rajaus, kielletyt muutokset ja hyväksymisehdot
- Miksi ratkaisu valittiin, mitä jäi avoimeksi
- Tiedostot ja muutos per tiedosto, myös lisäykset ja poistot
- Ennen → jälkeen. Syötteet, solmupolut, ryhmät, signaalit ja parametrit, yksiköt, JSON, tallennusversio ja migraatiot
- Käyttäjälle näkyvä testireitti ja odotettu tulos
- Testikomennot, tulokset, varoitukset, hylätyt ja ajamatta jääneet testit
- Laite, moottori, resoluutio, lähtö/nyt FPS, p99, hitain, ylitykset. Kuvien, logien ja videon polut
- Vientitesti, lisäosat, versiot, lisenssit, suorituskyky ja palautusohje
- Päivitetyt dokumentit ja ADR-tunnisteet, käyttäjän hyväksyntä tai avoin päätös
- Seuraava kirjoittaja, yksi tehtävä, sallitut polut ja säilytettävät ominaisuudet

Loppuviestiin lopullinen commit, ZIPin nimi ja SHA-256. Jos testejä ei ajettu, ilmoita syy. Älä täytä puuttuvia lukuja arvauksella.


---

# Kopioitavat keskustelunavaukset

## 1. Antigravity | ensimmäinen istunto M0

Toimi Projekti Auran tekniikkavastaavana. Käytä avattua P3-projektia. Lue juuren AGENTS.md ja docs/siirto/NYT.md, PELIPROJEKTI.md, TYONKULKU.md ja vaiheet/P3.md sekä niiden osoittamat ADR:t. Tarkista koodi itse. Aiemman keskustelun muistia ei tarvita. Kerro ensin lyhyesti mikä toimii, mikä on tavoite ja mikä on puuttuva toteutus. Tarkista Git, työpuu ja lähtöversio. Älä julkaise aineistoa verkkoon.

Tee vain M0. Aja lähtökäännös, check_p3.gd ja walk_p2.gd. Lisää erillinen toistettava testi tiedostoon tools/visual_review/handoff_m0.gd. Sallitut muutokset ovat testiskripti, sen mahdollinen uid ja docs/siirto-raportointi. Älä muuta pelikoodia, pääskeneä, grafiikkaa, kellonaikaa pysyvästi, lisäosia tai P3:n referenssitiedostoja.

Käytä oikeaa pääskeneä ja tee kumpikin haara erillisessä prosessissa. Pysäytä automaattinen partio, jäädytä tahaton liike ja käytä oikeaa fysiikkamaailmaa. Aseta pelaaja kontaktin lähelle esteettömässä paikassa. Anna fysiikan päivittyä, varmista havaintotulos anturilla ja odota kehotetta. Kokeile ensin E säteen ulkopuolella. Testaa vartija käännettynä pois sekä katse pelaajaan. Syötä E painallus ja vapautus oikeaa syötepolkua pitkin. Tarkista ProofDelivered, tavoite, kehotteen poisto, todisteen tunniste ja lukumäärä, epäilyksen ja kansion muutokset. Mittaa välittömät vaikutukset ennen epäilyksen luonnollista vähenemistä. Varmista ettei toinen E tee mitään. Älä käytä F9:ää tai käyttäjän tallennusta. Tulosta yksiselitteiset PASS/FAIL-rivit ja virhekoodi epäonnistuessa. Jos todellinen toiminta ja suunnitelma eroavat, raportoi se ilman pelilogiikan korjausta.

Kirjoita docs/siirto/vaiheet/M0.md pohjan mukaan ja päivitä NYT.md. Ilmoita diff, toteutuneet testit ja avoimet kohdat. Valmistele seuraava luovutus Astraan P4:ää varten. Älä aloita P4:ää tai M1:tä tässä istunnossa.

## 2. Mekaniikkatoteuttaja | myöhempi M1, vain erillisellä toimeksiannolla

Lue nykyinen luovutus ja M0-tulokset. Suunnittele pienin mahdollinen ratkaisu, jolla jo syntyneen oikovedoksen haaran voi suorittaa loppuun. Käytä pysyviä vaihetunnisteita. Ehdota kahta väliaikaista, siirrettävää poistumisaluetta ja määrittele, mikä lasketaan sillan ylitykseksi ja mikä rantaan paluuksi. Väärä alue, väärä lähestymissuunta tai käynti ennen luovutusta ei saa päättää tehtävää. Suorituksen ja seurausten tulee tapahtua vain kerran. Älä johda haaraa näytettävästä tekstistä, myöhemmästä epäilysarvosta tai pelkästä todisteen puuttumisesta. Kuvaa tarve rajapinta- ja tallennusmuutoksille ennen suojattujen tiedostojen muuttamista. Älä keksi palkkiota tai historiallisia koordinaatteja. Aja M0 sekä uuden tehtävän testit. Palauta raportti ja tarkka visuaalinen toimeksianto.

## 3. Orkestroija | riippumaton katselmus

Lue NYT.md, vaiheraportti ja lähtöcommitin jälkeinen diff. Älä muokkaa tiedostoja tämän katselmuksen aikana. Tarkista hyväksymisehdot, alkuperäinen toteutus ja oikeat testilokit. Etsi väärä työversio, toistuva tapahtuma, kadonnut tilaus, tilan katoaminen, tekstistä päätelty pelitila, renderöintimuutos, salainen riippuvuus ja kesken jäänyt migraatio. Erottele estävät virheet, tärkeät havainnot ja hyväksyttävät puutteet. Merkitse jokaisesta todiste sekä toistotapa. Anna lopuksi suositus omistajalle.

## 4. Paluu ChatGPT Astraan | P4

Olet Projekti Auran tekninen taiteilija. Käytä viimeisintä toimitettua versiota ja sen tunnistetta. Lue AGENTS.md, docs/siirto/NYT.md ja viimeisin raportti. Varmista M0:n ja muiden hyväksyttyjen mekaniikkojen säilyminen. Jos uusi versio on liitteenä, älä palauta vanhaa P3-koodia. Lue docs/Aura1911_Astra.md:n P4 suhteessa uudempaan ADR-006:een. Tee vain palautettava Overcast1642-valoprofiili ja saman kameran vertailut. Pidä alkuperäinen A ja nykyinen B vertailtavina. Yksi ympäristöohjain, WorldState ainoana kellona, todellinen WorldTimeTick(int year, int hour, int minute). Ei P5.5-geodata- tai pelilogiikkamuutoksia. Tarkista lämpimän lampun ja kylmän taivaan kontrasti, tumman takin luettavuus, tornin siluetti, kiveyksen kiilto ja liikkeen vakaus. Vertaa ennen ja jälkeen samalla 720p-reitillä, kerro mitä et voinut mitata. Päivitä raportti ja NYT.md. Anna yksi seuraava tehtävä paluuseen Antigravityyn.

## 5. Yleinen siirtoviesti kumpaankin suuntaan

Työversio [commit / ZIP ja SHA-256]. Viimeisin raportti [polku]. Jatka vain vaihetta [tunnus]. Pelaajan pitäisi [havaittava tulos]. Saat muokata [polut]. Säilytä [rajapinnat, hyväksytyt käyttäytymiset ja grafiikka]. Vertaa [lähtötulos/kuvat]. Hyväksyminen edellyttää [tarkat testit]. Raportoi poikkeamat, päivitä NYT.md ja vaiheraportti, anna toimituksen tunniste. Älä päättele uusia hyväksyntöjä edellisen mallin ehdotuksista.

