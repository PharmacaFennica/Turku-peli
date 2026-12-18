# Projekti Aura | työohje molemmille ympäristöille

Lue aina ensin docs/siirto/NYT.md. Se kertoo aktiivisen vaiheen ja vastuun. Lue sen jälkeen docs/siirto/PELIPROJEKTI.md, docs/siirto/TYONKULKU.md ja viimeisin vaiheraportti. Valmiit aloitukset ovat docs/siirto/PROMPTIT.md. Varmista, että työjuuressa ovat project.godot ja ProjektAura.csproj. Älä työskentele P3_clean-, testi- tai ZIP-kopioissa vahingossa.

- Vastaa suomeksi. Säilytä nykyinen englanninkielinen koodin nimeäminen, UTF-8 ja suomalaiset erikoismerkit. Älä koodaa tiedostoja uudelleen terminaalin virheellisen tekstinäytön perusteella.
- Käyttäjän uusin päätös ohjaa. Lue docs/00_CONSTITUTION.md, docs/ADR_LOG.md ja docs/CONTEXT_ANCHOR_48.md. Tarkista toiminta aina koodista ja skeneistä. Vanha prompti tai tavoitekuva ei todista toteutusta. Nosta ristiriidat näkyviin.
- Yksi kirjoittaja kerrallaan, yksi rajattu työ kerrallaan. Antigravity vastaa mekaniikasta, Astra ulkoasusta. Suunnittelija ja katselmoija voivat lukea samaa versiota. Älä aloita seuraavaa vaihetta ilman toimeksiantoa.
- Suojaa EventBus.cs, WorldState.cs ja PlayerController.cs. Niiden muutokset vaativat omistajan nimenomaisen tehtävärajauksen. Älä muuta pääskeneä, renderöintiprofiilia, tallennusmuotoa, lisäosia tai julkisia sopimuksia muun työn sivutuotteena.
- Älä korvaa nykyistä peliä pohjaprojektilla. Godot 4.8 .NET, net10.0, Forward+, yhteinen C#-ydin, alueet expansions-kansiossa. Ei uusia pakollisia ulkoisia riippuvuuksia ilman hyväksyttyä tarvetta ja testiä.
- Vertaa muutoksia lähtöversioon. Säilytä käyttäjän keskeneräinen työ. Älä julkaise aineistoa tai lähetä projektia etäpalveluun. Tallenna vaiheraportti ja päivitä NYT.md ennen luovutusta. Erottele mitattu, arvioitu, kesken ja testaamatta.
- Tämän paketin alkuperäinen P3 on testattava ehdokas. P3:n käyttäjähyväksyntä, ulkoiset työkalut ja Windows-vienti ovat avoinna. Älä merkitse niitä valmiiksi ilman näyttöä.
