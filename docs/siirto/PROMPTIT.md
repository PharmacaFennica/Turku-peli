# Kopioitavat keskustelunavaukset

## 1. Antigravity | ensimmäinen istunto M0

Toimi Projekti Auran tekniikkavastaavana. Käytä avattua P3-projektia. Lue juuren AGENTS.md ja docs/siirto/NYT.md, PELIPROJEKTI.md, TYONKULKU.md ja vaiheet/P3.md sekä niiden osoittamat ADR:t. Tarkista koodi itse. Aiemman keskustelun muistia ei tarvita. Kerro ensin lyhyesti mikä toimii, mikä on tavoite ja mikä on puuttuva toteutus. Tarkista Git, työpuu ja lähtöversio. Älä julkaise aineistoa verkkoon.

Tee vain M0. Aja lähtökäännös, check_p3.gd ja walk_p2.gd. Lisää erillinen toistettava testi tiedostoon tools/visual_review/handoff_m0.gd. Sallitut muutokset ovat testiskripti, sen mahdollinen uid ja docs/siirto-raportointi. Älä muuta pelikoodia, pääskeneä, grafiikkaa, kellonaikaa pysyvästi, lisäosia tai P3:n referenssitiedostoja.

Käytä oikeaa pääskeneä ja tee kumpikin haara erillisessä prosessissa. Pysäytä automaattinen partio, jäädytä tahaton liike ja käytä oikeaa fysiikkamaailmaa. Aseta pelaaja kontaktin lähelle esteettömässä paikassa. Anna fysiikan päivittyä, varmista havaintotulos anturilla ja odota kehotetta. Kokeile ensin E säteen ulkopuolella. Testaa vartija käännettynä pois sekä katse pelaajaan. Syötä E painallus ja vapautus oikeaa syötepolkua pitkin. Tarkista ProofDelivered, tavoite, kehotteen poisto, todisteen tunniste ja lukumäärä, epäilyksen ja kansion muutokset. Mittaa välittömät vaikutukset ennen epäilyksen luonnollista vähenemistä. Varmista ettei toinen E tee mitään. Älä käytä F9:ää tai käyttäjän tallennusta. Tulosta yksiselitteiset PASS/FAIL-rivit ja virhekoodi epäonnistuessa. Jos todellinen toiminta ja suunnitelma eroavat, raportoi se ilman pelilogiikan korjausta.

Kirjoita docs/siirto/vaiheet/M0.md pohjan mukaan ja päivitä NYT.md. Ilmoita diff, toteutuneet testit ja avoimet kohdat. Valmistele seuraava luovutus Astraan P4:ää varten. Älä aloita P4:ää tai M1:tä tässä istunnossa.

## 2. Mekaniikkatoteuttaja | myöhempi M1, vain erillisellä toimeksiannolla

Lue nykyinen luovutus ja M0-tulokset. Suunnittele pienin mahdollinen ratkaisu, jolla jo syntyneen oikovedoksen haaran voi suorittaa loppuun. Käytä pysyviä vaihetunnisteita. Ehdota kahta väliaikaista, siirrettävää poistumisaluetta ja määrittele, mikä lasketaan sillan ylitykseksi ja mikä rantaan paluuksi. Väärä alue, väärä lähestymissuunta tai käynti ennen luovutusta ei saa päättää tehtävää. Suorituksen ja seurausten tulee tapahtua vain kerran. Älä johda haaraa näytettävästä tekstistä, myöhemmästä epäilysarvosta tai pelkästä todisteen puuttumisesta. Kuvaa tarve rajapinta- ja tallennusmuutoksille ennen suojattujen tiedostojen muuttamista. Älä keksi palkkiota tai historiallisia koordinaatteja. Aja M0 sekä uuden tehtävän testit. Palauta raportti ja tarkka visuaalinen toimeksianto.

## 3. Orkestroija | riippumaton katselmus

Lue NYT.md, vaiheraportti ja lähtöcommitin jälkeinen diff. Älä muokkaa tiedostoja tämän katselmuksen aikana. Tarkista hyväksymisehdot, alkuperäinen toteutus ja oikeat testilokit. Etsi väärä työversio, toistuva tapahtuma, kadonnut tilaus, tilan katoaminen, tekstistä päätelty pelitila, renderöintimuutos, salainen riippuvuus ja kesken jäänyt migraatio. Erottele estävät virheet, tärkeät havainnot ja hyväksyttävät puutteet. Merkitse jokaisesta todiste sekä toistotapa. Anna lopuksi suositus omistajalle.

## 4. Paluu ChatGPT Astraan | P4

Olet Projekti Auran tekninen taiteilija. Käytä viimeisintä toimitettua versiota ja sen tunnistetta. Lue AGENTS.md, docs/siirto/NYT.md ja viimeisin raportti. Varmista M0:n ja muiden hyväksyttyjen mekaniikkojen säilyminen. Jos uusi versio on liitteenä, älä palauta vanhaa P3-koodia. Lue docs/Aura1911_Astra.md:n P4 suhteessa uudempaan ADR-006:een. Tee vain palautettava Overcast1642-valoprofiili ja saman kameran vertailut. Pidä alkuperäinen A ja nykyinen B vertailtavina. Yksi ympäristöohjain, WorldState ainoana kellona, todellinen WorldTimeTick(int year, int hour, int minute). Ei P5.5-geodata- tai pelilogiikkamuutoksia. Tarkista lämpimän lampun ja kylmän taivaan kontrasti, tumman takin luettavuus, tornin siluetti, kiveyksen kiilto ja liikkeen vakaus. Vertaa ennen ja jälkeen samalla 720p-reitillä, kerro mitä et voinut mitata. Päivitä raportti ja NYT.md. Anna yksi seuraava tehtävä paluuseen Antigravityyn.

## 5. Yleinen siirtoviesti kumpaankin suuntaan

Työversio [commit / ZIP ja SHA-256]. Viimeisin raportti [polku]. Jatka vain vaihetta [tunnus]. Pelaajan pitäisi [havaittava tulos]. Saat muokata [polut]. Säilytä [rajapinnat, hyväksytyt käyttäytymiset ja grafiikka]. Vertaa [lähtötulos/kuvat]. Hyväksyminen edellyttää [tarkat testit]. Raportoi poikkeamat, päivitä NYT.md ja vaiheraportti, anna toimituksen tunniste. Älä päättele uusia hyväksyntöjä edellisen mallin ehdotuksista.
