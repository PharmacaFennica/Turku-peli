# Projekti Aura • Turku 1911
## Visuaalinen tuotantosuunnitelma ja kopioitavat työpromptit

Godot 4.8 .NET • C# / net10.0 • Forward+ • GPT-6.3 Astra, Keskitaso  
Työversio 17.12.2026 • Kohdekoneen ensimmäinen mittausprofiili Radeon 740M, 1280 × 720.

## 1. Mitä ensimmäisessä pelattavassa kuvassa pitää tapahtua

Pelaaja lähestyy syystorilla sanomalehtimyyjää. Kun hän ojentaa oikovedoksen, katse siirtyy vaaleasta paperista myyjän kasvoihin ja takaisin katsovaan santarmiin. Katoksen alla palaa lämmin lyhty. Märkä kivirivi jatkaa käden suuntaa kohti kylmää, liikkuvaa katutilaa. Kolmen sekunnin aikana pelaaja ymmärtää mitä antaa, kenelle ja kuka voi nähdä.

Konseptikuvan sommittelu ja yksityiskohtien jakautuminen ovat tavoite. Sen maalauksellinen hienorakenne muunnetaan veistetyiksi silueteiksi ja koviksi tekseliryhmiksi. Säilytä kuvan vaalea pilvikansi, keskisävyjen luettavuus ja tummat takit. Syvin musta kuuluu kosketusvarjoihin, katoksen alle ja vaatteiden laskoksiin. Koko toria ei pidä painaa yöksi.

**Kaksi toimitusta.** Ensin 15–25 metrin pelattava kohtaaminen nykyisellä Tuomiokirkontorilla. Sen jälkeen erillinen expansions/zone_kauppatori/ käyttäen samoja materiaaleja, hahmoja, toriaineistoa ja valoprofiilia. Kauppatorin kuvassa näkyvät kupolikirkko, ajolangat ja raitiovaunu eivät kuulu Tuomiokirkontorin näkymän hyväksymisehtoihin. Varmista myöhemmin vuoden 1911 reitti, linjatunnus, rakennusten vaiheet, asut ja kyltit päivätyistä lähteistä. Kirjaa epävarmat valinnat taiteellisiksi tulkinnoiksi.

### Kuvan mittasuhteet

Alla olevat luvut ovat kuvan perusteella arvioituja sommittelutavoitteita. X kasvaa vasemmalta oikealle ja Y ylhäältä alas. Käytä väljiä alueita, jotta eri pituiset hahmot ja liikkuva kamera toimivat.

| Kohde | Tavoite ruudulla | Toteutus |
|---|---|---|
| Pelaajan pää | X 30–38 %, Y 40–49 % | Olkapääkamera, lakki, kaulus ja hihna erottuvat |
| Luovutettava paperi | X 53–61 %, Y 64–73 % | Kuvan vaalein pieni pinta, näkyy myös ilman HUDia |
| Myyjän pää | X 72–80 %, Y 47–57 % | Vasen poski ja sormet saavat lämpimän reunavalon |
| Santarmi | X 46–55 %, Y 39–51 % kasvoille | Vapaan kulkuväylän päässä, katse kääntyy tapahtumaan |
| Lyhty | X 84–91 %, Y 38–48 % | Lyhdyn runko pysyy näkyvänä kirkkaan lasin ympärillä |
| Maamerkki ja taivas | Vasen yläkolmannes | Erota vähintään kolme syvyystasoa, vältä johtoja kasvojen päällä |

Tee ensin 16:9-kuva. Sovita alkuperäisen kuvan hieman korkeampi rajaus vaakasuunnan mukaan. Kameran lähtöarvot kohtaamisessa ovat pystysuuntainen FOV 50°, etäisyys 1,45 m, korkeus 1,58 m ja oikea sivusiirto 0,48 m. Hae lopullinen asento testikuvilla. Nykyinen 62° / 2,65 m säilyy vapaassa liikkeessä. Tarkista lähileikkaus, katos, seinä, ensimmäinen persoona ja kameran palaaminen.

## 2. Mitä nykyisestä videosta kannattaa korjata

