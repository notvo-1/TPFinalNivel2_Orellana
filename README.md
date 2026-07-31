# TP Final Nivel 2 - Orellana

Trabajo Práctico Final del curso de C# Nivel 2 (MaxiPrograma). Aplicación de escritorio en C# para la gestión de stock/productos, desarrollada con arquitectura en capas.

## 📋 Descripción

Este proyecto fue desarrollado como trabajo final del curso, aplicando los conceptos vistos durante el nivel: programación orientada a objetos, acceso a datos, y separación de responsabilidades mediante una arquitectura en capas.

La aplicación permite gestionar el stock de productos, incluyendo operaciones como alta, baja, modificación y consulta.

## 🏗️ Arquitectura

El proyecto está organizado en 4 capas:

```
TPFinalNivel2_Orellana/
├── Conecction/      # Capa de conexión a la base de datos
├── Dominio/         # Entidades y modelos del negocio
├── Negocio/         # Lógica de negocio y reglas de validación
├── Presentacion/    # Interfaz de usuario (Windows Forms)
└── .gitignore
```

- **Conecction**: maneja la conexión y las operaciones contra la base de datos (ADO.NET).
- **Dominio**: define las clases/entidades que representan el modelo de datos (por ejemplo, Producto).
- **Negocio**: contiene la lógica de negocio, validaciones y las reglas de la aplicación.
- **Presentacion**: contiene los formularios (Windows Forms) con los que interactúa el usuario.

## 🛠️ Tecnologías utilizadas

- C#
- .NET Framework / Windows Forms
- ADO.NET
- SQL Server

## 🚀 Instalación y ejecución

1. Cloná el repositorio:
   ```bash
   git clone https://github.com/notvo-1/TPFinalNivel2_Orellana.git
   ```
2. Abrí la solución (`.sln`) con Visual Studio.
3. Configurá el string de conexión a la base de datos en la capa `Conecction` según tu entorno.
4. Ejecutá el script de base de datos (si corresponde) para crear las tablas necesarias.
5. Compilá y ejecutá el proyecto desde Visual Studio (F5).

## ✨ Funcionalidades

- Alta de productos
- Baja de productos
- Modificación de productos
- Listado / consulta de stock

## 👤 Autor

**Orellana** - [notvo-1](https://github.com/notvo-1)

## 📄 Licencia

Este proyecto fue desarrollado con fines educativos como trabajo final del curso MaxiPrograma Nivel 2.
