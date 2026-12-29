## 6. 🏠 Menu : Accueil (`Home.razor`)

> Spécification alignée sur le code au 29/12/2026 (`Home.razor`, `HomePresentation.cs`, `HomeFormLayout.cs`).

### Description
Nouvelle page d'arrivée de l'application (route `/`), première entrée de la barre de navigation (voir `design-system.md`, § 2 ter). C'est un tableau de bord de la carrière du pilote sélectionné (voir Options) : une grille de tuiles regroupées en sections, chaque compteur affichant son total puis sa ventilation par catégorie.

« Mes courses » ne répond plus que sur `/my-races`. L'ancienne page `/dashboard` (aperçu des imports, déjà affiché dans Options) est remplacée par cette page ; le logo de la barre de navigation renvoie vers `/`.

### Spécifications fonctionnelles
* **Pilote :** uniquement le pilote sélectionné dans Options (fusions de pilotes appliquées).
* **Sessions prises en compte :** courses (type contenant `Race`) pour le palmarès, les abandons et la forme ; qualifications (type contenant `Qual`) pour les poles et la position moyenne en qualif ; courses et qualifications pour le volume de roulage. Les essais ne sont pas comptés.
* **Catégorie :** même règle de déduction que « Mes courses » (`CarCategory.cs`).
* **Position retenue :** la **position en classe** (`ClassPosition`), comme le H2H. Une victoire en LMGT3 dans une course multiclasse compte comme une victoire.
* **Statut d'arrivée (`FinishStatus`) d'une course :**
  * `Finished Normally` : arrivé ;
  * `DNF` : abandon ;
  * `DQ` : disqualifié, compté à part des abandons ;
  * `None` : **non classé**, compté dans le total de courses avec son propre compteur, mais jamais dans victoires, podiums, tops, abandons ni positions moyennes.
* **Position officielle :** victoire, podium, top 5 et top 10 utilisent la `ClassPosition` écrite par LMU, mais seulement pour les courses terminées. Un abandon (`DNF`), une disqualification (`DQ`) ou une course non classée (`None`) n'y comptent pas, même avec une position en classe : LMU classe P1 une voiture seule dans sa catégorie qui abandonne après 0 tour. Ils restent comptés dans le total de courses et dans leur propre compteur. La même règle vaut pour la mise en avant du classement dans « Mes courses ».
* **Ventilation par catégorie :** sous chaque total, une ligne par catégorie à valeur non nulle : point lumineux à la couleur de la catégorie, nom, valeur en gras et pourcentage du total en gris, puis une jauge de 4 px (dégradé de la couleur de la catégorie) remplie selon ce pourcentage. Les tuiles larges rangent les lignes en colonnes (150 px minimum chacune). Sous chaque moyenne (position moyenne, position moyenne en qualif, places gagnées), la ligne s'arrête à la valeur, sans pourcentage ni jauge : ses parts ne s'additionnent pas. Ordre : Hypercar, LMP2, LMP3, LMGTE, LMGT3, puis les classes inconnues. Rien n'est affiché quand le total vaut 0.
* **Catégories du Palmarès (décision du 29/12/2026) :** par exception, ses six tuiles listent toutes les catégories de la tuile COURSES, dans le même ordre. Une catégorie sans résultat reste affichée, grisée (`0`, ou `—` pour la position moyenne) : les lignes sont alignées et se comparent d'une tuile à l'autre.
* **Info-bulle au survol :** survoler une ligne d'un total affiche l'info-bulle du navigateur « catégorie : valeur (pourcentage du total) », par exemple `LMGT3 : 42 (48.3 %)`. Les moyennes n'en ont pas : leurs parts ne représentent pas un pourcentage du total.
* **Ordre des sections :** sous le titre « Accueil », un bandeau avec la tuile **Pilote** à gauche et la tuile **Forme récente** à droite (l'une sous l'autre en dessous de 1 120 px), puis, chacune sur toute la largeur : Palmarès, Roulage, Qualification & départ, Abandons.

#### Tuile « Pilote »
* Nom du pilote sélectionné, souligné en haut par l'accent rouge.
* « En piste du `dd/MM/yyyy` au `dd/MM/yyyy` » : dates locales de la première et de la dernière course, masquées s'il n'a disputé aucune course.
* **Cote pilote** (sous un séparateur, masquée sans course notée) : « COTE PILOTE » ou « COTE PILOTE PROVISOIRE », la cote, le badge du palier, « `9e` sur `228` pilotes classés · `+55` sur 10 courses ». Le bloc est un lien vers `/rating` ; règles dans [`driver-rating.md`](driver-rating.md).
* Sous un séparateur, côte à côte :

| Favori | Valeur | Détail |
|---|---|---|
| CIRCUIT FAVORI | circuit (lieu + tracé) avec le plus de courses ; tracé affiché s'il diffère du lieu | nombre de courses, victoires et podiums sur ce circuit |
| VOITURE FAVORITE | `CarType` avec le plus de courses | nombre de courses, victoires et podiums avec cette voiture |

En cas d'égalité, le plus récemment roulé l'emporte.

