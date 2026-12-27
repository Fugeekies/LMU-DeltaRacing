---
name: shared-update-dependencies
description: "Met à jour les dépendances d'un dépôt et vérifie les failles connues. À utiliser quand on demande une mise à jour des dépendances ou un contrôle de sécurité des paquets."
---

1. Lis `AGENTS.md` : commandes de test, versions figées et raisons. Une version figée volontairement ne change pas sans accord.
2. Repère les gestionnaires de paquets présents dans le dépôt, y compris les actions utilisées par la CI.
3. Avec leurs propres commandes, liste les versions en retard et les failles connues. Si un outil manque, dis-le au lieu de deviner.
4. Lance les tests avant toute modification, pour connaître l'état de départ.
5. Applique d'abord les corrections de sécurité, puis les mises à jour mineures. Relance les tests après chaque groupe.
6. Pour une version majeure, lis les notes de version, résume ce qui casse et demande l'accord avant de l'appliquer.
7. Termine par un tableau : paquet, ancienne version, nouvelle version, raison. Ajoute ce qui reste en retard et pourquoi.
