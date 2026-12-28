# 0002 — Exploiter les événements du `Stream`

- **Date :** 02/11/2026
- **État :** réalisée (PR #53)

Proposition pour le jalon du même nom dans [`roadmap.md`](../roadmap.md), implémentée dans la PR #53. Les chiffres viennent des 342 fixtures de `assets/demo-results`.

> **Ce qui a changé après cette proposition :**
> - Les résultats d'origine ont été retrouvés dans l'historique git (commit `7709987`). Les noms ont été rétablis depuis eux (`scripts/Repair-StreamNames.ps1`) plutôt que par les temps : 100 % en course, 3 incidents manquants en qualification, environ 75 % en essais. La section 1 reste comme trace de l'analyse.
> - La page Profil de conduite a rejoint cette PR : lire ces données sans les montrer n'avait pas d'intérêt. Un premier tableau de tous les pilotes a été remplacé par un profil centré sur le pilote sélectionné.
> - Les colonnes s'appellent CONTACTS et LIMITES, et « sorties » est devenu « obstacles » : toucher un panneau n'est pas forcément sortir de la piste.
> - Le tiret pour un pilote sans événement ne concerne que les sessions sans journal, et l'encadré d'événements non rattachés est abandonné, car seuls les essais des fixtures sont concernés.
> - Le seuil de 5 s est confirmé : 89 % des signalements d'une même paire se suivent à moins de 5 s, 2 % entre 5 et 10 s.

## En bref

La première étape du jalon, « régénérer les fixtures », n'est pas réalisable telle qu'elle est écrite : les résultats d'origine ne sont pas disponibles, et aucun des noms lus dans les événements ne correspond à un pilote listé. Une autre voie existe : retrouver chaque pilote grâce aux temps des événements `Score`, ce qui rattache 92 % des incidents et 98 % des limites de piste en course.

| # | Décision à valider | Proposition |
|---|---|---|
| 1 | Réparer les noms du `Stream` | Réécrire en place les noms retrouvés par leurs temps, laisser les autres tels quels |
| 2 | Compter un contact | Regrouper les événements d'un même accrochage |
| 3 | Affichage dans Détail des courses | Une colonne INCIDENTS et une colonne LIMITES, avec le détail dans un panneau |
| 4 | Découpage | Cette PR : fixtures, parser, Détail des courses. Le reste suit à part |

## 1. Réparer les noms du `Stream`

**Principe :** un événement `Driver Brune(0) lap=0 point=1 t=44.227` donne le temps d'un secteur. Il n'existe qu'un pilote du fichier dont le `s1` du premier tour vaut `44.2273` : ici Driver Tom. Chaque nom du `Stream` est relié au pilote qui recueille le plus de temps identiques, à 1 ms près.

**Résultat de la simulation (noms relevés fichier par fichier) :**

| Phase | Incidents rattachés | Limites de piste rattachées | Pénalités rattachées |
|---|---:|---:|---:|
| Course | 10 597 / 11 506 (92 %) | 23 666 / 24 044 (98 %) | 116 / 147 (79 %) |
| Qualification | 1 369 / 1 954 (70 %) | 7 575 / 8 392 (90 %) | 19 / 40 (48 %) |
| Essais | 909 / 3 247 (28 %) | 2 108 / 5 657 (37 %) | 0 / 10 |

Driver Tom est relié dans 79 de ses 87 courses : 7 des 8 autres n'ont aucun tour chronométré, donc aucun temps à comparer. En qualification, il est relié dans 78 sessions sur 83, et les 5 autres sont aussi sans tour chronométré. Une seule course chronométrée lui échappe.

**Fiabilité :**
- 36 331 temps confirment le pilote retenu et 257 désignent un autre pilote.
- Preuve indépendante des temps : sur 853 tours invalidés par « Invalid Lap Cut Track » et rattachés à un pilote, 788 sont sans temps chez ce pilote, 62 n'existent pas dans sa liste de tours et 3 seulement sont chronométrés.
- 8 cas relient deux noms au même pilote, et 1 nom reste à égalité entre deux pilotes. Ces noms ne seraient pas réécrits.

**Limites à accepter :**
- Un pilote sans temps retrouvé garde son ancien nom, qui ne correspond à personne : ses événements sont ignorés plutôt qu'attribués au hasard. Les essais et les abandons rapides sont les plus touchés.
- Un pilote des 5 sessions retouchées pour la démonstration reçoit les événements de la voiture qu'il occupe désormais, puisque le lien passe par les tours.

**Sans effet sur le reste :** le parser ne lit pas le `Stream`, donc l'empreinte de référence ne change pas et les retouches de Driver Tom sont conservées. Tous les fichiers de `assets/demo-results` changent en revanche, ce qui donne une PR volumineuse.

**Alternative :** si les fichiers d'origine existent encore quelque part, `Prepare-PackageAssets.ps1` donnerait 100 % de correspondance, mais il faudrait refaire à la main les 5 retouches de démonstration.

## 2. Compter un contact

Un `Incident` n'est pas un contact : chaque voiture signale le sien, souvent plusieurs fois en une seconde.

```text
166.5  Driver Brune(0) reported contact (85.95) with another vehicle Driver Ambre(1)
166.6  Driver Ambre(1) reported contact (8.67) with another vehicle Driver Brune(0)
```

**Proposition :**
- Pour un pilote, les événements séparés de moins de 5 secondes avec un même adversaire ou un même type d'obstacle comptent pour un contact. Ce seuil est un choix, à ajuster sur les fixtures.
- Distinguer **contact avec une voiture** (`another vehicle`) et **sortie** (`Immovable`, `Post`, `Sign`, `Cone`). Le sens de `Wing` et `Wheel` n'est pas établi (peut-être des pièces en piste) : ils restent hors des deux compteurs.
- La valeur entre parenthèses (`85.95`) n'est pas documentée : l'afficher serait de l'extrapolation, donc elle reste non interprétée.

## 3. Affichage dans Détail des courses

**Proposition :**
- Deux colonnes dans le tableau de classement : **INCIDENTS** (contacts, ligne 2 : sorties) et **LIMITES** (avertissements, ligne 2 : tours invalides).
- Cliquer sur un pilote ouvre le fil chronologique de ses événements : temps de course, tour, type.
- Les pilotes non rattachés affichent `—`, pas `0` : on ne sait pas, ce qui n'est pas la même chose qu'aucun incident.
- Un encadré discret indique quand des événements de la session n'ont pu être rattachés.

## 4. Découpage

**Dans cette PR, après validation :** réparation des fixtures, lecture dans le parser (avec rapport de benchmark et empreinte étendue à ces événements), affichage dans Détail des courses.

**Dans des PR suivantes :** fiche pilote, comparaison de sessions, et le jalon séparé « Profils de conduite », qui a besoin de ces données et d'une décision sur les tours invalides en course.

**Décision du 05/11/2026 :** la fiche pilote est abandonnée, la page Profil de conduite (PR #53) couvrant la propreté de pilotage du pilote sélectionné. La comparaison de sessions passe au jalon « Analyse de course tour par tour », sur un même circuit et une même catégorie.
