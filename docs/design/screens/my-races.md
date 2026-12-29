## 1. 🏎️ Menu : Mes Courses (`MyRaces.razor`)

> Spécification alignée sur le code au 29/12/2026 (`MyRaces.razor`, `MyRacesPresentation.cs`).

### Description
Page `/my-races`, première page du menu « Courses » de la barre de navigation (voir `design-system.md`, § 2 ter). Elle montre la progression personnelle du pilote sélectionné (voir Options), groupée par circuit et filtrable par circuit et par catégorie. Chaque ligne associe une course à la qualification qui la précède ; ses meilleurs tours sont comparés à ceux de la ligne précédente ($n-1$) sur le même circuit et dans la même catégorie, quel que soit le véhicule.

### Spécifications fonctionnelles
* **Sessions prises en compte :** sessions de qualification (type contenant `Qual`) et de course (type contenant `Race`) dans lesquelles figure le pilote sélectionné. Les sessions d'essais sont importées mais ne s'affichent que dans l'onglet Essais de « Détail des courses ».
* **Catégorie :** déduite de la `CarClass` du pilote (`CarCategory.cs`) :
  * contient `Hyper` → **Hypercar** ;
  * contient `LMP2` ou vaut `P2` → **LMP2** ;
  * contient `LMP3` ou vaut `P3` → **LMP3** ;
  * contient `GTE` → **LMGTE** ;
  * contient `GT3` → **LMGT3** ;
  * toute autre classe : affichée sous son nom brut (jamais exclue) ; classe vide : `—`.
* **Une ligne = une paire qualif + course :**
  * Les sessions du pilote sont parcourues chronologiquement, circuit par circuit (même lieu `TrackVenue`, même tracé `TrackCourse`, même événement `TrackEvent`).
  * Chaque course est associée à la **dernière qualification qui la précède sur ce circuit, sans autre course entre les deux**.
  * Une qualification suivie d'une autre qualification, ou une course sans qualification avant elle, donne une **ligne partielle** (colonnes de l'autre session à `—`).
  * Plusieurs courses le même jour sur le même circuit donnent donc plusieurs lignes.
  * Date / heure : début de la qualification, à défaut de la course (heure locale).
  * Catégorie et voiture : celles de la course, à défaut celles de la qualification.
  * Meilleur tour : plus petit temps de tour chronométré de la session. LMU efface le temps des tours invalidés pour limites de piste, qui sont donc exclus.
  * Grille, tours et temps total : ceux de la course.
* **Voiture :** `CarType` ; à défaut `#<CarNumber>` ; à défaut `—`.
* **Filtres :**
  * Circuit : « Tous les circuits » ou un lieu parmi ceux présents dans les lignes (tri alphabétique). Le filtre porte sur `TrackVenue`.
  * Catégorie : « Toutes les catégories », Hypercar, LMP2, LMP3, LMGTE, LMGT3, puis les éventuelles classes inconnues présentes dans les lignes.
  * Les filtres s'appliquent sans rechargement et sont conservés lors des mises à jour en direct.
* **Groupement à l'affichage :** un bloc par couple lieu + tracé, triés par nom de lieu. L'en-tête affiche « CIRCUIT », le lieu, le tracé s'il diffère du lieu et un badge « N résultats ». Les lignes d'un bloc sont groupées par catégorie, dans l'ordre du filtre (Hypercar, LMP2, LMP3, LMGTE, LMGT3, puis les classes inconnues par ordre alphabétique), puis triées de la plus récente à la plus ancienne : les catégories ne sont pas mélangées.
* **Séparateurs de catégorie :** chaque catégorie d'un bloc s'ouvre sur une ligne de séparation, y compris la première : filet et léger fond à la couleur de la catégorie (`design-system.md`, section 4), badge de la catégorie, nombre de courses et meilleur tour en course (« 7 courses · meilleur tour en course 2:18.234 », sans les qualifications seules, décision du 29/12/2026) et lien **« 📈 Voir la progression »**, qui ouvre Progression sur ce circuit (lieu + tracé) et cette catégorie. Ce résumé porte sur les lignes affichées et reste visible, avec le lien, quand le tableau défile horizontalement. L'icône 📈 de l'en-tête du circuit reste : elle ouvre la dernière catégorie roulée.
* **Structure du tableau :**

  | Colonne | Contenu | Format |
  |---|---|---|
  | DATE / HEURE | Début de la qualif, à défaut de la course (heure locale) | `dd/MM/yyyy HH:mm` |
  | VOITURE | Modèle du véhicule | texte gras |
  | CLASSEMENT | Position en classe de la course (`ClassPosition`) ; `DNF`, `DQ` ou `NC` selon `FinishStatus` ; `—` sans course | `1er`, `2e`, `3e`… |
  | GRILLE | Position de départ en course (`GridPos`) | entier |
  | MEILLEUR TOUR COURSE, ÉCART (n-1) | Meilleur tour en course et, dessous, écart avec la course précédente | `m:ss.fff`, voir règle delta |
  | TOURS | Tours effectués par le pilote en course (`Laps`) | entier |
  | TEMPS TOTAL COURSE | `FinishTime` du pilote | `h:mm:ss.fff` si ≥ 1 h, sinon `m:ss.fff` |
  | MEILLEUR TOUR QUALIF, ÉCART (n-1) | Meilleur tour en qualification et, dessous, écart avec la qualif précédente | `m:ss.fff`, voir règle delta |
  | *(sans titre)* | Bouton **« Détail → »** : ouvre Détail des courses sur l'événement de la course (ou de la qualification sans course), onglet Course | `/race-details?event=<identifiant>` |

  Neuf colonnes (décision du 29/12/2026) : la catégorie est dans la ligne de séparation et chaque écart sous son temps, pour que le bouton « Détail → » reste visible sans défiler dès 1100 px de large. Toute valeur absente s'affiche `—`. Le classement ouvrant le tableau, les colonnes de la course précèdent celles de la qualification.