| Videon kohta | Havainto | Korjaus ja tarkistus |
|---|---|---|
| 0–3 s | Pelaaja jää keskelle pienehköksi, tausta on väljä | Lisää etualan esineitä ja keskitason hahmoryhmiä. Rajaa luovutus vasemman olkapään yli. |
| 4,8–5,0 s | Kirkon yläosa sulautuu siniseen ilmaan | Erottele taivaan luminanssi, tornin tumma muoto ja valaistu tiilipinta. Tee myös korkeampi testikuvakulma. |
| 5,5 ja 7,5 s | Märällä kivellä on leveä valkea kiilto, jonka vieressä on hyvin tumma alue | Erota saumat, kivien lakipinnat ja yksittäiset vesitaskut karheuskartassa. Säilytä pieniä katkoksia heijastuksessa. |
| 10–15 s | Puut, koju ja torin laidat paljastavat pelkistetyt perusmuodot | Rakenna runkohaarat, kerroksellinen latvus, katoksen taitokset ja tavararyhmät. Sulje tyhjä horisontti kaukaisilla julkisivuilla. |
| 17,5–20 s | Vartija ja kontaktit tarvitsevat tunnistettavat vaatteet, kasvot ja kädet | Priorisoi kolme lähihahmoa ja heidän toimintansa ennen väkijoukon määrää. |

Videon pelialue oli 789 × 444 editorissa. Siitä ei voi vahvistaa 2×2-reunavirhettä tai tornin varjojen ajallista epävakautta. Tallenna seuraava vertailu suoraan peli-ikkunasta sekä alkuperäisinä PNG-kuvina että liikkuvana näytteenä.

## 3. Materiaalien ja valon yhteiset säännöt

- Säilytä projektin lukitut 48 px/m ympäristölle ja 64 px/m liikkuville hahmoille sekä lähirekvisiitalle. Tämä on kaksi tarkoituksellista mittakaavaa. Jos haluat vain yhden, tee ensin erillinen 48/48-vertailu ja dokumentoi hyväksytty muutos. 48 px/m tarkoittaa 2,08 cm ja 64 px/m 1,56 cm tekseliä kohti.
- 64×64-kuva toistuu 48 px/m pinnalla 1,333 m välein. Kahden metrin kellotaulu tarvitsee 96×96-kuvan 48 px/m tiheydellä tai dokumentoidun 32 px/m poikkeuksen nykyiselle maalatulle 64×64-kuvalle. Älä venytä atlasalueita.
- Staattinen seinä tai maa voi käyttää maailman tasoprojektiota. Kalteva katto, pyöreä runko, kangas ja liikkuva hahmo tarvitsevat mitatut paikalliset UV:t. Maailmaprojektio voi vaihtaa akselia pyöristetyllä pinnalla. Pelkkä texels_per_meter ei muuta paikallisten UV:iden tiheyttä nykyisessä shaderissa.
- Mittaa UV-reunan pituus pikseleinä jakamalla sen UV-eron ja tekstuurikoon komponenttitulon pituus maailman reunan pituudella metreissä. Testaa molemmat pääsuunnat. Hyväksy näkyvien pintojen tavoite ±10 %. Tee poikkeuksista lista.
- Käytä saman pinta-alan albedo- ja roughness-karttoja, nearest-suodatusta, häviötöntä tuontia, ei mipmappeja eikä normal-karttoja. Tarkista tuonti uudelleen 3D-käytön jälkeen. Älä muuta HUD-kuvia massana. Säilytä MSAA 4×, TAA pois ja kovat varjot.
- Piirrä koristeet 2–5 tekselin ryhminä. Älä lisää tasaista yhden tekselin kohinaa etäisille pinnoille. Vaihtele laattoja, reunakulumaa ja likaryhmiä. Taita pitkä toisto vaihtamalla samanmittaisia tekstuuriversioita. Ratkaise etäkohina erillisellä yksinkertaisemmalla materiaalilla tai LOD-mallilla.
- Käytä puulle tummaa syyuraa ja vaaleaa sahattua päätä, villalle leveitä värikenttiä, nahalle valoa sieppaavaa kapeaa reunaa ja messinkiin pientä kirkasta pistettä. Maalaa raot ja kosketusvarjot albedoon maltillisesti ilman pysyvää auringon suuntaa.

### Shaderin ensimmäinen korjauskierros

Nykyinen shaders/texel_snapped_pbr.gdshader sisältää jo Jacobin käänteismatriisin, LIGHT_VERTEX- ja NORMAL-siirrot. Tee pieni muutos kerrallaan. Laske derivaatat ennen fragmenttikohtaisia ehtoja, suojaa pieni determinantti ja käytä samoja tekselikeskuksia väri- ja karheusnäytteille. Varmista ensin karttojen vastaavuus. Pidä geometria ennallaan.

Suuntaa-antava raja suoralle neliöruudukolle on puoli lävistäjää eli 0,7071 / px_per_metre. Alkuarvot ovat 48 px/m → 0,018 m, 64 px/m → 0,014 m, 32 px/m → 0,026 m. Aiempi yleinen 0,018 m olisi liian pieni 32 px/m tasopinnalle, jonka kulmaan on noin 0,0221 m. Vinot projektiot ja venyneet UV:t vaativat erillisen tarkistuksen. Väritä debug-tilassa rajoittimeen osuneet fragmentit. Rajan kiristäminen ei yksin poista varjokartan liikettä.

