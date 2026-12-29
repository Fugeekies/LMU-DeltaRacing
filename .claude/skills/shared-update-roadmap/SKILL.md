---
name: shared-update-roadmap
description: "Tient à jour la feuille de route d'un dépôt dans un format commun. À utiliser pour ajouter, faire avancer, terminer ou reclasser un jalon, ou pour mettre une feuille de route existante au format."
---

Lis d'abord `AGENTS.md` : emplacement de la feuille de route (à défaut `docs/ROADMAP.md`), langue et règles du dépôt, qui priment sur ce skill.

## Format

```markdown
# Feuille de route

Les jalons à faire sont en haut, par ordre de priorité. Les jalons terminés suivent, du plus récent au plus ancien, avec leur date de fin et la PR qui les a livrés.

## À faire

### Jalon — Nom court
Pourquoi ce jalon, en une à trois phrases : le constat, le but, les limites.
- [x] **Sujet :** ce qui est fait, avec les décisions datées.
- [ ] **Sujet :** ce qui reste à faire.

### Liste d'idées à prioriser
- Une idée, sans case à cocher.

## Terminés

### Jalon — Nom court — JJ/MM/AAAA · PR [#N](adresse de la PR)
Même contenu, toutes les cases cochées.
```

- Écris titres et textes dans la langue de la documentation du dépôt.
- Un jalon livre un résultat utile et vérifiable. Ses cases sont des étapes concrètes, pas des intentions.
- Un jalon déjà numéroté garde son numéro (`### Jalon 12 — Nom court`) : d'autres documents peuvent le citer. N'ajoute pas de numéros là où il n'y en a pas.
- Plusieurs PR se suivent, séparées par des virgules. Sans PR, écris ce qui a livré le jalon.

## Mettre à jour

1. **Ajouter :** place le jalon selon sa priorité. Si elle n'est pas claire, pose la question. Une envie encore floue va dans la liste d'idées.
2. **Avancer :** coche une case seulement si l'étape est réellement faite et vérifiée dans le code ou l'historique.
3. **Terminer :** quand toutes les cases sont cochées, déplace le jalon en tête de « Terminés » avec sa date et sa PR. S'il reste un point mineur, demande s'il devient un nouveau jalon ou une idée. Ne coche pas une case pour pouvoir fermer.
4. **Abandonner :** note la décision et sa date, dans le jalon ou dans la liste d'idées, au lieu d'effacer.

## Mettre au format une feuille existante

- Déplace et renomme, sans perdre ni réécrire le contenu : décisions, dates, liens et cases restent tels quels.
- Prends les dates et les PR manquantes dans l'historique Git. N'en invente aucune : signale celles que tu ne trouves pas.
- Avant de renommer un titre, cherche les liens et les textes qui le citent.
- Si une section ne rentre pas dans le format ou si le dépôt a décidé un autre ordre, pose la question.
- À la fin, compare le nombre de jalons et de cases, cochées et non cochées, avant et après.
