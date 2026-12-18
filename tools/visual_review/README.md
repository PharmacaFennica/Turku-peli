# P0 • Tuomiokirkontorin vertailu

Aja PowerShellissä projektin juuresta Godot 4.8 .NET -versiolla. Muuta ensimmäinen rivi oman Godot-ohjelmasi poluksi, jos ohjelma on muualla. Esimerkki käyttää työtilan paikallista asennusta.

~~~powershell
$godot = (Resolve-Path '..\engine\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64_console.exe').Path
dotnet build ProjektAura.csproj
& $godot --headless --import
& $godot --disable-vsync --resolution 1280x720 --script res://tools/visual_review/review.gd
~~~

Kuvat ja mittausdata menevät aikaleimattuun kansioon pelin käyttäjähakemistossa. Ohjelma tulostaa polun. Voit valita oman uuden kansion lisäämällä viimeiseen komentoon esimerkiksi seuraavat argumentit.

~~~text
-- --out=../P0_oma_ajo
~~~

Sama tuloskansio korvaa aiemmat samannimiset kuvat ja raportit. Älä käytä varsinaisessa testissä headless- tai fixed-fps-valitsinta. Tavallinen F5 avaa edelleen pelin.

## Vakiointi

Testi käynnistää oikean pääkohtauksen erillisessä prosessissa. Se ei kutsu tallennusta. Pelaaja asetetaan kojulle ja tapahtumakehote saa päivittyä. Luovutusta ei suoriteta. Kärry, vartija, kello ja pelikohtaus pysäytetään. Seitsemän lyhdyn energia lukitaan perusarvoon eli välkkeen nollakohtaan. Oletus on väliversion käynnistysprofiili B. Aika on 1911 klo 16.42, satunnaissiemen 19111642. Kuvien välinen täydellinen bittivastaavuus ei ole taattu esimerkiksi volyymisumun vuoksi.

Jokainen märkyys w000, w065 ja w100 tuottaa viisi kuvaa. Oikovedoksen lähestyminen, matala kiveys, tornin huippu, puisto ja näkymä sillalta. Lisäksi w065_hud.png sisältää HUDin. PNG-kuvien tallennus jää ajoituksen ulkopuolelle. Kuvauskoordinaatit löytyvät report.json-tiedostosta. Sivuttaisajo kulkee 8 m kahdeksassa sekunnissa kullakin märkyydellä. frames.csv sisältää ruutuvälit mikrosekunteina. Ne mittaavat koko renderöintisilmukan seinäkelloaikaa, eivät pelkkää GPU-aikaa.

## Lähtötaso 17.12.2026

Godot 4.8 .NET, Debug-käännös, Forward+, Vulkan, Radeon 740M, 1280 × 720, VSync pois. Ajo suoritettiin erillisessä peli-ikkunassa. Yksi mittaus per märkyys.

| Märkyys | FPS | p99 ms | hitain ms | yli 16,67 ms |
|---|---:|---:|---:|---:|
| 0 | 96,56 | 13,574 | 15,024 | 0 / 773 |
| 0,65 | 96,99 | 14,342 | 23,799 | 4 / 776 |
| 1 | 95,29 | 14,379 | 24,254 | 1 / 763 |

Ehdoton 60 FPS ei täyttynyt. Älä päättele kolmesta ajosta märkyyden aiheuttaneen yksittäisiä hitaita ruutuja. Toista liikkuvan pelin pitkä testi erikseen docs/Aura1911_Astra.md:n kohdan 6 mukaan ennen P5.5-vaihetta.

## P1 seuraavassa keskustelussa

Liitä docs/CONTEXT_ANCHOR_48.md, docs/Aura1911_Astra.md, konseptikuva sekä w065_handover.png ja w065_hud.png. Käytä suunnitelman yhteistä ohjetta ja P1-promptia. Säilytä tämä P0-ajo ennallaan. Testaa erillisen kohtaamiskameran FOV 46°, 50° ja 55°.