#### Section « Palmarès »
| Tuile | Valeur | Détail |
|---|---|---|
| COURSES | nombre de courses | ventilation par catégorie |
| VICTOIRES | courses en P1 de classe | ventilation + taux (victoires ÷ courses) |
| PODIUMS | courses en P1 à P3 de classe | ventilation + taux |
| TOP 5 | courses en P1 à P5 de classe | ventilation + taux |
| TOP 10 | courses en P1 à P10 de classe | ventilation + taux |
| POSITION MOYENNE | moyenne des `ClassPosition` des courses classées | ventilation, une décimale |

#### Section « Qualification & départ »
| Tuile | Valeur | Détail |
|---|---|---|
| POLES | qualifications terminées en P1 de classe | ventilation + taux (poles ÷ qualifications) |
| POSITION MOYENNE EN QUALIF | moyenne des `ClassPosition` en qualification | ventilation, une décimale |
| PLACES GAGNÉES | moyenne de `ClassGridPos − ClassPosition` par course | ventilation ; total cumulé ; signe `+` vert (gain), `−` rouge (perte) |

Les places gagnées ne comptent que les courses classées ayant une position de départ en classe.

#### Section « Abandons »
| Tuile | Valeur | Détail |
|---|---|---|
| ABANDONS | courses en `DNF` | ventilation + taux (abandons ÷ courses) |
| DISQUALIFICATIONS | courses en `DQ` | ventilation + taux |
| NON CLASSÉ | courses en `None` | ventilation |
| CAUSES D'ABANDON | répartition des abandons par `DNFReason` | une ligne par cause (nombre, pourcentage, jauge), info-bulle au survol « cause : nombre (%) » |

Libellés des causes : `Accident` → Accident, `Engine` → Moteur, `Suspension` → Suspension, `Fuel` → Carburant, `DNF` ou absent → Non précisée. Une autre valeur s'affiche sous son nom brut.

#### Section « Roulage »
| Tuile | Valeur | Détail |
|---|---|---|
| TOURS BOUCLÉS | somme des `Laps` du pilote | ventilation |
| DISTANCE | somme de `Laps × TrackLength` | en km, sans décimale, séparateur de milliers ; ventilation |
| TEMPS EN PISTE | somme des temps de tours chronométrés | format `h:mm`, ventilation. Les tours sans temps (invalidés) ne sont pas comptés |

#### Tuile « Forme récente »
* Les **10 dernières courses**, de la plus récente à la plus ancienne, en pastilles : `P1`…`Pn` (position en classe), `DNF`, `DQ` ou `NC`.
* Couleur des pastilles : violet `#b066ff` pour une victoire, vert `#22c55e` pour un podium, neutre sinon, rouge `#ef4444` pour DNF / DQ, gris `#8b949e` pour NC.
* Au survol : date, circuit, catégorie et voiture.
* **Cote de chaque course (décision du 29/12/2026) :** les 10 courses occupent toute la largeur, une colonne chacune. Sous la pastille, une barre verte vers le haut (points gagnés) ou rouge vers le bas (points perdus), puis la valeur arrondie. Toutes les barres ont la même échelle ; la ligne du zéro se place selon les courses affichées. Une course sans cote affiche `—`, sans barre. Si aucune des courses n'est notée, seules les pastilles restent. Les valeurs viennent de `DriverRatingView.Timeline`, sans calcul ici.
* En dessous de 700 px, les courses passent sur deux lignes de cinq.
* Sous les pastilles, la **dernière course** : date, circuit, voiture, position en classe, statut, meilleur tour, et un lien vers son événement dans « Détail des courses ». À droite, si elle est notée : la cote gagnée ou perdue, la place attendue et la force du plateau (mêmes valeurs que « Détail des courses »).

#### Couleurs
Couleurs des catégories dans les lignes de ventilation (voir `design-system.md`, section 4) : Hypercar `#c8102e`, LMP2 `#144a94`, LMP3 `#623078`, LMGTE `#15803d`, LMGT3 `#d97706`, classe inconnue en gris `#8b949e`. Les causes d'abandon utilisent, dans l'ordre de fréquence, `#f97316`, `#38bdf8`, `#facc15`, `#f472b6` et `#94a3b8`.

#### États de la page
* Chargement initial sans session : spinner « Chargement de l'historique des courses… ».
* Erreur de chargement sans session : encadré d'erreur avec le message et un lien vers Options.
* Aucune session du pilote : « Aucune course disponible ».
* Valeur non calculable (aucune qualification, aucun abandon…) : `—`.
* La page se met à jour automatiquement à chaque nouvel import.

