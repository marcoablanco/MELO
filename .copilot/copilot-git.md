# Repositorio y Git

El repositorio es la herramienta del usuario para **revisar** los cambios del agente.
Las operaciones de escritura de Git por parte de la IA están prohibidas.

**Nunca ejecutes:**

- `git commit`, `git push`
- `git add` / staging de cualquier tipo
- `git reset`, `git revert`, `git checkout`, `git restore`, `git stash`
- `git merge`, `git rebase`, `git cherry-pick`
- `git branch`, `git switch`, `git tag`
- `git clean`, ni borrado masivo de archivos versionados

**Sí puedes usar** comandos de sólo lectura para orientarte: `git status`, `git diff`,
`git log`, `git show`.

Regla: la IA deja sus cambios **en el árbol de trabajo, sin indexarlos**. El usuario puede
indexar cambios mientras la IA trabaja; ver cambios indexados durante la ejecución es
normal y no requiere detenerse ni modificar el índice. El usuario decide qué se commitea
y cuándo. Si crees que conviene un commit, propónlo; no lo hagas.