* **Colonnes ajustables :** une poignée (deux traits fins) au bord droit de chaque en-tête, rouge LMU au survol avec un curseur de redimensionnement ; la faire glisser change la largeur de sa colonne, tableau par tableau (chaque circuit a le sien) ; un double-clic sur ce bord rend au tableau ses largeurs automatiques. Les largeurs ne sont pas mémorisées : un rechargement de la page les rétablit.
* **Mise en avant du classement :** la ligne d'une course classée est encadrée (bordure de 1 px sur toute la ligne) et sa position est écrite dans la couleur de son rang (couleurs de `design-system.md`, section 7), avec un fond légèrement teinté (10 % pour le podium, 5 % pour le top 10) :
  * P1 : or ; P2 : argent ; P3 : bronze ; sur le podium, une petite coupe de la même couleur précède la position (`🏆 1er`), seulement pour une course classée ;
  * P4-P5 : bleu ;
  * P6-P10 : même bleu, plus léger.
  * Au-delà de P10, en `DNF`, `DQ`, `NC` (même avec une position en classe) et sur une ligne sans course : ligne normale.
* **Règle métier delta ($n-1$) :**
  * Historique = lignes de même lieu + même tracé + même catégorie, triées chronologiquement. Le véhicule n'est pas pris en compte.
  * Qualif et course sont calculées séparément : delta = temps courant − dernier temps non vide précédent du même type.
  * Première mesure de l'historique : `—`.
  * Gain de temps (delta < 0) : texte vert `-0.245s`.
  * Perte de temps (delta > 0) : texte rouge `+0.102s`.
  * Delta nul : `0.000s` sans couleur.
  * Trois décimales, séparateur point.
* **États de la page :**
  * Chargement initial sans session : spinner « Chargement de l'historique des courses… ».
  * Erreur de chargement sans session : encadré d'erreur avec le message et un lien vers Options.
  * Aucune ligne : « Aucune course disponible ».
  * Filtres sans résultat : « Aucune course ne correspond à ces filtres ».
  * La page se met à jour automatiquement à chaque nouvel import.

* **Notes de course :** 📝 après la date si la course ou la qualification de la ligne a une note, résumé au survol (voir [`race-notes.md`](race-notes.md)).

### Wireframe ASCII
```text
┌──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│ [LMU] DELTARACING   ACCUEIL   COURSES ▾   PERFORMANCE ▾   PILOTES ▾   OPTIONS                   Driver Tom   🟢 SURVEILLANCE ACTIVE │
├──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│  HISTORIQUE & PROGRESSION                                                                                                        │
│  Mes courses                                                                                                                     │
│  Vos meilleurs temps, comparés à la session précédente sur le même circuit et dans la même catégorie.                           │
│                                                                                                                                  │
│  PERFORMANCES ENREGISTRÉES                                                                                                [ 5 ]  │
│  Progression par circuit                                                                                                         │
│  CIRCUIT [ Tous les circuits ▼ ]   CATÉGORIE [ Toutes les catégories ▼ ]                                                        │
│                                                                                                                                  │
│  CIRCUIT                                                                                                                         │
│  Circuit de Spa-Francorchamps                                                                                      [ 3 résultats ] │
│  ──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────  │
│  DATE / HEURE      VOITURE       CLASS.  GRILLE  MT COURSE        TOURS  TEMPS TOTAL  MT QUALIF                                  │
│                                                 ÉCART (n-1)                          ÉCART (n-1)                                 │
│  ──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────  │
│  ━━ [Hypercar]  2 courses · meilleur tour en course 2:03.110   📈 Voir la progression ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━   │
│  16/10/2026 21:00  Ferrari 499P  2e      3       2:03.110         12     25:01.432    2:02.451       [ Détail → ]                │
│                                                  -0.120s                              -0.245s                                    │
│  16/10/2026 20:20  Ferrari 499P  5e      5       2:03.230         12     25:03.876    2:02.696       [ Détail → ]                │
│                                                  +0.450s                              +0.102s                                    │
│  16/10/2026 19:40  Ferrari 499P  —       —       —                —      —            2:02.594       [ Détail → ]                │
│                                                  —                                    —                                          │
│  ━━ [LMGTE]  1 course · meilleur tour en course 2:18.780   📈 Voir la progression ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━   │
│  12/10/2026 14:00  Porsche 911   7e      8       2:18.780         11     25:40.120    2:17.594       [ Détail → ]                │
│                                                  —                                    —                                          │
│                                                                                                                                  │
├──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│  LE MANS ULTIMATE                                                                         RÉSULTATS LOCAUX · DONNÉES NON TRANSMISES │
└──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┘
```
