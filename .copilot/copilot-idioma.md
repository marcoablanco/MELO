# Idioma y recursos

- Escribe todo el código y sus comentarios en inglés, incluidos los comentarios
  de documentación XML, como `summary`.
- Escribe la documentación del proyecto en español.
- Todos los textos visibles para el usuario deben estar en archivos `.resx`
  dentro de la feature o el servicio que los necesite. El idioma base de los
  recursos es el inglés. Los logs y errores internos que no se muestren al
  usuario no necesitan estar en `.resx`.
- Organiza los recursos en una carpeta `Strings` propia de cada feature o
  servicio, con `Text.resx` y `Text.Designer.cs` generado mediante
  `ResXFileCodeGenerator`. Usa las propiedades tipadas de `Text`, sin crear
  un `ResourceManager` manual.
- Los idiomas admitidos son inglés (recurso base) y español (`Text.es.resx`).
  Cada archivo de recursos debe contener todas las claves en todos los idiomas
  admitidos. Al añadir o modificar una clave, actualiza sus traducciones en el
  mismo cambio y comprueba que no falten claves en ningún idioma.
