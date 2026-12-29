---
name: shared-organize-files
description: "Range les fichiers d'un dépôt selon la structure commune. À utiliser avant de créer, déplacer ou renommer un fichier ou un dossier, et pour vérifier le rangement d'une modification."
---

Lis d'abord `AGENTS.md` : ses règles et ses exceptions priment sur ce skill.

## Structure

```text
.claude/  .githooks/   copiés depuis les dépôts d'outils, ne pas les modifier ici
.github/               workflows, CODEOWNERS, dependabot.yml
assets/                icône et données livrées avec l'application
benchmarks/            mesures de performance
docs/
  architecture.md  development.md  roadmap.md
  adr/                 une décision par fichier : 0001-clean-architecture.md
  domain/              règles métier
  design/              design-system.md, screens/, mockups/
  guide/<langue>/      guide utilisateur
  benchmarks/          rapports datés : AAAA-MM-JJ-sujet.md
packaging/<système>/   installeurs
scripts/               outils de développement
site/                  page de présentation
src/                   code, une couche par module
tests/                 tests, si le langage les sépare du code
.editorconfig  AGENTS.md  CHANGELOG.md  CLAUDE.md  LICENSE  README.md
```

Un dépôt ne crée que les dossiers dont il a besoin.

## Règles

- **Noms :** en anglais, en minuscules avec des tirets, pour les dossiers et les documents. Exceptions : les fichiers que les outils cherchent sous un nom précis, les noms imposés par le langage dans le code, et le dossier de chaque langue du guide.
- **Code :** dans la couche qui correspond à son rôle, sans dépendance vers une couche que l'architecture lui interdit. Dans l'interface, un dossier par écran plutôt que par sorte de fichier.
- **Tests :** à la place habituelle du langage, avec la même organisation que le code testé.
- **Dépendances et règles de compilation :** à un seul endroit par dépôt.
- **Fichiers générés, secrets et fichiers temporaires :** jamais dans Git.
- **Décisions :** un choix d'architecture a son fichier dans `docs/adr/`. On ne le réécrit pas, on en ajoute un qui le remplace.

## Placer un fichier

1. Cherche un fichier qui joue déjà le même rôle : le nouveau va à côté.
2. Sinon, prends sa place dans la structure. Ne crée pas de dossier à la racine ni de dossier fourre-tout (`utils`, `misc`, `common`).
3. Si aucune place ne convient ou si deux se valent, pose la question.

## Déplacer ou renommer

1. Cherche tout ce qui cite l'ancien chemin : code, compilation, CI, scripts, documents, page de présentation.
2. Déplace avec `git mv`, sans autre changement dans le même commit, puis corrige les références.
3. Garde les identifiants publics (nom de l'exécutable, identifiant de l'application, emplacement des réglages), sauf accord explicite.
4. Relance les vérifications du dépôt et cherche une dernière fois l'ancien chemin.

## Vérifier une modification

Pour chaque fichier ajouté ou déplacé, compare son emplacement et son nom à ces règles. Signale chaque écart avec la place proposée. Ne range pas ce qui est hors de la demande.
