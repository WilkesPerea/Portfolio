## 3. Onderbouwing van ontwerpkeuzes (ethiek, privacy en security)

Bij het ontwerpen van het Shawl Reserveringssysteem zijn bewuste keuzes gemaakt om te zorgen dat het systeem veilig, eerlijk en verantwoord gebruikt kan worden. Hieronder worden de belangrijkste ontwerpkeuzes toegelicht.

### **Privacy**

- **Minimale dataverzameling**  
  Alleen gegevens die noodzakelijk zijn voor een reservering worden opgeslagen (naam, contactgegevens, aantal personen, datum/tijd). Dit voorkomt onnodige risico’s en volgt het principe van _data minimization_ uit de AVG.

- **Transparantie naar gebruikers**  
  Klanten worden duidelijk geïnformeerd over welke gegevens worden opgeslagen en waarom. Dit verhoogt vertrouwen en voorkomt misverstanden.

- **Beperkte toegang tot gegevens**  
  Alleen de restaurantbeheerder en geautoriseerde medewerkers kunnen reserveringsgegevens inzien. De beheerder van het systeem heeft alleen toegang tot technische instellingen, niet tot klantdata.

### **Security**

- **Versleutelde communicatie (HTTPS)**  
  Alle communicatie tussen gebruiker en systeem verloopt via HTTPS, zodat gegevens niet onderschept kunnen worden.

- **Beveiligde opslag van data**  
  Gevoelige gegevens worden versleuteld opgeslagen. Wachtwoorden worden nooit in plain text bewaard, maar gehasht met een modern algoritme.

- **Rolgebaseerde toegang (RBAC)**  
  Het systeem maakt onderscheid tussen _Klant_, _Restaurantbeheerder_ en _Beheerder_.  
  Hierdoor kan elke rol alleen de acties uitvoeren die noodzakelijk zijn voor zijn taken, wat misbruik en datalekken voorkomt.

- **Validatie en input‑sanitatie**  
  Alle invoer wordt gecontroleerd om SQL‑injectie, XSS en andere aanvallen te voorkomen.

### **Ethiek**

- **Gelijke toegang voor alle gebruikers**  
  Het systeem discrimineert niet op basis van achtergrond, taal of beperking. De interface is toegankelijk en duidelijk ontworpen.

- **Geen misbruik van klantdata**  
  Gegevens worden uitsluitend gebruikt voor reserveringen en communicatie. Er is geen sprake van verkoop of commercieel hergebruik van data.

- **Verantwoordelijkheid en transparantie**  
  De beheerder kan systeeminstellingen beheren, maar kan geen klantdata manipuleren of verwijderen zonder logging. Dit voorkomt machtsmisbruik.

### **Conclusie**

De ontwerpkeuzes zijn gemaakt met het oog op veiligheid, betrouwbaarheid en respect voor de gebruiker. Door privacy‑vriendelijke dataverwerking, sterke beveiligingsmaatregelen en ethisch verantwoorde keuzes te combineren, ontstaat een reserveringssysteem dat zowel functioneel als verantwoord is.
