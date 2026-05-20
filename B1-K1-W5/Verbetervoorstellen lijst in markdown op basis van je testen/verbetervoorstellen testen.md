# Verbetervoorstellen – Shaw.ll Website

Deze verbetervoorstellen zijn gebaseerd op het vernieuwde testrapport van Shaw.ll.  
De belangrijkste problemen die tijdens het testen naar voren kwamen zijn:

- De mobiele versie werkt niet, behalve de navbar  
- Er is geen database of backend, waardoor alle formulieren falen  
- Sommige pagina’s missen visuele feedback of duidelijke foutmeldingen  
- De gebruikersflow is niet altijd logisch of intuïtief  

Per verbetervoorstel wordt uitgelegd waarom de verbetering nodig is en welke stappen uitgevoerd moeten worden.

---

## Verbetervoorstel 1 – Volledige mobiele optimalisatie (kritiek probleem)

### Waarom moet dit verbeterd worden?

Uit het testrapport blijkt dat de website op desktop goed functioneert, maar op mobiel vrijwel onbruikbaar is.  
Elementen vallen buiten beeld, formulieren zijn slecht te bedienen en de layout schaalt niet mee.

Omdat een groot deel van de gebruikers een restaurantwebsite via mobiel bezoekt, is dit een blokkerend probleem.

### Stappen

1. Herbouw de layout met responsive CSS (flexbox/grid + breakpoints).  
2. Test alle pagina’s op meerdere schermformaten (iPhone, Android, tablet).  
3. Optimaliseer de hero‑sectie en menukaarten voor kleine schermen.  
4. Zorg dat formulieren volledig zichtbaar en bruikbaar zijn op mobiel.  
5. Herhaal de volledige testflow specifiek voor mobiel.

---

## Verbetervoorstel 2 – Database + backend toevoegen (functioneel kritiek)

### Waarom moet dit verbeterd worden?

Door het ontbreken van een database kunnen de volgende onderdelen niet werken:

- Contactformulier  
- Reserveringsformulier  
- Eventuele CMS‑functionaliteit  

Hierdoor zijn user stories zoals US‑03 (contact opnemen) niet Done.

### Stappen

1. Kies een backend (Node.js, PHP, Laravel, Express, Supabase, Firebase).  
2. Maak API‑routes voor:  
   - reserveringen opslaan  
   - contactberichten opslaan  
3. Voeg server‑side validatie toe (datum, tijd, verplichte velden).  
4. Sla data op in een database (MySQL, MongoDB, Supabase).  
5. Test opnieuw met echte dataflows (POST‑requests).  

---

## Verbetervoorstel 3 – Verbeterde gebruikersflow tussen pagina’s

### Waarom moet dit verbeterd worden?

De flow werkt technisch, maar voelt niet intuïtief.  
Gebruikers missen visuele feedback en duidelijke navigatie, vooral op mobiel.

### Stappen

1. Markeer de actieve pagina in de navbar.  
2. Voeg een call‑to‑action toe op de menupagina (“Reserveer nu”).  
3. Voeg een loading‑indicator toe bij het openen van nieuwe pagina’s.  
4. Test de flow opnieuw op mobiel en desktop.

---

## Verbetervoorstel 4 – Betere foutmeldingen en validatie

### Waarom moet dit verbeterd worden?

Foutmeldingen werken technisch, maar zijn niet gebruiksvriendelijk.  
Bijvoorbeeld: “Tijd valt buiten openingstijden” is functioneel, maar niet duidelijk genoeg.

### Stappen

1. Maak foutmeldingen vriendelijker en duidelijker.  
   Voorbeeld:  
   “We zijn op dit tijdstip gesloten. Kies een tijd tussen 12:00 en 22:00.”  
2. Voeg inline validatie toe (fouten zichtbaar vóór versturen).  
3. Markeer foutvelden met rode outline + icoon.  
4. Test alle foutscenario’s opnieuw.

---

## Verbetervoorstel 5 – Optimalisatie van de menupagina (performance + UX)

### Waarom moet dit verbeterd worden?

De menupagina werkt, maar is niet voorbereid op groei of slechte verbindingen.  
Er is geen loading‑state, geen fallback‑state en afbeeldingen zijn niet geoptimaliseerd.

### Stappen

1. Voeg een loading skeleton toe tijdens het laden.  
2. Voeg een fallback‑state toe wanneer gerechten ontbreken.  
3. Optimaliseer afbeeldingen (WebP, lazy loading).  
4. Test de menupagina op verschillende schermformaten.

---
