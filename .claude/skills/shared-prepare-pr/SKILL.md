---
name: shared-prepare-pr
description: "Prépare une pull request en suivant les règles du dépôt. À utiliser quand une modification est terminée ou quand on demande d'ouvrir une PR."
---

1. Lis `AGENTS.md` et, s'ils existent, le guide de contribution et le modèle de PR. Leurs règles priment sur ce skill. Relève les commandes de test, le nom des branches, la langue des textes et les fichiers à tenir à jour.
2. Pour une règle absente, reprends l'usage visible dans l'historique Git. Si rien ne permet de trancher, pose la question.
3. Si tu es sur la branche par défaut, crée une branche.
4. Relis le diff : écarte les changements sans rapport, les fichiers générés et les secrets.
5. Lance les vérifications du dépôt. En cas d'échec, corrige ou arrête-toi et explique. Ne désactive jamais un test.
6. Mets à jour uniquement les documents que les règles du dépôt demandent. N'en crée pas de nouveau.
7. Écris chaque message de commit et le titre de la PR selon Conventional Commits, `type(portée facultative): description`, sauf si le dépôt impose une autre norme. Choisis le type d'après l'effet réel du changement et signale une rupture de compatibilité par `!`.
8. Commite, pousse la branche et ouvre la PR, en brouillon sauf règle contraire. Décris ce qui change, pourquoi, et les vérifications réellement lancées.
9. Ne fusionne jamais toi-même.
