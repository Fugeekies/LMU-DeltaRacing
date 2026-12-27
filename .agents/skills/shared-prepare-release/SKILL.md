---
name: shared-prepare-release
description: "Prépare la prochaine version d'un projet (numéro, notes, contrôles) sans la publier. À utiliser avant une release."
---

1. Lis dans `AGENTS.md` et la documentation comment ce dépôt numérote et publie ses versions. Ces règles priment sur ce skill.
2. Trouve la dernière version publiée (tags, releases) et compare-la aux numéros écrits dans le dépôt. Signale tout écart.
3. Liste les changements depuis cette version à partir des commits et des PR fusionnées. N'invente aucun changement.
4. Propose le prochain numéro selon la règle du dépôt et justifie-le en une phrase. Sans règle, propose le versionnage sémantique et demande l'accord.
5. Écris les notes de version pour les utilisateurs. Si le dépôt tient un journal des changements, range-y les entrées sous le nouveau numéro.
6. Lance les vérifications du dépôt et signale ce qui bloque la publication.
7. Arrête-toi là : ne crée ni tag ni release sans un accord explicite.
