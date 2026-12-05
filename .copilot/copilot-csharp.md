# Guía de estilo de C#

## Orden de miembros en C#

Cuando generes clases C#, sigue este orden:

1. Campos
    - public const
    - public static
    - public readonly

    - internal const
    - internal static
    - internal readonly

    - protected const
    - protected static
    - protected readonly

    - private const
    - private static
    - private readonly

2. Constructores
    - public
    - internal
    - protected
    - private

3. Propiedades
    - public
    - internal
    - protected
    - private

4. Métodos static
    - public
    - internal
    - protected
    - private

5. Métodos abstract

6. Overrides
    - public override
    - internal override
    - protected override


7. Métodos de instancia
    - public
    - internal
    - protected
    - private

## Inicialización de propiedades

- No asignar valores por defecto inline en propiedades (`public string Name { get; set; } = string.Empty;`). Inicializar siempre en el constructor.

## Colecciones

- Usa `List<T>` por defecto para listas. Utiliza otro tipo de colección solo
  cuando sea necesario por su comportamiento o por una API concreta.

## Validación de cadenas

- Usa `EnsureNotNullOrEmpty()` para validar cadenas obligatorias. También
  rechaza cadenas formadas únicamente por espacios en blanco.

## Nomenclatura de archivos y clases

Todos los archivos y sus clases deben terminar con un sufijo que indique **qué son**. El nombre del archivo debe
coincidir siempre con el nombre del tipo que contiene.

Sufijos a utilizar:

| Sufijo                 | Uso                                                        |
|------------------------|------------------------------------------------------------|
| `Model`                | Entidades y objetos de dominio o de estado                 |
| `Service`              | Lógica de aplicación, orquestación y almacenes             |
| `Repository`           | Acceso a datos persistidos                                 |
| `Db` / `DbContext`     | Contextos de base de datos                                 |
| `Enum`                 | Enumeraciones                                              |
| `Formatter`            | Conversores de formato de salida                           |
| `Parser`               | Conversores de formato de entrada                          |
| `Serializer`           | Conversión bidireccional                                   |
| `Generator`            | Generación de conjuntos derivados                          |
| `Validator`            | Reglas de validación                                       |
| `Factory`              | Creación de objetos                                        |
| `Extensions`           | Métodos de extensión                                       |
| `Bootstrapper`         | Arranque y registro de dependencias                        |
| `Options` / `Settings` | Configuración                                              |
| `Page`                 | Páginas de la aplicación                                   |
| `Control`              | Controles personalizados                                   |
| `View`                 | Secciones de una página con ViewModel propio               |
| `ViewModel`            | Modelos de vista de MAUI                                   |
| `Tests`                | Clases de pruebas unitarias. `EloCalculatorServiceTests`   |
| `IntegrationTests`     | Clases de pruebas de integración                           |

- Para clases base, usa el prefijo `Base` y el sufijo correspondiente, como
  `BaseViewModel` o `BaseService`. Se admiten excepciones justificadas.