Käytä seuraavaa kokeilua vain kivimateriaalin omassa haarassa tai parametriohjattuna. Korvaa nykyinen käänteisessä järjestyksessä annettu smoothstep ja märkyyden karheuslaskenta. Älä aja alkuperäistä märkyyslaskua uudelleen tämän jälkeen.

~~~glsl
float dry_r = clamp(texture(roughness_tex, texel_center_uv).r * roughness_scale, 0.05, 1.0);
float wet = clamp(world_wetness * wetness_sensitivity, 0.0, 1.0);
float mask = 1.0 - smoothstep(0.45, 0.92, dry_r);
float amount = wet * mask;
ROUGHNESS = mix(dry_r, min(dry_r, 0.28), amount);
SPECULAR = mix(0.42, 0.66, amount);
~~~

Ensimmäiset kartta-arvot ovat saumat 0,94–1,00, kuiva kivipinta 0,60–0,78, kulunut lakipinta 0,38–0,50 ja harva vesitasku 0,22–0,32. Jos koko tori kiiltää edelleen, tarkista ensin maskin kattavuus. Pidä lasi ja villa erillään kiven märkyysprofiilista.

### Valon A/B-kokeet

| Asetus | Nykyinen A | Kokeilu B |
|---|---:|---:|
| AutumnSun1642.light_energy | 0,92 | 1,05 |
| AutumnSun1642.light_color | 0,62 / 0,76 / 0,88 | 0,75 / 0,85 / 0,92 |
| ambient_light_energy | 0,26 | 0,32 |
| volumetric_fog_density | 0,016 | 0,009 |
| volumetric_fog_emission_energy | 0,35 | 0,12 |
| tonemap_exposure | 1,05 | 1,05 |
| glow_intensity | 0,32 | 0,22 |
| Kaasulampun LightColor | 1 / 0,67 / 0,32 | 1 / 0,63 / 0,29 |
| Kaasulampun BaseEnergy / OmniRange | 4,2 / 16,5 m | 4,0 / 11 m |
| Lyhtylasin emission_energy | 6,5 | 4,5 |
| Suuntavalon shadow_normal_bias | 1,4 | 0,65 |
| Kaasulampun ShadowNormalBias | 1,2 | 0,75 |

Arvot ovat testaamattomia lähtöarvoja. Kokeile ensin taivas ja sumu, sitten valo ja viimeiseksi varjopoikkeamat. Pidä A-verrokki. Jos varjoihin ilmestyy aknea, nosta biasia 0,1 askelin ja tarkista maan sekä kenkien kosketus. Säädä lähiöljylyhtyä erillään katuvaloista. Varmista, että kontaktin kasvot saavat valoa ja lyhdyn metallikehys piirtyy. Ohjaa AgX asetusta nimetyllä enumilla, jos sitä muutetaan.

### Väripaletti kuvataiteelle

Nämä sRGB-sävyt ovat suuntaa-antavia maalausvärejä. Älä käytä niitä suoraan valon energiana. Pilvien vaalea harmaa #B6C7CD, siniharmaa etäisyys #657D88, märkä kivi #485056, tumma villa #20262A, messinki #AE824A, lehtikulta #A76630, paperi #C9C0A8, lyhdyn ydin #FFE2A0. Erota etu- ja tausta myös harmaasävykuvassa.

## 4. Tuotantojärjestys

| Vaihe | Toimitus | Hyväksy ennen jatkoa |
|---|---|---|
| 0 | Muuttumaton vertailu, pelin ajettava kopio ja testikamerat | Näet saman rajauksen uudelleen ja tiedät lähtönopeuden |
| 1 | Harmaamallina kohtaaminen ja myyntipöytä | Ilman HUDia katsoja tunnistaa liiketoimen ja vartijan |
| 2 | Materiaalitestipiha ja korjattu kivi | Valo porrastuu pintaan, saumat säilyvät tummina |
| 3 | Pilvitaivas, syvyystasot, kaksi valoprofiilia | Päiväkuvassa näkyvät kasvojen puoliskot, lamput ja kaukotausta |
| 4 | Pelaaja, myyjä, santarmi sekä paperin luovutus | Asuista tunnistaa roolit, kädet kohtaavat, quest tapahtuu kerran |
| 5 | Torikoju, puut, kirkon sisäänkäynti ja kaupungin reunat | Ei paljasta maailman laitaa tai leijuvia esineitä testireitillä |
| 6 | Väkijoukko, hevoskärry, tuuli ja kerrostettu ääni | Reitti toimii, kontaktin edusta säilyy avoimena |
| 7 | HUD, kartta, ikonit, tekstit ja suorituskykypassit | E-kehote ei peitä paperia, ruutuaikakriteeri arvioitu |
| 8 | Kauppatorin oma alue, historialliset lähteet ja liikenne | Sama kuvallinen kieli toimii uudessa paikassa, vanha alue käynnistyy |

