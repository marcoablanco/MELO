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

## Formato

- Utiliza tabulaciones para la sangría; esto también facilita la lectura con
  herramientas de accesibilidad. Alinea los atributos de continuación con el
  primer atributo del elemento.
- En el elemento raíz, declara cada espacio de nombres en una línea.
- Agrupa los atributos por categoría y comienza cada categoría en una nueva
  línea. Cuando los identificadores y el estilo estén presentes, coloca el estilo
  a continuación de los identificadores en la primera línea.
- Procura no superar los 120 caracteres por línea. Si los atributos de una
  categoría son numerosos o largos, distribúyelos entre varias líneas sin
  alterar su orden.

```xml
<controls:ButtonControl x:Name="SearchButton" AutomationId="SearchButton"
                        FontSize="18"
                        Margin="5,10,5,0" HorizontalOptions="Center" VerticalOptions="Center" />
```

## Orden de los atributos

Coloca los grupos en este orden, omitiendo los que no correspondan:

1. Identificadores, como `x:Name`, `x:Key` y `AutomationId`, seguidos de
   `Style` y `StyleClass`. El estilo va al principio porque puede aportar
   propiedades que no se ven en el elemento y ayudar a identificar su función.
2. Propiedades adjuntas del contenedor, como `Grid.Row` y `Grid.ColumnSpan`.
3. Propiedades propias y comunes del control que no correspondan a su posición;
   mantén juntas las que estén relacionadas, como texto, color y fuente.
4. Propiedades de diseño, como bordes y tamaños, para que sean fáciles de
   localizar al modificar el aspecto.
5. Propiedades de posición y alineación, como `TranslationX`,
   `HorizontalOptions` y `VerticalOptions`.

Algunas propiedades, como `Margin` o `HeightRequest`, pueden encajar en más de
un grupo. Sitúalas donde resulten más fáciles de leer en cada contexto; no
fuerces una clasificación rígida si dificulta la lectura.

```xml
<controls:LabelControl x:Name="TitleLabel" AutomationId="TitleLabel" Style="{StaticResource HeaderLabelStyle}"
                       Grid.Row="1" Grid.ColumnSpan="2"
                       TextColor="{StaticResource HeaderTextColor}"
                       FontAttributes="Bold" FontSize="20"
                       Margin="12,8" HorizontalOptions="Start" VerticalOptions="Center" />
```

## Propiedades expresadas como elementos

Dentro de un control, coloca primero las propiedades estáticas expresadas como
elementos que configuren su apariencia, como los recursos. Deja después las
propiedades que contienen su contenido visual, como `Content`, `Children` o
`ItemTemplate`, para que la configuración sea visible antes del contenido.

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:controls="clr-namespace:Melo.App.Controls"
             x:Class="Melo.App.Features.Example.ExamplePage">
	<ContentPage.Resources>
		<Color x:Key="HeaderTextColor">Black</Color>
	</ContentPage.Resources>
	<ContentPage.Content>
		<controls:LabelControl TextColor="{StaticResource HeaderTextColor}" />
	</ContentPage.Content>
</ContentPage>
```
