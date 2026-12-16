# Guía de estilo de XAML

Estas instrucciones adaptan la
[guía de estilo de XAML](https://github.com/marcoablanco/XamlStyleGuide/blob/main/wiki/XamlStyleGuide.md)
para los archivos de MAUI de este proyecto. Su objetivo es facilitar la lectura
y mantener un estilo reconocible, no imponer reglas sin excepciones. Conserva
las convenciones habituales de XAML y usa criterio: una excepción está
justificada cuando mejora claramente la legibilidad.

## Responsabilidad

El XAML define únicamente la composición y apariencia estática de la pantalla.
No uses bindings, triggers, `VisualStateManager`, animaciones ni otros
mecanismos que cambien dinámicamente la interfaz en XAML. Toda gestión dinámica
va en C#; la gestión de la pantalla y la forma de mostrar los datos
corresponden al code-behind, según la
[guía de arquitectura](copilot-architecture.md).

No declares ni asignes manejadores de eventos en XAML.

Los textos localizados estáticos se asignan en XAML mediante `Static`, sin
prefijo `x:` al usar el namespace global, a las propiedades tipadas de
`Strings.Text`; por ejemplo, `{Static strings:Text.Loading}`. No se asignan
desde el constructor del code-behind. Todas las páginas deben declarar un
`Title` localizado en XAML usando `{x:Static strings:Text.Title}`; reserva
`x:Static` para el título y usa `Static` sin prefijo en el resto.

## Formato

- No incluyas la declaración XML (`<?xml ... ?>`) en los archivos XAML.
- Los nombres de `x:Name` llevan el tipo de control como prefijo, no como
  sufijo. Para etiquetas, usa `Lbl`, por ejemplo `LblMessage`; para controles
  de entrada, incluido `EntryControl`, usa `Txt`,
  por ejemplo `TxtName`.
- Usa `xmlns="http://schemas.microsoft.com/dotnet/maui/global"` en las páginas.
  Los controles compartidos se registran mediante `XmlnsDefinition` en
  `Notelo.App\GlobalUsings.cs` y se usan sin prefijo. Mantén `xmlns:x`
  para las directivas de XAML.
- Utiliza tabulaciones para la sangría; esto también facilita la lectura con
  herramientas de accesibilidad. Alinea los atributos de continuación con el
  primer atributo del elemento.
- En el elemento raíz, declara cada espacio de nombres en una línea.
- Agrupa los atributos por categoría y comienza cada categoría en una nueva
  línea. Coloca `x:Name`, `StyleType` y `ValidationType`, cuando estén
  presentes, en la primera línea, en ese orden. El estilo va a continuación de
  los identificadores en la primera línea.
- Añade `HorizontalOptions` y `VerticalOptions` solo cuando el diseño lo
  necesite; no las declares por rutina ni para repetir sus valores por defecto.
  Cuando estén presentes, colócalas en una línea propia al final de los
  atributos, primero `HorizontalOptions` y después `VerticalOptions`, sin
  otras propiedades en esa línea. No es necesario declarar ambas.
- Procura no superar los 120 caracteres por línea. Si los atributos de una
  categoría son numerosos o largos, distribúyelos entre varias líneas sin
  alterar su orden.

```xml
<EntryControl x:Name="TxtValue" StyleType="Numeric" ValidationType="Required, NonNegativeInteger"
              Hint="{Static strings:Text.Value}" />

<ButtonControl x:Name="SearchButton" AutomationId="SearchButton"
                        FontSize="18"
                        Margin="5,10,5,0"
                        HorizontalOptions="Center" VerticalOptions="Center" />
```

## Orden de los atributos

Coloca los grupos en este orden, omitiendo los que no correspondan:

1. Identificadores, como `x:Name`, `x:Key` y `AutomationId`, seguidos de
   `Style`, `StyleClass`, `StyleType` y `ValidationType`. El estilo va al
   principio porque puede aportar propiedades que no se ven en el elemento y
   ayudar a identificar su función.
2. Propiedades adjuntas del contenedor, como `Grid.Row` y `Grid.ColumnSpan`.
3. Propiedades propias y comunes del control que no correspondan a su posición;
   mantén juntas las que estén relacionadas, como texto, color y fuente.
4. Propiedades de diseño, como bordes y tamaños, para que sean fáciles de
   localizar al modificar el aspecto.
5. Propiedades de posición, como `TranslationX`.
6. Solo si el diseño lo requiere, `HorizontalOptions` y/o `VerticalOptions`,
   en una línea propia al final y en ese orden, sin otras propiedades.
   No las añadas por rutina ni para repetir sus valores por defecto.

Algunas propiedades, como `Margin` o `HeightRequest`, pueden encajar en más de
un grupo. Sitúalas donde resulten más fáciles de leer en cada contexto; no
fuerces una clasificación rígida si dificulta la lectura.

```xml
<LabelControl x:Name="LblTitle" AutomationId="LblTitle" Style="{StaticResource HeaderLabelStyle}"
                       Grid.Row="1" Grid.ColumnSpan="2"
                       TextColor="{StaticResource HeaderTextColor}"
                       FontAttributes="Bold" FontSize="20"
                       Margin="12,8"
                       HorizontalOptions="Start" VerticalOptions="Center" />
```

## Propiedades expresadas como elementos

Dentro de un control, coloca primero las propiedades estáticas expresadas como
elementos que configuren su apariencia, como los recursos. Deja después las
propiedades que contienen su contenido visual, como `Content`, `Children` o
`ItemTemplate`, para que la configuración sea visible antes del contenido.

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/maui/global"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Notelo.App.Features.Example.ExamplePage">
	<ContentPage.Resources>
		<Color x:Key="HeaderTextColor">Black</Color>
	</ContentPage.Resources>
	<ContentPage.Content>
		<LabelControl TextColor="{StaticResource HeaderTextColor}" />
	</ContentPage.Content>
</ContentPage>
```