### Omaisuuserät tärkeysjärjestyksessä

1. **0–3 m.** Kolme alkuperäistä hahmoa, yksi yhteinen ihmisluuranko soveltuvin osin, lakit, viikset, kaulukset, olkalaukku, käsineet, napit ja hihat. Etusormet ja peukalot tarvitsevat erottuvan muodon. Paperi saa taipuneen kulman, painetun otsikon ja kaksi tummaa palstaryhmää. Tee lehtipinoista 3–5 eri paksuista nippua. Alustava budjetti 3 000–6 000 kolmiota lähihahmoa kohti.
2. **3–15 m.** Yksi modulaarinen katos, kaksi kangasversiota, köysi, lyhty, kori, puulaatikko, myyntivaaka ja 3 tavararyhmää. Viisi asuvarianttia ja kolme hattusiluettia riittävät ensimmäiseen joukkoon. Kokeile ensin kuutta liikkuvaa ohikulkijaa ja kahta pysähtyvää paria.
3. **15–60 m.** Kolme julkisivumoduulia, sokkelit, räystäät, savupiiput, ikkunat ja kaksi puutyyppiä. Käytä oksien päällä epäsymmetrisiä lehtiryhmiä ja harvoja aukkoja. Pidä latvan ääriviiva rikkonaisena. Toista kiinteitä yksityiskohtia MultiMeshillä alueittain, jotta näkyvyyskarsinta säilyy.
4. **Kauppatori.** Oma historiallinen korttelisuunnitelma, ortodoksisen kirkon kupoli, torin kaupparakennukset, myyntirivit, kiskot, johdot ja oma raitiovaunumalli. Tee ensin paikallaan oleva vaunu, sitten reitti, pysäytys ja kulkijoiden väistö. Älä näytä vahvistamatonta linjanumeroa totena.

### Toimiva luovutus

Käytä nykyistä ContactNpc.cs-tiedostoa tehtävän auktoriteettina. E-kehote voi näkyä 3,4 metrissä. Luovutus tarvitsee lähempänä olevat kädet. Ratkaise etäisyys ennen animaatiota tai käytä kauempana lyhyttä vaihtoehtoista esitystä. Älä teleporttaa pelaajaa tiskin läpi. Säilytä WorldState.ProofDelivered ja vartijan tarkistus täsmälleen kerran. Käytä olemassa olevaa tapahtumaa, mikäli se yksilöi onnistumisen, tai paikallista visuaalista kytkentää kontaktissa. Jos tarvittava globaali signaali puuttuu, dokumentoi erikseen laajennusehdotus.

Alustava animaatio 1,2 s. 0,00–0,25 s myyjä nostaa katseen. 0,25–0,60 s ojennus. 0,60–0,75 s paperi vaihtaa kiinnitystä säilyttäen maailmanmuunnoksen. 0,75–1,20 s kädet vetäytyvät. Vartija reagoi pelitilan mukaisesti. Keskeytyksessä ja ensimmäisessä persoonassa palauta ohjaus, piilota ylimääräinen paperi ja säilytä tehtävän lopputulos.

## 5. Kopioitavat promptit Astraan

Käytä yhtä työpromptia kerrallaan. Liitä uuden keskustelun alkuun yhteinen ohje, tämä suunnitelma, konseptikuva ja uusin projektiversio. Jos Astra toimii samassa työkansiossa, kerro hakemisto. Jos käytät ZIP-paketteja, tarkista ensin, että uusimmat kaksi lisäskriptiä ovat mukana. Alkuperäinen Aura1911.zip ja myöhempi AuraAmbient1911.zip ovat eri toimituksia. Älä oleta, että lisäskriptit on jo kytketty rakentajaan.

### Yhteinen aloitusohje

~~~text
Toimi Projekti Auran teknisenä taiteilijana ja Godot 4.8 .NET / C# net10.0 -kehittäjänä. Työskentele toimivassa Turku 1911 -projektissa. Lue docs/00_CONSTITUTION.md, docs/01_ARCHITECTURE.md, docs/CONTEXT_ANCHOR_48.md, project.godot ja työvaiheen tiedostot. Tarkista lähdekoodin nykytila ennen muutosta. Käytä liitettyä Kauppatorin kuvaa sommittelun, materiaalien ja valaistuksen vertailuun. Tee omaa alkuperäistä taidetta. Säilytä Tuomiokirkontorin alue ja sen tehtävä.

