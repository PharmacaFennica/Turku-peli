# Projekti Aura | 18.12.2026 | P4 katselmoitavana

Omistaja Vilho hyväksyi Antigravityn M0:n (`175ff69`). Se on yhdistetty GitHubin main-haaraan. P3-tagi `v0.3.0-p3` osoittaa versioon `cf2a42a349119fc1056f17c53bc71d344db085a7`.

Astra toteutti haarassa `graphics/p4` lähtöcommitin `66e4782c6a3d7aeb914be7f663dda58e9a9131ae` päälle kiinteän Overcast1642-valoprofiilin. Käynnistys näyttää P4:n. L vaihtaa järjestyksessä P4 → A → B → P4. A on skenen alkuperäinen valo, B on P3:n oletus. WorldState hallitsee aikaa. P4 ei vaihtele kellon mukana.

[Raportti ja toisto-ohje](vaiheet/P4.md) · [Kuvat ja mittaukset](P4/) · [M0:n havainnot](vaiheet/M0.md)

Windows, Godot 4.8 .NET, Radeon 740M, Forward+, 720p. Debug ja ExportRelease kääntyivät puhtaasti. Materiaalit 14/14, reitit 16/16 ja M0:n molemmat haarat läpäisty. Märkyydellä 0,65 liikkuva kamera antoi 93,66 → 114,57 FPS. Kahdessa kiinteässä näkymässä GPU-mediaani alitti B:n. P4:n kolmessa ajossa 3/2818 ruutua ylitti 16,67 ms.

**Seuraava tehtävä** on Vilhon P4-katselmointi. Vertaa L:llä tornia, siltaa ja kojun lyhtyä sekä liiku märällä kadulla. Kirjaa hyväksyntä tai rajattu korjaustarve vain tähän tiedostoon ja vaiheraporttiin. Ei yhdistämistä eikä uutta vaihetta ennen päätöstä.

Säilytä P1-kamera, liike, portaat, silta, P2.1-suodatus, P3-materiaalit ja M0-testit. P3:n kiillon ja kohinan omistaja-arvio, Windows-vienti, lisäosapäätökset ja M0:n aiemmat avoimet havainnot säilyvät. P4.5, P5 ja P5.5 ovat aloittamatta.
