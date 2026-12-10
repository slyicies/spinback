# Règles pour les agents

## Git : Commit et Push systématiques

À chaque changement effectué dans le dépôt :

1. **Committer** les modifications en respectant la **convention Angular** ([Angular Commit Message Format](https://github.com/angular/angular/blob/main/CONTRIBUTING.md#commit)) :
   ```
   <type>(<scope>): <description>
   ```
   *(le `<scope>` est optionnel)*

   Types autorisés :
   - `feat`: nouvelle fonctionnalité
   - `fix`: correction de bug
   - `docs`: modification de la documentation uniquement
   - `style`: formatage, espaces, point-virgules, etc. (sans impact sur la logique)
   - `refactor`: refactorisation du code (ni `fix`, ni `feat`)
   - `perf`: amélioration des performances
   - `test`: ajout ou correction de tests
   - `build`: changements affectant le système de build ou les dépendances
   - `ci`: changements de configuration CI
   - `chore`: autres tâches de maintenance
   - `revert`: annulation d'un commit précédent

   Règles de format :
   - Utiliser l'impératif au présent, en minuscules, sans point final (ex. `docs: add Agents.md with git commit and push rule`).

2. **Pousser (`git push`)** immédiatement après chaque commit sur la branche courante.
