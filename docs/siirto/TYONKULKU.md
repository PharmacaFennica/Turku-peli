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
