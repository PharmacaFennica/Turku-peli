# Projekti Aura | 18.12.2026 | P5 → P5.5

Vilho pyysi julkaisemaan P5:n ja siirtää P5.5:n Google Antigravitylle. P4.5 on yhdistetty main-haaraan (PR #3, `05ad69d141f11ac7e194986056beee311301b6a3`). P5 (`d566e22b7690e3b37a37dded851700cbce57d683`) sisältää hahmot ja näkyvän peiteasun. P5:n käsin tehtävä pelikatselmointi on vielä avoin.

**Seuraava työ on P5.5 Antigravityssä.** Hae origin ja tarkista puhdas työpuu. Aloita omalla haaralla P5:n sisältävästä mainista tai suoraan `origin/graphics/p5`:stä, jos yhdistäminen on kesken. Varmista, että mukana ovat `tools/visual_review/check_p5.gd` ja [P5-raportti](vaiheet/P5.md). Kirjaa todellinen lähtö-SHA. Lue AGENTS.md ja ADR-005–007 ennen muutoksia.

1. Varmista P5:n lähtötilanne. Aja Debug- ja ExportRelease-käännökset sekä check_p3, walk_p2, handoff_m0 ja check_p5. Tarkista C ja V molemmilla asuilla, E kojulla, J vedelle ja L valaistukselle. Hahmot näkee erikseen avaamalla FigureStudy.tscn ja painamalla F6. Varmista ulkoasun hyväksyntä ennen sijaintien korvaamista.
2. Varmenna lähteet ja tukipisteet. Käytä 1:1-mittaa, EPSG:3067-koordinaatteja double-tarkkuudella ja N2000-korkeutta erillään kerrostasoista. Vahvista Auransillan keskipiste E0/N0 lähteestä. X itään, Z etelään. Testaa muunnos molempiin suuntiin. Kirjaa puuttuva tieto avoimeksi.
3. Testaa harva 150 × 150 m ruudukko ja enintään 3 × 3 lähilataus. Tarkista pysyvät tunnisteet, kaksoiskappaleet, mäet, silta ja saumat. Säilytä toimiva vertailuympäristö. Huomaa veden paikalliset mitat [P4.5-raportissa](vaiheet/P4.5.md).
4. Kirjaa `docs/siirto/vaiheet/P5.5.md` ja päivitä tämä tiedosto. Luovuta Astralle tarkka haara ja commit, aineistotiedot, toistettavat testit ja avoimet kohdat. Astra tarkistaa sen jälkeen maaston, materiaalisaumat, näkymäakselit ja 720p-suorituskyvyn samoilta kameroilta.

Säilytä P1-kamera, liike, portaat, silta, P2.1-suodatus, P3-materiaalit ja M0-testit. WorldState hallitsee aikaa. P5:n märkyys 0,65 tuotti 118,80 FPS jäädytetyllä P0-reitillä. Vartijan asun lähdevarmennus, Windows-viennin käynnistys, P3:n kohinan arvio ja M0:n aiemmat havainnot ovat avoinna.

[P5 ja kuvat](vaiheet/P5.md) · [P4.5](vaiheet/P4.5.md) · [P4](vaiheet/P4.md) · [M0](vaiheet/M0.md) · [Vaiheiden työnjako](PELIPROJEKTI.md)