Tee vain alla pyydetty vaihe. Toteuta se tiedostoihin, jos pääset työtilaan. Muussa tapauksessa palauta täydet muuttuneet tiedostot hakemistorakenteineen. Säilytä EventBus.cs, WorldState.cs ja PlayerController.cs muuttumattomina. Älä korvaa pääkohtausta tai kirjoita käyttäjän muita muutoksia yli. Uusi itsenäinen testikohtaus on sallittu. Käytä rakennusten nimettyjä alisolmuja ja nykyisiä rajapintoja. Älä lisää kirjastoriippuvuuksia.

Forward+, HD, MSAA 4x, ei TAA:ta, kovat varjot. Käytä kaikissa uusissa ympäristön ja hahmojen 3D-pinnoissa res://shaders/texel_snapped_pbr.gdshader. Albedo + roughness, tarvittaessa emissio. Ei normal-karttoja. Nearest, häviötön tuonti ja mipmapit pois. 48 px/m ympäristölle, 64 px/m hahmoille ja lähiesineille. Mittaa paikalliset UV:t.

Lopuksi aja dotnet build, Godot 4.8 .NET -tuonti ja käynnistystesti. Visuaalisessa työssä vertaa A/B-kuvia samalla kameralla ja samalla märkyydellä. Kerro mitä oikeasti testasit, mitä jäi mittaamatta sekä miten vaihe perutaan. Palauta muuttuneiden tiedostojen lista ja lyhyt tilanne seuraavalle työvaiheelle. Älä ilmoita FPS-lukuja ilman mittausta.
~~~

### P0 • Tee vertailusta toistettava

~~~text
Luo erillinen tools/visual_review/-testiajo nykyiselle TuomiokirkkoMain.tscn-kohtaukselle. Älä muuta ulkoasua. Lue oikeat koordinaatit TuomiokirkkoBlockBuilder.cs:stä. Tallenna viisi kameraa eli oikovedoksen luovutus, matala viistokulma kiveykseen, tornin yläosa taivasta vasten, puisto sekä näkymä sillalta. Sisällytä kahdeksan sekunnin tasainen sivuttaisajo. Lukitse testiä varten vuosi 1911, klo 16.42, satunnaisuus ja välkkyvien lyhtyjen vaihe. Vältä oikean tallennuksen muuttamista.

Tee suoraan pelistä 1280×720 PNG-kuvat ilman HUDia sekä yksi HUDin kanssa. Aja märkyydet 0 / 0,65 / 1. Kirjaa kuvakulmat, laite, renderöintitapa ja ruutuajat. Tee tarkka käynnistyskomento. Jos grafiikkalaite ei ole käytettävissä, toimita testiajuri ja raportoi kuvavertailu avoimeksi. Älä käytä headless-ajoa GPU-tuloksena.
~~~

### P1 • Lavasta luovutus ensin

~~~text
Tee erillinen HandoverStudy.tscn ja C#-ohjain, joka käyttää nykyisen MarketStallInteractable-solmun mittoja. Rakenna yksinkertaiset tummat, vaaleat ja lämpimät muodot pelaajalle, myyjälle, paperille, santarmille, lyhdylle ja lehtipinoille. Luo oma Camera3D. Aseta pelaajan pää ruudun vasempaan kolmannekseen, paperi kohtaan 57 % / 69 %, myyjän kasvot oikeaan kolmannekseen ja vartija keskelle kauemmas. Varmista, etteivät lyhty ja kädet peitä kasvoja.

Kokeile pystysuuntaisia FOV-arvoja 46°, 50° ja 55° samalla kuvakorkeudella. Palauta kolme vertailukuvaa ja valitun kameran Transform3D. Mittaa yllä mainitut ankkurit Camera3D.UnprojectPosition-kutsulla. Älä siirrä oikean pelin NPC:tä tai muuta tehtävän logiikkaa.
~~~

### P2 • Vakauta tekselivarjostus

~~~text
Tarkasta shaders/texel_snapped_pbr.gdshader ja kaikki sitä käyttävät materiaalitehtaat. Tee testipiha, jossa on 1 m ruutu, pystysuora tiiliseinä, vino katto, pyöreä runko, yksi laatikko, liikkuva pistelamppu ja suuntavalo. Lisää debug-tilat UV-ruudukolle, siirtymän pituudelle, rajoittimeen osumiselle ja karheudelle. Oletustilassa niiden pitää olla pois käytöstä.

Tarkista Jacobin kaavat, laske tarvittavat derivaatat yhtenäisessä kontrollivirrassa ennen hajautuvia ehtoja, suojaa determinantti ja normalisointi. Käytä samaa texel_center_uv-arvoa yhteensopivissa kartoissa. Säilytä LIGHT_VERTEX näkymäavaruudessa. Vertaa 48 px/m rajaa 0,018 m, 64 px/m rajaa 0,014 m ja 32 px/m rajaa 0,026 m. Tarkista ettei pelkkä UV-asetus jätä liikkuvaa tekstuuria maailmaan. Älä muuta geometriaa tai jälkikäsittelyä.

