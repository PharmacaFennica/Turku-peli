# 01_ARCHITECTURE.md — Modulaarinen aloitusrakenne (Tuomiokirkko -> Koko Turku)

## Nykyinen aktiivinen moduuli
- `expansions/zone_tuomiokirkko/` (Ankkurialue: Turun tuomiokirkko, Tuomiokirkontori, Vanha Akatemiatalo, Aurajoki & Tuomiokirkkosilta).
- Kaikki arkkitehtuuri on rakennettu nimettyinä alisolmuina (`CathedralLandmark`, `OldAcademyBlock`, `TuomiokirkontoriPlaza`, `ParkAndAurajoki`, `MarketStallInteractable`, `GendarmePatrol`), jotta GPT-6.3 Astra voi korvata ne pala kerrallaan yksityiskohtaisilla 3D-malleilla (`.glb` / `.tscn`) rikkomatta pelilogiikkaa.

## Tulevat .pck-laajennusmoduulit
1. `zone_kauppatori` (Kauppatori, Hamburger Börs, raitiovaunu #3, ortodoksinen kirkko)
2. `zone_aurajoki_satama` (Auransilta, satamalaiturit, telakat, salakuljetus)
3. `zone_portsa_kakola` (Portsan puutalopihat, maanalaiset kirjapainot, Kakolan vankila)
4. `zone_ruissalo_airisto` (Saaristoveneet, huvilat, talven jäätiet, jääkärietapit)
