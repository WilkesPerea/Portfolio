# Verbetervoorstel: Oplevering (Shaw.ll)

## 1. Waarom moet dit verbeterd worden?

De huidige oplevering van de Shaw.ll‑website toont aan dat een deel van de functionaliteit werkt op desktop, maar dat er belangrijke tekortkomingen zijn:

### Mobiele versie werkt niet  
Alleen de navbar functioneert op mobiel.  
De rest van de pagina’s schaalt niet goed, elementen vallen buiten beeld en formulieren zijn slecht bruikbaar.

### Geen database of backend  
Alle functionaliteiten die data moeten opslaan falen automatisch, zoals:  
- contactformulier  
- reserveringsformulier  
- eventuele CMS‑functionaliteit  

### User stories zijn niet volledig afgedekt  
Hoewel de basisfunctionaliteit werkt, zijn US‑03 (contact opnemen) en alle flows die data vereisen niet done.

### Oplevering mist structuur en onderbouwing  
De vorige versie koppelde user stories, testresultaten en risico’s niet duidelijk aan elkaar.  
Voor criterium 5.2 moet de oplevering:

- controleerbaar zijn  
- onderbouwd zijn  
- verbeterbaar zijn  
- toekomstbestendig zijn  

Daarom is een herziening noodzakelijk.

---

## 2. Verbeterstap 1 – Koppeling tussen user stories en testresultaten

De oplevering moet duidelijk laten zien welke user stories volledig, gedeeltelijk of niet zijn opgeleverd.

| User Story | Functionaliteit | Status | Reden |
|-----------|----------------|--------|--------|
| US‑01 | Menu bekijken | Done | Desktop werkt, mobiel faalt maar core functionaliteit is aanwezig |
| US‑02 | Navigatie via navbar | Done | Desktop + mobiel navbar werkt |
| US‑03 | Contact opnemen | Niet Done | Geen database → formulier werkt niet |
| US‑04 | Openingstijden bekijken | Done | Desktop werkt, mobiel faalt maar data wordt getoond |
| US‑05 | Soort eten zien op homepage | Done | Desktop werkt, mobiel faalt maar informatie is zichtbaar |

Conclusie:
3 user stories zijn volledig opgeleverd, 2 zijn gedeeltelijk opgeleverd.

---

## 3. Verbeterstap 2 – Acceptatiecriteria toevoegen

Om objectief te bepalen of een user story “Done” is, moeten acceptatiecriteria aanwezig zijn.

### Voorbeeld (US‑03 – Contact opnemen)
- Het formulier valideert verplichte velden  
- Het bericht wordt opgeslagen in een database  
- De gebruiker ontvangt een bevestiging  
- Foutmeldingen worden correct weergegeven  
- De pagina werkt op desktop én mobiel  

Huidige status:
Door het ontbreken van een database kan US‑03 nooit voldoen aan deze criteria → dus niet Done.

---

## 4. Verbeterstap 3 – Reflectie op de kwaliteit van de oplevering

### Wat gaat goed?
- Navigatie is stabiel en werkt op alle apparaten  
- Fallback‑meldingen en foutafhandeling zijn goed geïmplementeerd  
- Desktopversie is functioneel en duidelijk  
- User stories zijn logisch vertaald naar werkende onderdelen  

### Wat kan beter?
- Mobiele layout moet volledig opnieuw ontworpen worden  
- Backend/database moet worden toegevoegd  
- Formulieren moeten server‑side validatie krijgen  
- Flow tussen pagina’s moet getest worden zodra backend bestaat  

### Technische keuzes die invloed hebben gehad
- Het ontbreken van een backend beperkt functionaliteit  
- CSS is niet mobiel‑vriendelijk opgezet (geen responsive grid/flex‑breakpoints)  
- JSON‑based data werkt, maar is niet schaalbaar  

---

## 5. Verbeterstap 4 – Risico’s & Toekomstige verbeteringen

### Risico’s
- Gebruikers kunnen geen reserveringen of contactverzoeken indienen  
- Mobiele gebruikers haken af door slechte UX  
- Data kan niet worden beheerd of aangepast  
- Website is niet geschikt voor productie  

### Aanbevelingen
1. Volledige mobiele optimalisatie
   - CSS breakpoints  
   - Flex/grid herstructureren  
   - Testen op meerdere schermformaten  

2. Database + backend toevoegen
   - MySQL / MongoDB / Supabase  
   - API‑routes voor reserveringen en contact  

3. Reserveringsvalidatie uitbreiden
   - dubbele boeking check  
   - openingstijden check  
   - server‑side validatie  

4. Openingstijden dynamisch maken
   - beheerbaar via CMS of JSON‑editor  

5. Flow‑testen herhalen zodra backend bestaat  
   - end‑to‑end testen  
   - integratietesten  

---

## 6. Verbeterstap 5 – Oplevering reproduceerbaar maken

Een professionele oplevering moet door anderen te draaien zijn.

### Toe te voegen documentatie:
- Installatie‑instructies  
- Dependencies (Node, npm, frameworks)  
- Start‑instructies  
- Hoe data wordt geladen (JSON)  
- Hoe tests uitgevoerd kunnen worden  
- Bekende bugs + workarounds  
