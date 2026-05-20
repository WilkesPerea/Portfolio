# Testscenario’s – Shaw.ll

Deze testscenario’s zijn gebaseerd op het vernieuwde testplan en de nieuwe user stories (US‑01 t/m US‑05).  
Per user story is een hoofdscenario en minimaal twee alternatieve scenario’s uitgewerkt.

---

## Scenario 1 – Menu bekijken (US‑01)

### Hoofdscenario
Given: de bezoeker bevindt zich op de homepage  
When: de bezoeker op “Menu” klikt  
Then: wordt de menupagina geladen en worden alle gerechten correct weergegeven

### Alternatief A – Menu laadt niet
Given: de bezoeker klikt op “Menu”  
When: de menu‑data niet beschikbaar is  
Then: ziet de bezoeker een foutmelding of fallback‑tekst

### Alternatief B – Onvolledige gerechten
Given: de menupagina wordt geladen  
:When: één of meerdere gerechten missen informatie (bijv. prijs of categorie)  
Then: toont de pagina een veilige fallback zonder fouten

---

## Scenario 2 – Navigatie via navbar (US‑02)

### Hoofdscenario
Given: de bezoeker bevindt zich op een willekeurige pagina  
When: de bezoeker op een knop in de navbar klikt  
Then: wordt de juiste pagina geladen

### Alternatief A – Navbar werkt niet op mobiel
Given: de bezoeker gebruikt een smartphone  
When: het hamburgermenu wordt geopend  
Then: moeten alle knoppen zichtbaar en klikbaar zijn

### Alternatief B – Verkeerde pagina geladen
Given: de bezoeker klikt op “Openingstijden”  
When: de router verkeerd is ingesteld  
Then: wordt een foutpagina of verkeerde pagina geladen

---

## Scenario 3 – Contact opnemen (US‑03)

### Hoofdscenario
Given: de bezoeker vult alle velden correct in op de contactpagina  
When: de bezoeker op “Verstuur” klikt  
Then: wordt het bericht verzonden of opgeslagen en verschijnt een bevestiging

### Alternatief A – Ongeldige invoer
Given: één of meerdere velden zijn leeg of ongeldig  
When: de bezoeker op “Verstuur” klikt  
Then: verschijnt een foutmelding bij de betreffende velden

### Alternatief B – Serverfout
Given: de bezoeker vult alles correct in  
When: de server faalt bij het opslaan  
Then: ziet de bezoeker een foutmelding: “Bericht kon niet worden verzonden”

---

## Scenario 4 – Openingstijden bekijken (US‑04)

### Hoofdscenario
Given: de bezoeker opent de pagina “Openingstijden”  
When: de pagina wordt geladen  
Then: ziet de bezoeker de openingstijden per dag

### Alternatief A – Openingstijden ontbreken
Given: de pagina wordt geladen  
When: de JSON met openingstijden leeg is  
Then: toont de pagina een melding: “Openingstijden niet beschikbaar”

### Alternatief B – Ongeldige tijden
Given: de openingstijden bevatten ongeldige waarden (bijv. 25:61)  
When: de pagina wordt geladen  
Then: toont de pagina een foutmelding of fallback‑tekst

---

## Scenario 5 – Soort eten zien op de homepage (US‑05)

### Hoofdscenario
Given: de bezoeker opent de homepage  
When: de pagina volledig geladen is  
Then: ziet de bezoeker direct welk type eten het restaurant serveert (bijv. Midden‑Oosters)

### Alternatief A – Afbeeldingen laden niet
Given: de homepage wordt geladen  
When de hero‑afbeelding niet beschikbaar is  
Then: toont de pagina een fallback‑afbeelding of neutrale achtergrond

### Alternatief B – Tekst ontbreekt
Given; de homepage wordt geladen  
When: de tagline of beschrijving ontbreekt  
Then: toont de pagina een standaardtekst zoals “Welkom bij Shaw.ll”

---

## Scenario 6 – Flow tussen meerdere user stories (vereist voor 4 punten)

### Hoofdscenario
Given: de bezoeker start op de homepage  
When: de bezoeker via de navbar naar Menu gaat  
And: daarna naar Contact  
Then: werkt de volledige flow zonder fouten

### Alternatief A – Flow breekt
Given: de bezoeker navigeert van Menu naar Contact  
When: de router faalt  
Then: verschijnt een foutpagina

### Alternatief B – Data mismatch
Given: de bezoeker bekijkt gerechten op de menupagina  
When: de contactpagina laadt met verkeerde of ontbrekende data  
Then: toont de pagina een foutmelding of standaardwaarden
