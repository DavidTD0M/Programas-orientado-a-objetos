# Registro de libros 

Repositorio correspondiente a la actividad de Algoritmos Computacionale.

# Participantes

1. Luis David Herrera Ramírez - 26-ESON-2-001

2. Dauri Alexis Contreras Mora - 26-EISN-2-046

3. Brandhiel Josue Sanchez - 26-ESON-2-013

4. Abdison Azarias Abreu Cruz - 26-ESON-2-005

5. Ruddy Thomas Beras - 26-ESON-2-016

# Descripción

Este proyecto consiste en desarrollar una aplicación de consola utilizando el lenguaje de programación C#, con el propósito de registrar y mostrar información de libros mediante el uso de clases, objetos y arreglos.

El programa cuenta con una clase denominada `Libros`, la cual contiene las propiedades necesarias para almacenar la información de cada libro, como su código, título, autor, año de publicación, editorial y número de páginas.

La aplicación solicita al usuario la cantidad de libros que desea registrar, crea un arreglo de objetos según la cantidad indicada y posteriormente solicita los datos de cada libro mediante el teclado.

Cada registro se almacena en un objeto de la clase `Libros`, el cual es asignado a una posición del arreglo. Al finalizar el registro, el programa recorre el arreglo y muestra en pantalla la información de los libros registrados, identificando cada uno mediante su número correspondiente.

# Datos de Entrada

El programa solicita al usuario los siguientes datos:

- **Cantidad de libros:** número que indica cuántos libros se desean registrar y determina el tamaño del arreglo de objetos.

- **Código:** número entero que permite identificar cada libro.

- **Título:** nombre del libro que se desea registrar.

- **Autor:** nombre del escritor del libro.

- **Año:** año de publicación del libro.

- **Editorial:** nombre de la editorial que publicó el libro.

- **Número de páginas:** cantidad de páginas que contiene el libro.

Todos los datos correspondientes a cada libro son introducidos mediante el teclado.

# Datos que Procesa

El programa realiza los siguientes procesos para registrar y organizar la información:

- **Creación de la clase `Libros`:** define las propiedades que permiten almacenar la información de cada libro, incluyendo código, título, autor, año, editorial y número de páginas.

- **Uso de constructores:** la clase dispone de un constructor vacío y un constructor con parámetros, que permite asignar los valores de las propiedades al crear cada objeto.

- **Creación del arreglo de objetos:** se declara un arreglo denominado `biblioteca`, de tipo `Libros`, cuyo tamaño depende de la cantidad de libros que indique el usuario.

- **Captura de datos:** mediante un ciclo `for`, se solicita la información de cada libro de manera consecutiva.

- **Creación de objetos:** se utilizan los datos ingresados para crear objetos de la clase `Libros`, empleando el constructor con parámetros.

- **Asignación al arreglo:** cada objeto creado se almacena en una posición del arreglo `biblioteca`.

- **Recorrido del arreglo:** se utiliza un ciclo `for` para recorrer todas las posiciones del arreglo y acceder a los datos de los libros registrados.

- **Visualización de información:** se accede a las propiedades de cada objeto para mostrar los datos de los libros en pantalla.

# Datos de Salida

Al finalizar el registro de los libros, el programa muestra en pantalla la información correspondiente a cada uno, incluyendo:

- Número del libro registrado (Libro 1, Libro 2, Libro 3, etc.).
- Código.
- Título.
- Autor.
- Año de publicación.
- Editorial.
- Número de páginas.

Los datos se presentan organizados en pantalla, permitiendo visualizar la información de todos los libros que fueron registrados.

# Tecnología Utilizada

- **Lenguaje de programación:** C#.

# Capturas de Pantalla

<img width="680" height="783" alt="image" src="https://github.com/user-attachments/assets/2667bbbc-d62b-4017-8acd-376bc0b97beb" />


<img width="984" height="115" alt="image" src="https://github.com/user-attachments/assets/a4f4e6d6-0d1f-4e36-81c2-d437c4d313fb" />


<img width="1166" height="195" alt="image" src="https://github.com/user-attachments/assets/96822df7-6351-45d2-826e-92429e04ce76" />


<img width="842" height="436" alt="image" src="https://github.com/user-attachments/assets/93668e6e-6f5b-4919-9109-71010eb0805c" />