Vertaa pysäytyskuvaa sekä 30 peräkkäistä ruutua kameran liikkuessa. Erottele tekstuurin alinäytteistys, varjokartan liike ja 2×2-derivaattaongelma kytkemällä yksi ominaisuus kerrallaan pois. Palauta pienin todennettu korjaus ja ilmoita testit, joilla et saanut virhettä toistumaan.
~~~

### P3 • Tee kivestä materiaalin vertailupinta

~~~text
Luo toistettava, siemenluvulla ohjattu GDScript-työkalu ja 192×192 albedo- ja roughness-pari 4×4 metrin kiveykselle 48 px/m. Käytä porrastettua ladontaa, 8–14 tekselin pituisia kiviä, vaihtelevia kulmia, tummia saumoja ja harvoja kuluneita reunoja. Yhdistä pinnan värin ja karheuden muodot, mutta älä kopioi kirkkautta suoraan karheudeksi. Varmista saumaton toisto myös kuvan rajoilla. Tuota toinen muunnelma.

Käytä suunnitelman karheusarvoja ja aidosti nousevaa smoothstep-väliä. Rajaa uusi märkyyskäytös kivimateriaaliin. Säilytä veden, villan, lasin ja puun materiaalit. Testaa R-vaihto sekä märkyydet 0 / 0,65 / 1 kylmässä valossa ja yhden kaasulampun alla. Hylkää versio, jos valkea yhtenäinen laikku peittää saumaverkoston tai kuiva pinta näyttää märältä. Toimita generaattori, PNG:t ja A/B-kuvat.
~~~

### P4 • Sovita pilvinen syyspäivä

~~~text
Tee nykyisestä ympäristöstä erillinen palautettava valoprofiili Overcast1642. Säilytä nykyinen profiili verrokkina. Pidä rakennukset ja kamerat paikoillaan. Käytä tämän suunnitelman B-arvoja aloituskokeena. Luo alkuperäinen kerroksellinen pilvitaivas, jossa vaalea pilviaukko on maamerkin takana. Pidä tornin ääriviiva näkyvissä ja katujen etäisyys kylmänharmaana. Säilytä varjoissa takkien ja kojun muodot.

Säädä taivas ja sumu ensin, sitten suunnattu valo, sitten yksi lähilyhty. Testaa shadow_normal_bias 0,65 ja katuvalon ShadowNormalBias 0,75 erillään värimuutoksista. Vertaile varjoaknea, irtoavia kosketusvarjoja ja kirkkaan lasin leikkautumista. Älä lisää koko kuvan sumennusta. Palauta saman kameran päiväprofiili ja alkuperäinen tunnelma sekä lopullinen asetustaulukko.
~~~

### P5 • Rakenna tunnistettavat ihmiset

~~~text
Tee kolme alkuperäistä modulaarista low-poly-hahmoa ja yhteinen hahmojen esikatselukohtaus. Pelaajalle lippalakki, korkea kaulus, kulunut tumma takki, vino nahkahihna ja laukku. Myyjälle lämpimämpi ruskea työtakki, esiliina, viikset ja käsineet. Vartijalle ryhdikäs laivastonsininen siluetti, vyö, napit ja selkeä päähine. Käsittele historiallinen univormu alustavana, kunnes lähde on vahvistettu.

Käytä mitattuja UV-saarekkeita 64 px/m, kasvojen tasomaisia muotoja ja peukalollisia käsiä. Tee lähiversiot ja kevyemmät taustaversiot. Käytä luurankoa tai nivelhierarkiaa, jossa kyynärpää, ranne, pää ja paperin kiinnityspiste voidaan animoida. Jos Blender on käytettävissä, toimita toistettava luontiskripti ja GLB-tiedostot. Muussa tapauksessa tee nivelletty Godot-kohtaus ja ilmoita puuttuvat viimeistelyvaiheet.

Kytke grafiikka erillisellä sovittimella nykyisten hahmojen visuaalisten osien tilalle. Älä poista törmäyksiä, ryhmiä, sensoreita, CameraPivot-solmua tai ensimmäisen persoonan piilotusta. Älä muuta PlayerController.cs:ää. Varmista, että vain yksi vartalo näkyy hahmoa kohti.
~~~

### P6 • Viimeistele koju ja ympäristö

~~~text
Korvaa MarketStallInteractable-solmun visuaaliset laatikot modulaarisella myyntipöydällä, taittuvalla kankaalla, puutuilla, köysillä, lyhtykehyksellä, lehtinipuilla, koreilla ja laatikoilla. Säilytä ContactNpc, nykyiset vuorovaikutukset ja toimivat törmäykset. Varaa myyjän käsille ja oikovedokselle esteetön tila P1-kamerasta.

