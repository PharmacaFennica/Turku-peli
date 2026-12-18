# Aloita tästä | 18.12.2026 | M0 → P4

**Tila** M0 toteutettu ja automaattisesti todennettu Linux + Godot 4.8 .NET 10 -ympäristössä `origin/main` (`cf2a42a`) -pohjan päällä; omistajan yhdistäminen `main`-haaraan, lopullinen hyväksyntä sekä Radeon 740M / Windows -ajot vielä avoinna. Pelikoodia ei ole muutettu. M0:n regressiotestit tarkistavat molemmat oikovedoksen luovutushaarat.

**Lähtö** Alkuperäinen `Aura_P3.zip` (145 tiedostoa, SHA-256 `9863C11AEC289D1077844506E5B0D4B43C812F712EE38AFCA6D1D8DA97282E2E`). Siirtopaketti `Aura_P3_Antigravity.zip` (165 tiedostoa, SHA-256 `a8d7393d50931c622e6a97c7ecdec4eff9813278121bfea5db738a6bbe160356`, tallessa Git-commitissa `c47995a`). GitHubin kanoninen `origin/main`-lähtöpohja: `cf2a42a349119fc1056f17c53bc71d344db085a7` (`cf2a42a`, paikallinen tagi `v0.3.0-p3`; sisältää 165 P3-tiedostoa + `Aura_P3_Kasikirja.md` + 5 `.uid`-tiedostoa, ilman juuren `Aura_P3_Antigravity.zip`-tiedostoa). M0-työhaara `mechanics/m0` (synkronoitu `origin/mechanics/m0`-haaraan).

**Seuraava kirjoittaja** ChatGPT Astra (suositeltu haara `graphics/p4` sen jälkeen, kun omistaja on yhdistänyt `mechanics/m0`:n `main`-haaraan). Yksi tehtävä: **P4 — Pilvinen syyspäivä 16:42** (`Overcast1642`-valoprofiili `ADR-006`:n ja `docs/Aura1911_Astra.md`:n mukaan, yksi ympäristöohjain, `WorldState` ainoana kellona `WorldTimeTick`-signaalilla, A/B-vertailut, GPU-lisä ≤ 0,8 ms 720p). Älä aloita P5.5-geodataa tai muuta pelilogiikkaa.

**Lukittu** P1-liike ja kuvakulmat, portaiden ja sillan läpäisy (`walk_p2.gd`), P2.1-suodatus, P3:n kolmen kartan sopimus (`check_p3.gd`), M0:n luovutuksen regressiotesti (`tools/visual_review/handoff_m0.gd`), 1:1 ja geodatan ajoitus P5.5:een. Säilytä `docs/siirto/P3/perf.json` ja `docs/siirto/P3/w065_hud.png` sekä P3-vertailukuvat.

**Testitulokset (M0, Linux x86_64, Godot 4.8-stable Mono, .NET 10.0.115)** `dotnet build` (Debug) ja `dotnet build -c ExportRelease` 0 virhettä/varoitusta; `--headless --import` OK; `check_p3.gd` 14/14 PASS; `walk_p2.gd` 16/16 true; `handoff_m0.gd` läpäisi sekä `unseen`- että `seen`-haaran erillisissä prosesseissa (`PASS [suite] all handoff branches verified`), mukaan lukien kantaman ulkopuolinen `E`, välitön mittaus ja toisen `E`:n estyminen. Tarkemmat luvut ja koodihavainnot: `vaiheet/M0.md`.

**Avoin** Omistajan arvio P3:n kiillosta ja lähikohinasta, Radeon 740M GPU -ajo (`compare_p3.gd`, `review.gd`), P3-työkalujen latauspäätös, todellinen Windows-vientikoe, lähdeaineistojen tarkistus, M1-poistumisalueet, tallennuksen lataus ja näkyvät asut (P5). Kampanjavuosia ei lukittu. Tekstikoodaus tarkistettu (kaikki 67 tekstitiedostoa kelvollista UTF-8:aa ilman BOM:ää tai mojibakea; sekalainen CRLF/LF).

**Viimeisin raportti** `vaiheet/M0.md`. Kirjaa jokaisessa vaihdossa päivä, lähtöcommit, omistaja, toteutettu muutos, tulokset, avoimet riskit, sallitut polut ja täsmälleen yksi seuraava tehtävä.