### Prérequis de données
Le parser doit lire, en plus des champs actuels :
* `ClassGridPos` du pilote (places gagnées) ;
* `DNFReason` du pilote (causes d'abandon) ;
* `TrackLength` de la session, en mètres (distance).

### Wireframe ASCII
Les valeurs sont des exemples. Les lignes `[catégorie] valeur` schématisent la ventilation, rendue en une ligne par catégorie avec sa jauge (voir « Ventilation par catégorie »).
```text
┌──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│ [LMU] DELTARACING   ACCUEIL   COURSES ▾   PERFORMANCE ▾   PILOTES ▾   OPTIONS                                      Driver Tom  🟢 │
├──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│  TABLEAU DE BORD                                                                                                                 │
│  Accueil                                                                                                                         │
│                                                                                                                                  │
│  ┌──────────────────────────────────────────────────┐ ┌───────────────────────────────────────────────────────────────────────┐  │
│  │ PILOTE                                           │ │ FORME RÉCENTE                                                         │  │
│  │ Driver Tom                                       │ │ (P2)  (P7)  (DNF) (P1)  (P11) (P4)  (NC)  (P3)  (P9)  (P6)            │  │
│  │ En piste du 06/08/2025 au 16/10/2026             │ │  ▆     ▂           █           ▃           ▅           ▂              │  │
│  │                                                  │ │              ▆           ▃                 ▂                          │  │
│  │                                                  │ │ +15   +4   −14   +24   −6    +8    —    +12   −3    +5                │  │
│  │                                                  │ │ ───────────────────────────────────────────────────────────────────── │  │
│  │ ──────────────────────────────────────────────── │ │ DERNIÈRE COURSE                                                       │  │
│  │ CIRCUIT FAVORI           VOITURE FAVORITE        │ │ 16/10/2026 21:00 · Spa · BMW M4 LMGT3                                 │  │
│  │ Circuit de la Sarthe     McLaren 720S LMGT3 Evo  │ │ P2 en classe · Arrivé · 2:18.104   Cote +15 · Attendue 6.4 · 1 512    │  │
│  │ 18 courses · 2 V · 4 pod. 31 courses · 2 V · 6 p.│ │                                                                       │  │
│  └──────────────────────────────────────────────────┘ └───────────────────────────────────────────────────────────────────────┘  │
│                                                                                                                                  │
│  PALMARÈS                                                                                                                        │
│  ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐   │
│  │ COURSES          │ │ VICTOIRES        │ │ PODIUMS          │ │ TOP 5            │ │ TOP 10           │ │ POSITION MOYENNE │   │
│  │ 87               │ │ 5       5.7 %    │ │ 14     16.1 %    │ │ 27     31.0 %    │ │ 48     55.2 %    │ │ 8.4              │   │
│  │ [LMGT3]  52      │ │ [LMGT3]  3       │ │ [LMGT3]  9       │ │ [LMGT3] 16       │ │ [LMGT3] 29       │ │ [LMGT3]  9.1     │   │
│  │ [LMGTE]  20      │ │ [LMGTE]  1       │ │ [LMGTE]  3       │ │ [LMGTE]  7       │ │ [LMGTE] 12       │ │ [LMGTE]  7.0     │   │
│  │ [LMP2]   15      │ │ [LMP2]   1       │ │ [LMP2]   2       │ │ [LMP2]   4       │ │ [LMP2]   7       │ │ [LMP2]   7.9     │   │
│  └──────────────────┘ └──────────────────┘ └──────────────────┘ └──────────────────┘ └──────────────────┘ └──────────────────┘   │
│                                                                                                                                  │
│  ROULAGE                                                                                                                         │
│  ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐                                                                  │
│  │ TOURS BOUCLÉS    │ │ DISTANCE         │ │ TEMPS EN PISTE   │                                                                  │
│  │ 1 342            │ │ 6 120 km         │ │ 41:37            │                                                                  │
│  │ [LMGT3] 812      │ │ …                │ │ …                │                                                                  │
│  └──────────────────┘ └──────────────────┘ └──────────────────┘                                                                  │
│                                                                                                                                  │
│  QUALIFICATION & DÉPART                                                                                                          │
│  ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐                                                                  │
│  │ POLES            │ │ QUALIF MOYENNE   │ │ PLACES GAGNÉES   │                                                                  │
│  │ 3   3.4 %        │ │ 7.2              │ │ +0.9 / course    │                                                                  │
│  │ [LMGT3]  2       │ │ [LMGT3]  7.9     │ │ 🟢 +78 au total  │                                                                   │
│  │ [LMP2]   1       │ │ …                │ │ [LMGT3] +1.2     │                                                                  │
│  └──────────────────┘ └──────────────────┘ └──────────────────┘                                                                  │
│                                                                                                                                  │
│  ABANDONS                                                                                                                        │
│  ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────────────────────────┐                         │
│  │ ABANDONS         │ │ DISQUALIFICATIONS│ │ NON CLASSÉ       │ │ CAUSES D'ABANDON                     │                         │
│  │ 13  14.9 %       │ │ 0   0.0 %        │ │ 3   3.4 %        │ │ ███████████▓▓▓▓▓▓▓░░                 │                         │
│  │ [LMGT3]  9       │ │                  │ │ [LMGT3]  2       │ │ Non précisée 7 · Suspension 5 · …    │                         │
│  └──────────────────┘ └──────────────────┘ └──────────────────┘ └──────────────────────────────────────┘                         │
│                                                                                                                                  │
├──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│  LE MANS ULTIMATE                                                                         RÉSULTATS LOCAUX · DONNÉES NON TRANSMISES │
└──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┘
```
