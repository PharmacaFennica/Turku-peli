# 00_CONSTITUTION.md — PROJEKTI AURA (TURKU 1899–1917)

## 1. Ydinvisio
Historiallinen vakoilu-, vastarinta- ja kaupunkisimulaattori vuosien 1899–1917 Turussa.
Ensimmäinen pelattava moduuli: **Turun tuomiokirkon alue (1911)** — Unikankare, Tuomiokirkontori,
Vanha Akatemiatalo, Tuomiokirkkopuisto, Aurajoki ja Tuomiokirkkosilta.

## 2. Visuaalinen lukitus (Skarven-tekselivarjostus × Turku 1911)
- Renderöinti: Godot 4.8 Forward+, HD-natiiviresoluutio, MSAA 4x, **EI TAA:ta**.
- Tekselitiheys: 48 px/m (rakennukset/maa), 64 px/m (hahmot/lähirekvisiitta). Nearest/Point-suodatus, ei mipmappeja paitsi P2.1/P3-kiveyksen albedo-, roughness- ja märkyysmaskeissa etäisyyssuodatusta varten, häviötön tuonti.
- Materiaalit: Albedo + korkeakontrastinen Roughness. **EI normal-karttoja.**
- Shader: `res://shaders/texel_snapped_pbr.gdshader` (`LIGHT_VERTEX` + `NORMAL` tekselinapsautus + `world_wetness`).
- Valaistus: Kylmä syksyinen syaani/liuskekivitaivas + syvät mustat varjot (Hard Shadows) + lämpimät meripihkaiset kaasu- ja öljylamput. AgX tonemapping, P4:n Radeon 740M -profiili käyttää tavallista sumua (ADR-006).

## 3. Pyhät arkkitehtuurisäännöt
1. Modulaarinen laajennettavuus: Uudet kaupunginosat pakataan omiin `.pck`-moduuleihin (`expansions/`).
2. Kaikki järjestelmäkommunikaatio kulkee `EventBus.cs`:n kautta.
3. Ydinlogiikka on C# (.NET 10); sisältö on datapohjaista JSONia ja modulaarisia skenejä.
