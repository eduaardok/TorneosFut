<h1 align="center">
  <img src="https://api.iconify.design/tabler/ball-football.svg?color=%2322c55e" width="28" valign="middle"/>
  TorneosFut
</h1>

<p align="center">
  Sistema de escritorio para la gestión y administración de torneos de fútbol, desarrollado en C# con Windows Forms.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white" alt=".NET">
  <img src="https://img.shields.io/badge/Windows%20Forms-0078D6?style=flat&logo=windows&logoColor=white" alt="Windows Forms">
  <img src="https://img.shields.io/badge/Visual%20Studio-5C2D91?style=flat&logo=visualstudio&logoColor=white" alt="Visual Studio">
  <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=flat&logo=microsoftsqlserver&logoColor=white" alt="SQL Server">
  <img src="https://img.shields.io/badge/NuGet-004880?style=flat&logo=nuget&logoColor=white" alt="NuGet">
  <img src="https://img.shields.io/github/license/eduaardok/TorneosFut" alt="License">
  <img src="https://img.shields.io/github/last-commit/eduaardok/TorneosFut" alt="Last Commit">
  <img src="https://img.shields.io/github/repo-size/eduaardok/TorneosFut" alt="Repo Size">
</p>

---

## <img src="https://api.iconify.design/tabler/info-circle.svg?color=%2338bdf8" width="20" valign="middle"/> Descripción

**TorneosFut** es una aplicación de escritorio desarrollada en C# que permite organizar y administrar la información relacionada con torneos de fútbol. Está construida con **Visual Studio**, **.NET** y **Windows Forms**.

## <img src="https://api.iconify.design/tabler/school.svg?color=%23f472b6" width="20" valign="middle"/> Datos académicos

- <img src="https://api.iconify.design/tabler/building-bank.svg?color=%2360a5fa" width="16" valign="middle"/> **Universidad:** Universidad Técnica Estatal de Quevedo
- <img src="https://api.iconify.design/tabler/building.svg?color=%23a78bfa" width="16" valign="middle"/> **Facultad:** Ciencias de la Computación
- <img src="https://api.iconify.design/tabler/certificate.svg?color=%2334d399" width="16" valign="middle"/> **Carrera:** Software
- <img src="https://api.iconify.design/tabler/database.svg?color=%23fb923c" width="16" valign="middle"/> **Materia:** Base de Datos

## <img src="https://api.iconify.design/tabler/users-group.svg?color=%23facc15" width="20" valign="middle"/> Integrantes — Grupo CHRS

- Joseph Calderón Saltos
- Humberto Herrera Barco
- Eduardo Reinoso Vélez
- John Silva Triviño

## <img src="https://api.iconify.design/tabler/cpu.svg?color=%23a78bfa" width="20" valign="middle"/> Tecnologías

<p>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/csharp/csharp-original.svg" width="18" valign="middle"/> C#<br>
  <img src="https://cdn.simpleicons.org/dotnet/512BD4" width="18" valign="middle"/> .NET<br>
  <img src="https://api.iconify.design/tabler/app-window.svg?color=%230078D6" width="18" valign="middle"/> Windows Forms<br>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/visualstudio/visualstudio-plain.svg" width="18" valign="middle"/> Visual Studio<br>
  <img src="https://cdn.simpleicons.org/microsoftsqlserver/CC2927" width="18" valign="middle"/> SQL Server<br>
  <img src="https://cdn.simpleicons.org/nuget/004880" width="18" valign="middle"/> NuGet
</p>

## <img src="https://api.iconify.design/tabler/trophy.svg?color=%23facc15" width="20" valign="middle"/> Funcionalidades

- <img src="https://api.iconify.design/tabler/ball-football.svg?color=%2322c55e" width="16" valign="middle"/> Gestión de torneos
- <img src="https://api.iconify.design/tabler/users.svg?color=%2338bdf8" width="16" valign="middle"/> Gestión de equipos
- <img src="https://api.iconify.design/tabler/clipboard-text.svg?color=%23f472b6" width="16" valign="middle"/> Registro y administración de información
- <img src="https://api.iconify.design/tabler/layout-dashboard.svg?color=%23a78bfa" width="16" valign="middle"/> Interfaz gráfica mediante Windows Forms
- <img src="https://api.iconify.design/tabler/chart-bar.svg?color=%23fb923c" width="16" valign="middle"/> Organización de información relacionada con los torneos

## <img src="https://api.iconify.design/tabler/folder-open.svg?color=%23fbbf24" width="20" valign="middle"/> Estructura del proyecto

```text
TorneosFut/
├── Class/          Clases y lógica del sistema
├── Form/           Formularios de la aplicación
├── Properties/      Configuración y propiedades
├── Resources/       Recursos de la aplicación
├── media/           Archivos multimedia
├── Program.cs
├── App.config
├── Settings.cs
├── TorneosFut.csproj
├── TorneosFut.sln
└── packages.config
```

## <img src="https://api.iconify.design/tabler/list-check.svg?color=%2334d399" width="20" valign="middle"/> Requisitos

- Windows
- Visual Studio
- .NET compatible con el proyecto
- SQL Server
- NuGet

## <img src="https://api.iconify.design/tabler/download.svg?color=%2360a5fa" width="20" valign="middle"/> Instalación

**1. Clonar el repositorio**

```bash
git clone https://github.com/eduaardok/TorneosFut.git
```

**2. Entrar al proyecto**

```bash
cd TorneosFut
```

**3. Abrir el proyecto**

Abre el archivo `TorneosFut.sln` con Visual Studio.

**4. Restaurar dependencias**

Visual Studio restaurará automáticamente los paquetes NuGet necesarios.

**5. Configurar la conexión**

Copia `conexion.local.config.ejemplo` en la misma carpeta con el nombre `conexion.local.config` y escribe el servidor, la base y la cuenta de SQL Server de tu equipo. Ese archivo no se sube al repositorio.

**6. Ejecutar**

Presiona `F5` o selecciona **Iniciar** desde Visual Studio.

## <img src="https://api.iconify.design/tabler/license.svg?color=%23f87171" width="20" valign="middle"/> Licencia

Este proyecto está bajo la licencia [MIT](LICENSE).