Lisää kaksi erilaista syyspuuta, joilla on haarautuva runko ja epäsymmetriset lehtiryhmät. Tee sen jälkeen kolme kevyttä kaukojulkisivua peittämään maailman reuna. Älä sijoita Kauppatorin kupolikirkkoa Tuomiokirkontorille. Tarkista kiveyksen, seinien ja puiden 48 px/m. Ryhmittele toistot sijainnin ja materiaalin mukaan. Tarkista valmiista meshistä, että indeksoidut ja indeksoimattomat kolmiot säilyvät. Raportoi näkyvät kolmiot ja piirtokutsut ennen ja jälkeen.
~~~

### P7 • Kytke oikovedoksen luovutus peliin

~~~text
Lue ContactNpc.cs, PatrolGuard.cs, HudController.cs sekä EventBus- ja WorldState-rajapinnat. Toteuta P1-kuvaus ja P5-hahmot käyttävä 1,2 sekunnin luovutus. Käytä samaa onnistumisehtoa kuin nykyinen tehtävä. Yksi E-painallus saa tehdä vain yhden toimituksen ja yhden vartijatarkistuksen. Älä lisää kilpailevaa E-käsittelijää. Hahmojen ja paperin kiinnitysten aikajana on tuotantosuunnitelmassa.

Ratkaise 3,4 metrin vuorovaikutussäteen ja käsien todellisen ulottuvuuden ero. Huomioi pöydän ja kameran törmäykset. Tee lyhyt vaihtoehtoinen esitys, jos lähikuvaa ei saada esteettömäksi. Palauta kamera ja pelaajan hallinta keskeytyksessä. Testaa ensimmäinen ja kolmas persoona, E:n pohjassa pitäminen, kantaman raja, vartijan näkyvyys, jo suoritettu tehtävä ja uudelleenlataus. Raportoi lopullinen ProofDelivered-arvo ja vaikutus epäilyyn jokaisessa kokeessa.
~~~

### P8 • Elävöitä katutilaa

~~~text
Tarkista, ovatko HorseCartAmbient.cs ja TuomiokirkkoAudioAmbience.cs jo projektissa ja instansioituina. Lisää puuttuvat instanssit kerran nimettyinä alisolmuina. Luo kuusi liikkuvaa ohikulkijaa ja kaksi keskustelevaa paria. Käytä kevyitä taustamalleja, eri kävelyrytmejä ja pysähdyksiä. Pidä vartijan tärkeä katse ja luovutuspiste vapaina. Älä käytä taustahahmoille player- tai guard-ryhmää.

Varaa reitit kojun editse ja sillan yli. Testaa hevoskärryn pysähtyminen, molemmat sillanylitykset ja se, etteivät kärryt leikkaa väkijoukkoa. Lisää korkeintaan muutama tuulessa liikkuva paperi ja lehti. Käytä olemassa olevia joki-, tuuli- ja kelloääniä. Tarkista kellon yksi lyönti tasatunnilla. Mittaa näkymä ilman joukkoa sekä 6 ja 10 hahmolla.
~~~

### P9 • Viimeistele HUD ja ruutuajat

~~~text
Tee HudController.cs:n olemassa olevista tiedoista kompakti käyttöliittymä. Vasemmalle ylös paikka, vuosi ja kellonaika. Oikealle ylös pelialueen oma kartta ja suuntanuoli. Vasemmalle alas tehtävä ja peiterooli, oikealle alas epäily. Sijoita E-kehote paperin alapuolelle ja rajaa ruudun sisään. Käytä aktiivisen alueen oikeaa nimeä. Älä kopioi Kauppatorin katuja Tuomiokirkontorin karttaan tai piirrä valmista käyttöliittymää taustakuvaan.

Testaa 1280×720 ja 1920×1080. Aja alla oleva suorituskykymittaus. Jos 60 FPS alittuu, eristä kustannus poistamalla testissä vuorotellen paikalliset varjot, sumu, taustahahmot ja etäkoristeet. Korjaa mitattu pullonkaula. Älä laske renderöintiresoluutiota salaa. Toimita kuvat, ruutuaikataulukko ja avoimet poikkeamat.
~~~

### P10 • Rakenna varsinainen Kauppatori

~~~text
Lue ExpansionLoader.cs, moduuliskeemat ja aiemman alueen manifesti. Aloita erillisestä expansions/zone_kauppatori/-moduulista. Tarkista ensin vuoden 1911 katuverkko, rakennusten vaiheet, toritoiminta, ajolangat ja raitiotien reitti päivätyistä museo-, kartta- ja arkistolähteistä. Kirjaa lähde, vuosiluku, käyttöoikeus, havainto sekä tulkinnan epävarmuus. Jos tunnusta 3 ei voi vahvistaa, pidä se erillisenä valinnaisena konseptiversiona.

