# 🧮 CalculadoraCMD --- Calculadora básica en consola con C

![Badge](https://img.shields.io/badge/Lenguaje-C%23-239120?style=flat&logo=c-sharp&logoColor=white)\
![Badge](https://img.shields.io/badge/Tipo-Consola-blue)\
![Badge](https://img.shields.io/badge/Estado-Completado-brightgreen)

## 📌 Descripción

**CalculadoraCMD** es una aplicación de consola desarrollada en **C#**
que permite realizar operaciones matemáticas básicas de forma rápida y
sencilla.\
El programa utiliza un flujo interactivo donde el usuario ingresa dos
números, elige una operación matemática y recibe el resultado
inmediatamente.

El sistema permite realizar múltiples cálculos gracias a su **bucle
principal**, que pregunta si se desea continuar luego de cada operación.

## ✨ Funcionalidades

✔️ Suma\
✔️ Resta\
✔️ Multiplicación\
✔️ División (con manejo de error al dividir entre 0)\
✔️ Repetición automática de operaciones\
✔️ Limpieza de entradas y prevención básica de errores

## 🛠️ Tecnologías utilizadas

-   **C# (.NET)**\
-   Aplicación de consola\
-   Uso de:
    -   Interpolación de cadenas\
    -   Manejo de nulls (`?.`, `??`)\
    -   Conversión de datos (`Convert.ToDouble`)\
    -   Estructuras de control (`if`, `while`)

## 📂 Estructura del proyecto

    calculadoraCmd/
    │
    ├── Program.cs  // Contiene la lógica completa de la calculadora
    │
    └── README.md   // Documento de información del proyecto

## ▶️ ¿Cómo ejecutar el programa?

1.  Clona este repositorio:

    ``` bash
    git clone https://github.com/TU-USUARIO/calculadoraCmd.git
    ```

2.  Entra a la carpeta:

    ``` bash
    cd calculadoraCmd
    ```

3.  Compila el programa:

    ``` bash
    dotnet build
    ```

4.  Ejecútalo:

    ``` bash
    dotnet run
    ```

## 📘 Ejemplo de uso

    Ingrese el primer número:
    10
    Ingrese el segundo número:
    5
    Ingrese la operación (+, -, *, /):
    *
    El resultado de la multiplicación es: 50

    ¿Desea realizar otra operación? (s/n):
    s

## 🤝 Contribuciones

Si deseas mejorar el proyecto, ¡las contribuciones son bienvenidas!\
Solo realiza un **fork**, crea una rama con tus cambios y envía un
**pull request**.

## ✉️ Autor

**Wilmer Quim**\
Proyecto creado para práctica y aprendizaje en C#.
