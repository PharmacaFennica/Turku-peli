# ADR_LOG.md — Arkkitehtuuripäätösloki

- **ADR-001 (2026-12-17):** Lukittu visuaaliseksi tyyliksi *Skarven*-tekselivarjostus (`LIGHT_VERTEX` + `NORMAL` texel snapping, 48/64 px/m, ei normal-karttoja, ei TAA:ta).
- **ADR-002 (2026-12-17):** Valittu ensimmäiseksi testialueeksi **Turun tuomiokirkon alue (1911)** kompaktina, maamerkkirikkaana vertikaaliviipaleena ennen Kauppatoria ja saaristoa.
- **ADR-003 (2026-12-17):** Erotettu ydinarkkitehtuuri (`core_cs/`) ja aluekohtainen sisältö (`expansions/zone_tuomiokirkko/`), jotta tulevat kaupunginosat voidaan pakata erillisiksi `.pck`-tiedostoiksi.

## 17.12.2026 • Tuomiokirkontorin vertailu ja tuotantojärjestys

- **ADR-004 • Lähtöversio.** Palautuspiste on v0.2_tuomiokirkko_ABC_working.zip. Mukana ovat A+B, kytketty hevoskärry, tilaäänet sekä väliversion L-vertailu. C on diagnoosi. Väliversion B-valo ei tarkoita P4:n hyväksyntää. P0 ei muuta pelin ilmettä.
- **ADR-005 • Visuaalinen tavoite.** Vaalea pilvinen syyspäivä klo 16.42, kylmänharmaa etäisyys, luettavat tummat vaatteet, paikalliset syvät kosketusvarjot ja meripihkainen lähivalo. Pidetään ADR-001 ja 00_CONSTITUTION.md voimassa. Ympäristö 48 px/m, hahmot ja lähirekvisiitta 64 px/m. Nykyiset 32 px/m materiaalit ovat tarkastettavia poikkeuksia. Mittaa myös paikalliset UV:t.
- **ADR-006 • Yksi vaihe kerrallaan.** Kokoava D ohitetaan. Käytä docs/Aura1911_Astra.md:n alkuperäisiä prompteja vaiheittain. Järjestys on P0 → P1 → P2 → P3 → P4 → P5 → P5.5 → P6 → P7 → P8 → P9 → P10. Tee vaiheet eri keskusteluissa. Vertaile kuvia ja ruutuaikoja samalla laitteella ennen seuraavaa vaihetta. P0:n lyhyt jäädytetty testi ei osoita koko pelin 60 FPS:n vähimmäisnopeutta.
- **ADR-007 • P5.5 ennen kortteleita.** Kun P0–P5:n ilme, shader ja suorituskyky on hyväksytty, vaihda arvioidut sijainnit projektin omistajan historialliseen Turku-aineistoon. Mittakaava 1 Godot-yksikkö = 1 m, alueruudut 150 × 150 m. Vahvista lähde, ajankohta, käyttöoikeudet, koordinaattijärjestelmä, paikallisorigon sijainti, akselisuunnat ja korkeusviite aineistosta. Dokumentoi muunnos ja paluumuunnos. Käytä pysyviä kohdetunnuksia, testaa saumojen jatkuvuus ja varmista, ettei sama rakennus synny kahdesti. Käytä samaa muunnosta karttaan, reitteihin ja rakennuksiin. Älä keksi puuttuvia koordinaatteja.
- **ADR-008 • Moduuliraja.** P6–P9 rakentuvat varmennetun karttapohjan päälle. P10 on erillinen zone_kauppatori-paketti (.pck). Tarkista ExpansionLoaderin todellinen lataustuki ennen pakkausta. Pidä yhteiset C#-järjestelmät ytimessä ja aluekohtainen sisältö moduuleissa. Uudet ideat arvioidaan suhteessa perustusasiakirjaan ja modulaarisuuteen.

## 17.12.2026 • ADR-005, hyväksytty täydennys P1 ja P5.5

Alkuperäinen visuaalinen päätös säilyy. Tämä täsmennys sitoo myös ADR-007:n toteutusta.