Tee ensimmäisessä työssä ainoastaan mittakaavallinen harmaamalli ja P1-kameran vastine. Sijoita kupoli vasemmalle, toririvit keskelle, myyntipöytä oikealle ja vaunu vapaalle kadulle. Vertaa siluetteja kuvaan. Älä korvaa vanhaa pääkohtausta. Tarkista, mitä lataaja oikeasti osaa ja miten käännetty C# ja PCK-sisältö erotetaan.

Kun harmaamalli on hyväksytty, toteuta erillisinä töinä ensin julkisivut ja kirkko, sitten torielämä, lopuksi vaunun kiskosidonnainen liike ja turvallinen pysähtyminen. Testaa molempien alueiden käynnistys ja siirtyminen ilman kaksoissignaaleja.
~~~

## 6. Hyväksymistesti ja dokumentointi

**Vertailu.** Rakenna julkaisuversio samalla laitteella, grafiikka-ajurilla, resoluutiolla, virransäästöasetuksella ja VSync-valinnalla. Mittaa ensin 1280×720, sitten erikseen 1920×1080. Aja ilman editorin upotettua näkymää. Lämmitä 15 s, aja 60 s ja toista kolme kertaa. Erota kylmäkäynnistys ja ensimmäinen shader-käännös omaksi mittauksekseen.

**Reitti.** 0–10 s katse kiveykseen sivuttaisliikkeessä. 10–20 s nosto torniin. 20–35 s kävely kojulle. 35–45 s luovutus ja vartijan reaktio. 45–60 s kääntyminen joukkoon ja kohti siltaa. Käytä samaa alkutilaa ja satunnaissiementä. Mittaa liikkuvalla kameralla myös lähimmän lyhdyn alla. Älä tallenna PNG-kuvia ajoitusmittauksen aikana.

**Raportti.** Kirjaa keskimääräinen FPS, ruutuajan mediaani, p95, p99, hitain ruutu, yli 16,67 ms kestäneiden ruutujen lukumäärä, piirtokutsut sekä näkyvät kolmiot. Jos tavoite on ehdoton 60 FPS, vain nolla ylitystä mitatussa jaksossa täyttää sen. P99 kertoo toistuvuudesta, ei takaa miniminopeutta. Aiemmassa lyhyessä 720p-kokeessa torilla nähtiin noin 96 FPS keskimäärin ja hidas 27,7 ms ruutu. Tee uusi lähtömittaus nykyisellä sisällöllä.

**Optimointijärjestys.** Profiloi ensin. Kokeile lähietäisyydelle kahta varjollista kaasulamppua, muille varjottomia valoja tai pelkkää emissioita. Säilytä yksi vahva heittovarjo luovutuksen kohdalla. Rajaa päällekkäiset valosäteet. Karsi erikseen etäisten hahmojen luurankopäivityksiä, julkisivujen takapintoja ja sumun kustannusta. Testaa jokainen muutos samalla reitillä. Jos ruutuajat eivät parane, peru muutos.

**Työvaiheen luovutuspohja**

~~~text
Versio ja työvaihe
Muutetut tiedostot
Käynnistys- ja testikomennot
Kameran nimi, kellonaika ja märkyys
A/B-kuvat ja päätös perusteluineen
Käännös, tuonti ja käynnistys
FPS, p99 ms, hitain ms, ylitykset
Tehtävä, E, V, R ja vartijan havainto
Avoimet virheet ja turvallinen palautus
Seuraavan työvaiheen yksi tavoite
~~~

**Ensimmäinen tavoite täyttyy**, kun paikallaan olevasta HUDittomasta kuvasta tunnistaa luovutuksen, myyjän ja tarkkailevan vartijan, sama toiminta onnistuu peliohjauksella ja ruutuajat on raportoitu. Vasta tämän jälkeen laajenna sama laatu koko kaupunginosaan.

## Viitteet työtilassa

- docs/00_CONSTITUTION.md, docs/01_ARCHITECTURE.md ja docs/CONTEXT_ANCHOR_48.md
- project.godot, ProjektAura.csproj ja shaders/texel_snapped_pbr.gdshader
- expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn
- expansions/zone_tuomiokirkko/scripts/TuomiokirkkoBlockBuilder.cs, ContactNpc.cs ja PatrolGuard.cs
- core_cs/Player/PlayerController.cs sekä ui/HudController.cs
- Käyttäjän Kauppatori-konseptikuva ja 24 sekunnin Tuomiokirkontori-pelivideo
