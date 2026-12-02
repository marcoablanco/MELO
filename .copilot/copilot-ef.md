# Entity Framework

## Configuración de entidades

- La configuración de cada entidad del `ModelBuilder` debe estar en su propio
  archivo, separada del `DbContext` y de las configuraciones de otras entidades.
- El `DbContext` aplica esas configuraciones desde `OnModelCreating`.
