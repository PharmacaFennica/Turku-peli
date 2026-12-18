# ADR-006 | P3:n työkalurekisteri 18.12.2026

Ulkoisia paketteja ei ole toimitettu tässä ZIPissä. GitHubin lataus aikakatkaistiin ja NuGet palautti NU1301-yhteysvirheen. Merkitse julkaisu, SHA-256, lisenssi ja vientitestin tulos ennen hyväksyntää. P3 toimii ilman näitä riippuvuuksia.

- Material Maker, erillinen tuotantotyökalu. https://github.com/RodZill4/material-maker/releases . Ei asennettu. Korvaava generaattori tools/Granite.gd. PNG-vientisopimus docs/P3.md.
- Debug Draw 3D. https://github.com/DmitriySalnikov/godot_debug_draw_3d/releases . Ei asennettu. Kokeile kompatibelin julkaisun addons-kansiota erillisessä kehityskopiossa. F7-loki kertoo käytetäänkö DebugDraw3D-singletonin draw_line-metodia vai Godotin ImmediateMesh-varapiirtoa. Jälkimmäinen testattu. Asetukset tarkistetaan ajonaikaisesti. Vie peli puhtaasta lähteestä ilman debug-lisäosaa. Peru kokeilu poistamalla kopion lisäosa.
- GdUnit4Net. https://www.nuget.org/packages/gdUnit4.api/5.0.0 ja https://www.nuget.org/packages/gdUnit4.test.adapter/3.2.0 . Valinnainen Debug-kokeilu, ei ladattu eikä ajettu. Aseta GODOT_BIN .NET-editorin polkuun ja kokeile dotnet test ProjektAura.csproj -c Debug -p:AuraTests=true. Testi tools/addon_tests/GraniteTests.cs tarkistaa karttojen mitat ja mipmapit. Palaa tavalliseen käännökseen dotnet build -komennolla. Godotin oma check_p3.gd toimii erikseen.
- Sky3D, Terrain3D ja Phantom Camera eivät ole tässä vaiheessa mukana.
