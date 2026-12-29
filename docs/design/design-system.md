# Spécification Visuelle & Design UI - LMU-DeltaRacing

Ce document définit l'identité visuelle, la charte graphique et l'ergonomie de l'application **LMU-DeltaRacing**. L'interface est conçue pour offrir une expérience immersive sombre (*Dark Racing Theme*), rappelant l'univers de *Le Mans Ultimate* et les logiciels de télémétrie d'ingénierie de piste du FIA WEC.

---

## 🎨 Identity & Charte Graphique

### 1. Palette de Couleurs & Ambiance
L'arrière-plan de l'application utilise un dégradé subtil passant d'un bleu nuit sombre (coin inférieur gauche) à un rouge bordeaux profond (coin supérieur droit), évoquant la charte officielle LMU :

* **Fond Principal (Gradient Global) :** `linear-gradient(135deg, #0d1b2a 0%, #0e1116 50%, #3a0d18 100%)`
* **Conteneurs / Cartes / Panneaux :** `rgba(14, 17, 22, 0.85)` avec flou d'arrière-plan (`backdrop-filter: blur(6px)`) et bordures fines `#30363d`.
* **Header / Navigation :** `rgba(10, 12, 16, 0.95)` fixé en haut de page (`sticky top-0`).
* **Texte Principal :** `#f0f6fc` (Blanc cassé haute lisibilité).
* **Texte Secondaire :** `#8b949e` (Gris pour libellés et sous-titres).
* **Accent Rouge LMU / WEC :** `#e11d48` (Utilisé pour le sous-lignage des onglets actifs et les boutons d'action).

---

### 2. Typographies
* **Interface & Données :** `Inter`, `Roboto` ou police sans-serif système pour une lisibilité parfaite des chronos et données textuelles.
* **Header & Onglets de Navigation :** `Oswald`, `Impact` ou police condensée en majuscules avec espacement des lettres (`letter-spacing: 0.05em`) pour reproduire le style officiel du site LMU. Oswald sert aussi aux libellés de section, aux en-têtes de tableaux, aux libellés des filtres et aux boutons ; les valeurs, listes et champs de saisie restent en Inter.
* **Polices embarquées :** Inter et Oswald (variables, latin et latin étendu, licence SIL OFL) sont servies par l'application depuis `wwwroot/fonts`, car Windows ne les fournit pas et un CDN de polices serait une requête sortante.

### 2 bis. Finitions (`wwwroot/theme.css`)
Couche chargée après les fichiers de `wwwroot/dashboard/`, sans changer la palette ni les couleurs WEC :
* Panneaux et tuiles : coins de 10 px, léger reflet en haut et ombre portée ; les tuiles de l'Accueil et les cartes de résumé se soulèvent de 1 px au survol.
* Barre du haut : verre flou, filet rouge qui s'estompe vers les bords. Onglet survolé : fond gris arrondi ; onglet actif : texte blanc et soulignement rouge lumineux, sans fond.
* Largeur de la barre : les cinq entrées rétrécissent sous 1 100 px (le nom « LMU DELTARACING » disparaît aussi, le logo reste) ; sous 900 px, elles passent sur une deuxième ligne, centrées.
* Tableaux : la ligne survolée s'éclaire sans effacer les couleurs de classement ; les poignées de redimensionnement des colonnes sont un trait fin, la poignée complète apparaît au survol de l'en-tête.
* Bouton principal en dégradé rouge avec lueur ; boutons segmentés en pilule ; barres de défilement fines. Animations coupées avec `prefers-reduced-motion`.

### Rangement des styles (`wwwroot/dashboard/`)
Un fichier par page, et les règles communes à part (décision du 29/12/2026) :

| Fichiers | Contenu |
|---|---|
| `base.css` | Couleurs, éléments sans classe, règles valables partout. |
| `layout.css` | Barre du haut, navigation, titre de page, pied de page. |
| `components.css`, `tables.css`, `filters.css` | Blocs utilisés par plusieurs pages : panneaux, boutons, badges, tableaux, filtres. |
| `home.css`, `my-races.css`, `race-details.css`… | Règles d'une seule page ou d'un seul panneau. |

* Une règle va dans le fichier de sa page ; dès qu'une deuxième page s'en sert, elle passe dans un fichier commun. Ses adaptations aux petits écrans restent dans le même fichier.
* `App.razor` charge les fichiers communs d'abord, puis ceux des pages. Un nouveau fichier s'y ajoute à la main ; `StylesheetsTests` signale un oubli.

### 2 ter. Navigation en sous-menus
Cinq entrées au lieu de huit onglets (décision du 06/11/2026) :

| Entrée | Pages |
|---|---|
| Accueil | `/` |
| Courses ▾ | Mes courses, Détail des courses, Analyse tour par tour |
| Performance ▾ | Progression, Profil de conduite |
| Pilotes ▾ | Cote pilote, Classement des coureurs |
| Options | `/settings` |

* Le menu d'un groupe s'ouvre au survol ou au focus clavier, sous la barre, centré sur son entrée : panneau en verre (fond `rgb(14 17 22 / 96%)`, bordure `--border`, coins de 10 px, ombre), une ligne par page. Le chevron de l'entrée pivote à l'ouverture. Le menu se ferme dès qu'une page est choisie.
* Cliquer sur le nom d'un groupe ouvre sa première page. Le groupe de la page affichée porte le soulignement rouge de la barre ; dans le menu, la page affichée a un fond teinté rouge et un liseré rouge à gauche.
* Sous 700 px, la barre défile horizontalement : les groupes s'effacent et leurs pages redeviennent des onglets simples (un menu y serait coupé).
* Les adresses des pages ne changent pas.

---

### 3. Code Couleur Officiel du Chronométrage WEC (Secteurs & Deltas)
Ces règles de coloration doivent obligatoirement s'appliquer aux chronos, aux secteurs et aux écarts :
* 🟣 **Violet (`#b066ff`)** : Meilleur secteur de la **classe** dans la session (*Class Best*). En multiclasse, chaque classe a ses propres références.
* 🟢 **Vert (`#22c55e`)** : Amélioration de delta (n-1) et écart nul ou négatif au meilleur temps de la classe. Le vert n'est pas utilisé pour colorer les secteurs.
* 🟡 **Jaune (`#eab308`)** : Secteur standard (plus lent que le meilleur de la classe).
* 🔴 **Rouge (`#ef4444`)** : Secteur en retard / perte de temps ou régression de delta (n-1).
* **Exception des tableaux de chronos** (décision du 09/11/2026) : les temps des secteurs de « Détail des courses » et les temps et écarts des tableaux d'« Analyse tour par tour » restent sans couleur, car le jaune et le violet des secteurs y étaient peu lisibles ; le meilleur temps est en **gras**. Les écarts de « Détail des courses » gardent le vert et le rouge. Le violet, le vert et le rouge gardent leur sens ailleurs (badges, graphiques, delta n-1 de « Mes courses »).

---

### 4. Couleurs officielles des catégories
Chaque catégorie prend la couleur de fond de son numéro de course, en aplat, sans dégradé, sauf LMGT3 (voir ci-dessous). LMP2 et LMP3 sont mesurées sur les visuels de la [page Catégories de l'ELMS](https://www.europeanlemansseries.com/fr/page/categories).
* **Hypercar :** Rouge (`#c8102e`), texte blanc. Teinte choisie : la catégorie n'existe pas en ELMS.
* **LMP2 :** Bleu (`#144a94`), texte blanc.
* **LMP3 :** Violet (`#623078`), texte blanc.
* **LMGTE :** Vert (`#15803d`), texte blanc.
* **LMGT3 :** Orange (`#d97706`), texte blanc. Son numéro officiel est vert, comme celui de LMGTE : l'orange évite de confondre les deux catégories.
* **Classe inconnue :** Gris (`#8b949e`), texte sombre.

Ces couleurs s'appliquent aux badges (Mes courses, Détail des courses), aux lignes de ventilation de l'Accueil (point et jauge), et aux séparateurs de catégorie de Mes courses.

---

### 5. Courbes du graphique de Progression
* **Voitures mélangées :** Course en rouge LMU (`#e11d48`), Qualification en cyan (`#38bdf8`).
* **Une courbe par voiture :** `#38bdf8`, `#f97316`, `#a3e635`, `#f472b6`, `#facc15`, `#2dd4bf`, `#c084fc`, `#94a3b8`, attribuées par ordre alphabétique de voiture puis réutilisées en boucle.
* Le violet, le vert et le rouge WEC ci-dessus gardent leur sens (meilleur de la classe, gain, perte) et ne servent pas aux courbes. Seul l'écart du résumé chiffré utilise le vert (plus rapide) ou le rouge (plus lent).
* **Records personnels :** le badge « Record » d'un record battu est violet (`#b066ff`), le sens WEC du meilleur temps.

### 5 bis. Graphique tour par tour (Analyse tour par tour)
* Mêmes traits que le déroulé de la course : pilote suivi en blanc (`#f0f6fc`), pilote sélectionné en rouge LMU (`#e11d48`), passages par la voie des stands en pointillés gris.
* Rythme du pilote suivi : tirets cyan clair (`#67e8f9`), pour ne pas reprendre le vert WEC du gain. Tours non représentatifs : points creux gris ; tours `pit="1"` : points creux jaunes (`#eab308`). Un temps hors échelle a un contour pointillé.
* **Secteur par secteur :** barre du temps perdu en rouge WEC (`#ef4444`, perte), ligne du secteur qui coûte le plus teintée de rouge à 8 %. Les temps et les écarts des tableaux de la page Analyse tour par tour (secteurs, tours, comparaison des sessions) restent sans couleur, le meilleur temps en gras : le jaune et le violet des chronos y sont peu lisibles (décision du 09/11/2026).

### 6. Écran de chargement au démarrage
* Pendant l'import au démarrage, un écran plein page remplace toute l'application (header compris) : logo Delta Racing (icône de l'installeur `assets/icon/delta-racing.ico`, déjà servie comme `wwwroot/favicon.ico`), « IMPORT INITIAL » en rouge LMU, titre « Chargement de vos résultats ».
* La barre de progression est une route : une roue (pneu sombre, jante rouge `#e11d48`) tourne en continu et avance de gauche à droite selon les fichiers traités / total ; la portion parcourue est rouge. Sous la route : « N / M fichiers traités » (ou « Recherche des fichiers de résultats… » tant que le total est inconnu) et le pourcentage.
* Sous le pourcentage : numéro de version de l'application (`v0.1.2`) en gris discret. L'import étant très court en Release, la version reste consultable dans Options.
* L'écran disparaît quand l'import au démarrage est terminé, y compris en erreur (l'erreur s'affiche alors dans les pages). Un rechargement depuis Options et les imports du watcher ne l'affichent pas.
* Avec `prefers-reduced-motion`, la roue avance sans tourner.
* **Fenêtre de nouvelle version :** quand une version plus récente est publiée, un encart fixe en bas à droite (fond `--surface-raised`, liseré rouge LMU) affiche « Nouvelle version disponible : vX.Y.Z » et « Voir dans Options », lien vers `/settings`. Il apparaît une fois l'écran de chargement passé, reste 5 secondes et ne revient pas avant le prochain lancement, même si la page est rechargée.

### 7. Classement dans « Mes courses »
Couleurs choisies pour rester lisibles sur le fond sombre, sans réutiliser le violet, le vert, le jaune et le rouge WEC. Chaque ligne est encadrée d'une bordure de 1 px de sa couleur et la position (colonne CLASSEMENT) est écrite dans cette couleur ; le fond de la ligne n'en garde qu'une trace : 10 % pour le podium, pour que sa couleur se reconnaisse d'un coup d'œil, 5 % pour le top 10.
* **P1 :** or `#d4af37`.
* **P2 :** argent `#c0c7d1`.
* **P3 :** bronze cuivré `#d2733f` : plus rouge que l'or, pour ne pas confondre P1 et P3. L'or garde son ton mat, un or plus vif se confondrait avec le jaune WEC des secteurs.
* **Coupe du podium :** de P1 à P3, une petite coupe (SVG de 14 px, dessinée avec `currentColor`) précède la position, dans la couleur du rang : or, argent ou bronze. Elle n'apparaît pas sur un `DNF`, un `DQ` ou un `NC`, même avec une position en classe.
* **P4-P5 :** bleu `#60a5fa`.
* **P6-P10 :** même bleu, plus léger : bordure `#60a5fa` à 45 %, position mélangée à 50 % avec le blanc du texte.

### 8. Paliers de la « Cote pilote »
Les paliers reprennent les couleurs du podium, avec un platine au-dessus de l'or. Badge : texte et bordure de 1 px de la couleur, fond teinté à 12 %, majuscules. Mêmes couleurs pour les lignes en tirets des seuils du graphique.
* **Platine :** bleu glacier `#67e8f9`. Un platine blanc se confondrait avec l'argent.
* **Or :** `#d4af37`. **Argent :** `#c0c7d1`. **Bronze :** `#d2733f`.
* Les points de la courbe utilisent le vert (points gagnés) et le rouge (points perdus) WEC, dans leur sens habituel de gain et de perte.

### 9. Langues de l'interface
* Cinq langues : anglais, français, allemand, italien, espagnol, choisies dans **Options › Langue et date** (par défaut la langue de Windows, l'anglais sinon). Proposition : [`adr/0004-multilingual-interface.md`](../adr/0004-multilingual-interface.md).
* Les specs `screens/` et les maquettes gardent les **libellés français**, langue de référence des textes (`Presentation/Resources/Texts.resx`) ; chaque libellé a sa traduction dans `Texts.en.resx`, `Texts.de.resx`, `Texts.it.resx` et `Texts.es.resx`.
* Suivent la langue : textes, ordinaux (`1er`, `1st`, `1.`, `1º`, `1.º`), dates (ou le format choisi dans Options) et noms de mois. Ne changent pas : nombres (point décimal, espace fine pour les milliers), temps au tour, écarts, heures sur 24 h, et les données de LMU (circuits, voitures, pilotes, classes, motifs de pénalité).
* Un libellé traduit peut être plus long que le français (allemand surtout) : les mises en page ne supposent pas une largeur de texte fixe.

---

## 📂 Navigation & Templates des Vues (`screens/`)

La structure de navigation est désormais **horizontale** et positionnée en haut de page. 

Les maquettes visuelles ASCII détaillées ainsi que les règles métiers spécifiques de chaque menu sont formalisées dans les fichiers de spécifications dédiés situés dans le dossier `screens/` :

```text
screens/
├── home.md           --> Spécification de la vue "Accueil"
├── my-races.md        --> Spécification de la vue "Mes Courses"
├── progression.md    --> Spécification de la vue "Progression"
├── drivers-ranking.md --> Spécification de la vue "Classement des Coureurs"
├── driving-profile.md --> Spécification de la vue "Profil de conduite"
├── driver-rating.md   --> Spécification de la vue "Cote pilote"
├── race-details.md    --> Spécification de la vue "Détail des Courses"
├── lap-analysis.md    --> Spécification de la vue "Analyse tour par tour"
└── settings.md       --> Spécification de la vue "Options / Paramètres"
```

### Récapitulatif des Menus Principaux :

1. **🏠 Accueil (`/`)** *(Voir template [`screens/home.md`](screens/home.md))*
   * Tableau de bord de la carrière du pilote : bandeau Pilote (favoris inclus) et Forme récente, puis tuiles Palmarès, Roulage, Qualification & départ et Abandons.
   * Chaque compteur affiche son total et sa ventilation par catégorie.

2. **🏎️ Mes Courses (`/my-races`)** *(Voir template [`screens/my-races.md`](screens/my-races.md))*
   * Historique et progression personnelle groupés par circuit, une ligne par paire qualification + course.
   * Filtres par circuit et par catégorie (`Hypercar`, `LMP2`, `LMP3`, `LMGTE`, `LMGT3`).
   * Calcul automatique du delta par rapport à la ligne précédente (n-1) à circuit et catégorie identiques, quelle que soit la voiture.

3. **⏱️ Détail des Courses (`/race-details`)** *(Voir template [`screens/race-details.md`](screens/race-details.md))*
   * Analyse d'un événement sélectionné via une liste déroulante, avec des sous-onglets Course, Qualification et Essais.
   * Meilleurs secteurs personnels (en gras le meilleur de la classe, sans couleur), tour idéal, temps total, écart au leader de la classe, contacts et limites de piste de chaque pilote.

3 bis. **🔬 Analyse tour par tour (`/lap-analysis`)** *(Voir template [`screens/lap-analysis.md`](screens/lap-analysis.md))*
   * Analyse d'une course pour un pilote : arrêts, régularité, rythme, vitesse de pointe, graphique des temps au tour, relais, consommation et usure, détail des tours.
   * Records personnels et comparaison des sessions du pilote sélectionné sur le circuit de la course ; ouverte depuis le lien sous le déroulé de « Détail des courses ».

4. **📈 Progression (`/progression`)** *(Voir template [`screens/progression.md`](screens/progression.md))*
   * Évolution des meilleurs tours du pilote sur un circuit et une catégorie, agrégés par jour, semaine, mois ou année (min, max, moyenne).
   * Courbes Qualification et Course toutes voitures confondues, ou une courbe par voiture ; accessible depuis l'icône 📈 des blocs circuit de « Mes courses ».

5. **🛡️ Profil de conduite (`/driving-profile`)** *(Voir template [`screens/driving-profile.md`](screens/driving-profile.md))*
   * Bilan du pilote sélectionné (contacts, obstacles, avertissements, tours invalidés, pénalités pour 100 tours), comparé aux autres pilotes de ses sessions, par session, catégorie et circuit, avec ses 10 dernières courses.

6. **🎖️ Cote pilote (`/rating`)** *(Voir template [`screens/driver-rating.md`](screens/driver-rating.md))*
   * Cote Elo multijoueur du pilote sélectionné, calculée pour chaque pilote croisé en course : rang, palier (Platine, Or, Argent, Bronze), prochain pilote à dépasser, évolution course après course, exploits et revers, classement des pilotes.
   * Force du plateau et cote d'avant-course de chaque pilote reprises dans « Détail des courses », cote dans la tuile Pilote de l'Accueil.

7. **🏆 Classement des Coureurs (`/drivers-ranking`)** *(Voir template [`screens/drivers-ranking.md`](screens/drivers-ranking.md))*
   * Tableau récapitulatif de la rivalité Head-to-Head (H2H) avec les pilotes affrontés en course, dans la même classe.
   * Nombre de courses affrontées, victoires, défaites et pourcentage de victoire avec barre visuelle, cote de l'adversaire, écart moyen en classe, contacts entre les deux voitures et dernière course affrontée.

8. **⚙️ Options (`/settings`)** *(Voir template [`screens/settings.md`](screens/settings.md))*
   * Configuration du dossier des résultats XML du jeu (`UserData/Log/Results`).
   * Sélecteur de dossier, indicateur d'état du `FileSystemWatcher` et options de démarrage.

---

## 🛠️ Instructions d'implémentation Blazor & CSS

1. **Conformité aux Templates :** L'agent AI et les développeurs doivent suivre rigoureusement les wireframes ASCII et la disposition des colonnes définis dans le dossier `screens/`.
2. **Performance des Grilles :** Utiliser la virtualisation Blazor (`<Virtualize>`) ou un défilement optimisé pour les grilles de temps comportant de nombreux pilotes (> 40 voitures).
3. **Réactivité :** Les filtres et les sélecteurs doivent mettre à jour les tableaux sans rechargement complet de la page.
   * **Colonnes ajustables :** tout tableau `data-table` porte l’attribut `data-resizable-columns` (`wwwroot/resizable-columns.js`) : une poignée de deux traits fins au bord droit de chaque en-tête (`thead`), rouge LMU au survol, se fait glisser pour changer la largeur de la colonne ; un double-clic rend les largeurs automatiques. Largeurs non mémorisées. Un nouveau tableau doit porter l’attribut.
4. **Traçabilité :** Chaque changement de vue ou de filtre doit émettre des logs structurés (`Microsoft.Extensions.Logging`).
