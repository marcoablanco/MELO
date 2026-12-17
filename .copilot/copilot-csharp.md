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

4. Métodos, incluidos static, abstract y overrides, por visibilidad:
    - public
    - internal
    - protected
    - private

## Nomenclatura de campos

- Los campos privados usan `camelCase`, sin guion bajo ni otro prefijo.
- Los nombres de variables y campos de servicios conservan el sufijo `Service`
  para identificar su función, por ejemplo `analyticsService`, no `analytics`.

## Inicialización de propiedades

- No asignar valores por defecto inline en propiedades (`public string Name { get; set; } = string.Empty;`). Inicializar siempre en el constructor.
- No uses cuerpos de expresión (`=>`) para propiedades, sus accesores ni métodos;
  usa bloques con llaves. Los lambdas siguen siendo válidos.

## Colecciones

- Usa `List<T>` por defecto para listas. Utiliza otro tipo de colección solo
  cuando sea necesario por su comportamiento o por una API concreta.
- En las llamadas LINQ encadenadas, coloca cada llamada en una línea separada.

## Tipos anónimos

- No uses objetos ni tipos anónimos. Define un tipo con nombre para los datos
  que se necesiten, incluidas las proyecciones de consultas.

## Inferencia de tipos

- Usa `var` cuando el tipo resulte claro por el contexto; si no está claro,
  declara el tipo explícitamente.

## Miembros estáticos

- No uses `static` si no es necesario, aunque el miembro no dependa de la
  instancia.

## Condicionales

- No distribuyas un operador condicional ternario en tres líneas; usa `if` en
  su lugar.
- Usa `IsNotNull()` para comprobar que un valor no es nulo, salvo en consultas
  que requieran expresiones traducibles, como las de Entity Framework.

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