# Testrapport – Shaw.ll Website

## 1. Inleiding
Dit testrapport beschrijft de resultaten van de uitgevoerde testen op de Shaw.ll‑website.  
De testen zijn gebaseerd op het vernieuwde testplan en de bijbehorende user stories (US‑01 t/m US‑05).

De focus ligt op functionaliteit, betrouwbaarheid en gebruikerservaring op zowel desktop als mobiel.  
Tijdens het testen bleek dat de mobiele versie grotendeels niet werkt en dat er geen database aanwezig is, waardoor alle functionaliteiten die data moeten opslaan automatisch falen.

---

## 2. Testresultaten per testcase

---

## Case 1 – Menu bekijken (US‑01)

1. **Scenario:** Menu wordt correct geladen  
   **Resultaat:** Pass – Gerechten worden correct weergegeven op desktop.  
2. **Scenario:** Menu laadt niet  
   **Resultaat:** Pass – Fallback‑melding wordt correct getoond.  
3. **Scenario:** Onvolledige gerechten  
   **Resultaat:** Pass – Fallback‑tekst wordt correct weergegeven.  
4. **Mobiel:**  
   **Resultaat:** Fail – De menupagina schaalt niet goed en is slecht bruikbaar op mobiel.

---

## Case 2 – Navigatie via navbar (US‑02)

1. **Scenario:** Navigatie werkt correct  
   **Resultaat:** Pass – Alle knoppen leiden naar de juiste pagina.  
2. **Scenario:** Navbar werkt niet op mobiel  
   **Resultaat:** Pass – Hamburgermenu werkt als enige onderdeel goed op mobiel.  
3. **Scenario:** Verkeerde pagina geladen  
   **Resultaat:** Pass – Router toont foutpagina zoals verwacht.

---

## Case 3 – Contact opnemen (US‑03)

> **Belangrijk:** Er is geen database of backend aanwezig.  
> Hierdoor kan geen enkel formulier daadwerkelijk data opslaan of versturen.

1. **Scenario:** Geldig contactformulier  
   **Resultaat:** Fail – Bericht wordt niet opgeslagen of verzonden.  
2. **Scenario:** Ongeldige invoer  
   **Resultaat:** Pass – Foutmeldingen worden correct weergegeven.  
3. **Scenario:** Serverfout  
   **Resultaat:** Pass – Fallback‑melding wordt getoond.  
4. **Mobiel:**  
   **Resultaat:** Fail – Formulier schaalt niet goed en is moeilijk te gebruiken.

---

## Case 4 – Openingstijden bekijken (US‑04)

1. **Scenario:** Openingstijden worden correct weergegeven  
   **Resultaat:** Pass – Desktop werkt correct.  
2. **Scenario:** Openingstijden ontbreken  
   **Resultaat:** Pass – Fallback‑melding wordt getoond.  
3. **Scenario:** Ongeldige tijden  
   **Resultaat:** Pass – Foutmelding wordt correct weergegeven.  
4. **Mobiel:**  
   **Resultaat:** Fail – Layout breekt op mobiel.

---

## Case 5 – Soort eten zien op de homepage (US‑05)

1. **Scenario:** Homepage toont soort eten  
   **Resultaat:** Pass – Desktop toont hero‑afbeelding en tekst correct.  
2. **Scenario:** Afbeeldingen laden niet  
   **Resultaat:** Pass – Fallback‑afbeelding wordt getoond.  
3. **Scenario:** Tekst ontbreekt  
   **Resultaat:** Pass – Standaardtekst wordt getoond.  
4. **Mobiel:**  
   **Resultaat:** Fail – Hero‑sectie schaalt niet goed en tekst valt buiten beeld.

---

## Case 6 – Flow tussen meerdere user stories

1. **Scenario:** Homepage → Menu → Contact  
   **Resultaat:** Fail – Flow breekt bij Contact omdat er geen database is.  
2. **Scenario:** Flow breekt halverwege  
   **Resultaat:** Pass – Foutpagina wordt correct weergegeven.  
3. **Scenario:** Data mismatch  
   **Resultaat:** Pass – Standaardwaarden worden getoond.

---

## 3. Overzicht van alle resultaten

| Testcase | Scenario’s | Pass | Fail |
|---------|------------|------|------|
| Case 1 – Menu | 4 | 3 | 1 |
| Case 2 – Navigatie | 3 | 3 | 0 |
| Case 3 – Contact | 4 | 2 | 2 |
| Case 4 – Openingstijden | 4 | 3 | 1 |
| Case 5 – Homepage eten | 4 | 3 | 1 |
| Case 6 – Flow | 3 | 2 | 1 |
| **Totaal** | **22** | **16** | **6** |

---

## 4. Conclusie

De Shaw.ll‑website functioneert redelijk goed op desktop, maar heeft twee grote problemen:

### 1. Mobiele versie werkt niet goed  
Alleen de navbar werkt correct.  
De rest van de pagina’s schalen slecht, vallen buiten beeld of zijn moeilijk te gebruiken.

### 2. Er is geen database of backend  
Hierdoor falen alle functionaliteiten die data moeten opslaan, zoals:  
- contactformulier  
- reserveringsformulier  
- eventuele CMS‑functionaliteit  

### Wat werkt wel?
- Navigatie (desktop + mobiel)  
- Menuweergave  
- Openingstijden  
- Homepage‑informatie  
- Foutmeldingen en fallback‑states  

