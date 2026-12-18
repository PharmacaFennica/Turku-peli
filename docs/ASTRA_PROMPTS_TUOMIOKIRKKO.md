# Valmiit GPT-6.3 Astra (Keskitaso) -promptit tälle projektille

Testaa ensin projekti Godot 4.8:ssa (F5). Syötä sen jälkeen tämä .zip (tai halutut tiedostot)
GPT-6.3 Astralle Keskitasolla yksi työpaketti / keskustelu kerrallaan.

---

## PROMPTI A: Turun tuomiokirkon ja Vanhan Akatemiatalon alustavat grafiikat
> Liitä keskusteluun: `docs/CONTEXT_ANCHOR_48.md` + `expansions/zone_tuomiokirkko/scripts/TuomiokirkkoBlockBuilder.cs` + `shaders/texel_snapped_pbr.gdshader`

```markdown
[ROOLI]
Toimit Projekti Auran teknisenä taiteilijana ja Godot 4.8 C# -insinöörinä.

[TEHTÄVÄ]
Korvaa `TuomiokirkkoBlockBuilder.cs`-tiedoston `BuildTurkuCathedral()`- ja `BuildOldAcademyBuilding()`-metodien alustavat laatikot rikkaammalla, historiallisesti tunnistettavalla low-poly-arkkitehtuurilla vuoden 1911 Turusta:
1. Turun tuomiokirkko: suippokaariset goottilaiset ikkunasyvennykset (tummat, heijastavat lasit tekseliruudukossa), porrastetut tukipilarit, pääportaalin kaari, kellotaulu länsitornissa (synkronoituna WorldStateen tai maalatulla tekstuurilla) sekä Engelin suunnitteleman kuparitornin lyhtyosa ja risti.
2. Vanha Akatemiatalo: uusklassiset pylväät, päätykolmio ja symmetriset ikkunarivit.
3. Kaikki uudet pinnat käyttävät `res://shaders/texel_snapped_pbr.gdshader`-materiaalia (48 px/m tai 32 px/m, ei normal-karttoja).

KIELTOALUEET:
- Älä muuta `EventBus.cs`, `WorldState.cs` tai `PlayerController.cs` -tiedostoja.
- Pidä jokainen rakennus omassa nimetyssä alisolmussaan ja varmista, ettei ruudunpäivitys laske alle 60 FPS.

[PALAUTUSMUOTO]
1. Päivitetty `TuomiokirkkoBlockBuilder.cs` (tai erilliset `CathedralMeshFactory.cs` ja `AcademyMeshFactory.cs`).
2. Tarvittavat uudet 64×64 pixel-art-tekstuurigenerointiskriptit (esim. goottilainen ikkuna ja kellotaulu) ilman normal-karttoja.
```

---

## PROMPTI B: Kaupunkielämä Tuomiokirkontorille (Hevoskärry, jalankulkijat ja 3D-ääni)
> Liitä keskusteluun: `docs/CONTEXT_ANCHOR_48.md` + `core_cs/Autoloads/EventBus.cs`

```markdown
[ROOLI]
Toimit Projekti Auran pelimekaniikka- ja ympäristöinsinöörinä (Godot 4.8 C# .NET 10).

[TEHTÄVÄ]
Luo kaksi itsenäistä, modulaarista lisäskriptiä kansioon `expansions/zone_tuomiokirkko/scripts/`:
1. `HorseCartAmbient.cs`: Low-poly hevoskärry, joka kulkee silmukassa Uudenmaankatua pitkin Tuomiokirkkosillan yli, pysähtyy jos pelaaja seisoo edessä ja sisältää pienen lyhdyn (`OmniLight3D`).
2. `TuomiokirkkoAudioAmbience.cs`: Kerrostettu 3D-äänimaisema (Aurajoen loiske sillan alla, syystuuli puistossa, etäinen kirkonkellon lyönti tasatunnein `EventBus.WorldTimeTick`-signaalista) käyttäen `AudioStreamPlayer3D`-solmuja.

KIELTOALUEET:
- Älä riko olemassa olevaa `TuomiokirkkoMain.tscn`-rakennetta; anna 3 rivin kutsu, jolla skriptit lisätään `TuomiokirkkoBlockBuilder.cs`:n `_Ready()`-metodiin.
```

---

## PROMPTI C: Visuaalinen QA (Syötä 10 s pelivideo Godot 4.8:sta + konseptikuva GPT-6.3 Astralle)
> Liitä keskusteluun: `docs/CONTEXT_ANCHOR_48.md` + `shaders/texel_snapped_pbr.gdshader` + 10 s videotallenne omasta pelistäsi + Turku 1911 -konseptikuva.

```markdown
[ROOLI]
Toimit Projekti Auran taiteellisena johtajana ja Skarven-shader-kriitikkona.

[TEHTÄVÄ]
Katso liitetty pelivideo Tuomiokirkontorilta ja vertaa sitä tavoitekonseptikuvaan.
Listaa VAIN konkreettiset korjaukset:
1. Tekselivarjostuksen eheys: onko mukulakivissä tai kirkon tornissa varjojen uimista (shimmering) tai 2×2-reunavälkyntää? Anna tarkat uudet arvot `max_snap_offset`- ja `shadow_normal_bias`-parametreille.
2. Kontrasti ja kaksivärinen valo: painuvatko varjot tarpeeksi syvään mustaan, ja erottuvatko lämpimät kaasulamput kylmää syystaivasta vasten?
3. Tekselitiheys: ovatko puut, kirkko, mukulakivet ja hahmot samassa pikselimittakaavassa?

Anna enintään 5 priorisoitua korjausta suoraan koodi- tai parametriarvoina.
```