- Kaupunki, kadut, rakennukset, joki, Ruissalo ja Hirvensalo rakennetaan 1:1. Yksi Godot-yksikkö vastaa metriä. Kantakaupungin noin 4 × 3 km on suunnittelualue. Laajenemissuunta on länsi ja lounas kohti Airistoa. Harva 150 × 150 m rekisteri sisältää vain tuotetut ruudut. Taustametsät ja meriselät ovat kevyttä maastoa. Alueet laajenevat .pck-paketein.
- P5.5 lukitsee muunnoksen ja testaa pelaajan ruudun sekä sen kahdeksan naapurin latauksen. Ei viiden kehän lataajaa. EPSG:3067-koordinaatit lasketaan double-tarkkuudella. E0/N0 on Auransillan keskipiste, jonka tarkat arvot vahvistetaan aineistosta. Paikallinen X itään, Z etelään. N2000-korkeus height_m on erillinen kerrosindeksistä −1…2.
- Rinnakkaiset syötteet ovat georeferoitu Mercatorin 1913–1914 asemakartta ja Maanmittauslaitoksen 2 m tai 10 m korkeusmalli. Oikaise historialliset rantaviivat ja täyttömaat lähteistetysti. Käytä kartan vuosilukua lähdetietona. Vuosien 1916–1918 tarinarajaus on alustava. Säilytä vuoden 1911 vertailutilanne, kunnes aikataso päätetään.
- Staattisten pintojen UV lasketaan pienistä ruutupaikallisista koordinaateista. Säilytä vierekkäisten ruutujen yhteinen tekstuurivaihe lisäämällä double-tarkkuudella laskettu ruutuorigon jäännös. Älä ota derivaattoja katkaistusta modulo-UV:stä. Tarkista saumat ja kameraliike 2–4 km etäisyydellä. Etäisyys on testialue, ei taattu tarkkuuskynnys.
- Yli 225 m rakennukset käyttävät yhdistettyjä HLOD-siluetteja kevyellä materiaalilla ilman tekselinapsautusta tai dynaamisia varjoja. Tämä on rajattu tuleva poikkeus lähimateriaalien sääntöön. Mittaa Radeon 740M:llä. P1 ei toteuta maastoa, UV-muutoksia tai HLOD:ia.
- P1 käyttää 1,8 m/s kävelyä ja 4,6 m/s juoksua. Myöhemmän ajankulun tavoite on 3–4×, keskusteluissa ja hiiviskelyssä 1×. Nykyinen 7,5× säilyy toistaiseksi. P1–P5 edeltävät P5.5:tä.

## 18.12.2026 – ADR-006 – Ulkoisten lisäosien hallinta (hyväksytty täydennys)

Aiempi vaiheistuspäätös jää voimaan. Ota yksi riippuvuus kerrallaan erilliseen testiin. Tallenna lähde, lisenssi, julkaisu, tarkistussumma, tuetut editori- ja vientiversiot sekä poistotapa ennen hyväksymistä. Pidä riippuvuudet peruspelissä, aluekohtaiset resurssit omissa paketeissa. Tarkista käännös, uudelleenkäynnistys, testiskene, toimiva luovutus, suorituskyky ja Windows-vienti. Julkaisukriteeri 60 FPS vastaa noin 16,67 ms/ruutu. Raportoi myös hitaat ruudut. Käytä P0-reittiä ja samaa laitteistoa.
- Toteuta sovitin core_cs/Integrations-kansioon vasta oikeaan tarpeeseen. EventBus välittää tapahtumat. WorldState hallitsee pelikelloa. GIS käsitellään ensisijaisesti pelin ulkopuolella QGIS/GDAL-työkaluilla. Terrain3D:n aluerakenne on riippumaton 150 m rakennusruuduista.
- P4, Sky3D:n kokeilu. Oma kello pois (enable_game_time=false tai valitun version vastine). Nykyinen WorldTimeTick(int year, int hour, int minute) ohjaa päivitystä. Tarkista lisäosan versio ja ominaisuuspolut. Turku 60,45 N, 22,27 E. Päivitä noin kahden peliminuutin välein sekä kellon hypätessä. Sky.RadianceSize 64 tai 128. Kevyet pilvet, tavallinen korkeus- ja syvyyssumu, ei volumetrista sumua. GPU-lisäbudjetti 0,8 ms Radeon 740M / 720p. Mittaa GPU-aika erikseen.
- P4.5 kokeilee kevyttä tasovettä. Terrain3D Ocean vertailuun vasta P5.5:ssä. Phantom Camera arvioidaan aikaisintaan P7:ssä.
- Debug Draw 3D vain kehityskäyttöön. Kutsu ja rekisteröinti rajataan DEBUG-käännökseen. Myös itse GDExtension, DLL:t ja mahdollinen C#-kääre pidetään erillään julkaisulähteistä. Varmista lopullisen vientihakemiston sisältö. Testiriippuvuudet erikseen käyttöön.
