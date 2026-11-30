# ✈️ ViajaYa — Sistema de Gestión de Viajes

<p align="center">
  <strong>Una plataforma web para gestionar servicios y operaciones de una agencia de viajes.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-11.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 11">
  <img src="https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4?style=for-the-badge&logo=blazor&logoColor=white" alt="Blazor">
  <img src="https://img.shields.io/badge/Entity%20Framework%20Core-ORM-6B3FA0?style=for-the-badge" alt="Entity Framework Core">
  <img src="https://img.shields.io/badge/C%23-Language-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C Sharp">
  <img src="https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white" alt="Bootstrap 5">
</p>

---

## 📌 Acerca del proyecto

**ViajaYa** es una aplicación web desarrollada como proyecto académico de Ingeniería en Sistemas. Su objetivo es facilitar la administración de una agencia de viajes mediante una plataforma que centraliza la información de clientes, agentes, aerolíneas, destinos, hoteles, vuelos y reservas.

El sistema cuenta con dos roles diferenciados — **Administrador** y **Cliente** — cada uno con su propia experiencia dentro de la plataforma.

## 🎯 Objetivos

- Centralizar la información de los servicios turísticos.
- Facilitar la administración de clientes y agentes.
- Organizar la información de vuelos, hoteles y destinos.
- Gestionar las reservas de vuelos y hoteles, incluyendo su cancelación.
- Permitir que los clientes reserven y consulten sus propios servicios de forma autónoma.
- Generar reportes en PDF de cada módulo del sistema.
- Ofrecer una interfaz sencilla y adaptable a diferentes dispositivos, construida 100% con Bootstrap.

## 👤 Roles de usuario

| Rol | Acceso |
|---|---|
| **Administrador** | Acceso total: CRUD de Clientes, Agentes, Aerolíneas, Destinos, Hoteles, Vuelos, Reservas de vuelo y Reservas de hotel, además de la generación de reportes PDF por entidad. |
| **Cliente** | Puede reservar vuelos y hoteles, consultar el estado de sus reservas ("Mis Reservas") y cancelarlas si lo necesita. |

Al registrarse, **todo usuario nuevo se crea automáticamente con el rol Cliente**. El primer usuario Administrador se crea automáticamente al iniciar la aplicación (ver sección [Credenciales de administrador](#-credenciales-de-administrador-primer-arranque)).

- Usuario no autenticado → vista pública de bienvenida (`/`).
- Login/registro → redirige automáticamente a `/Admin` o `/Cliente` según el rol.

## 🚀 Funcionalidades principales

| Módulo | Descripción |
|---|---|
| 👥 Clientes | Registro, consulta, edición y eliminación de clientes. |
| 🧑‍💼 Agentes | Administración de los agentes de viajes. |
| ✈️ Aerolíneas | Gestión de las aerolíneas disponibles. |
| 🌎 Destinos | Administración de destinos turísticos. |
| 🏨 Hoteles | Gestión de información de hoteles. |
| 🛫 Vuelos | Registro y administración de vuelos. |
| 🎫 Reservas de vuelos | Gestión de reservas relacionadas con vuelos (admin) y autoservicio de reserva/cancelación (cliente). |
| 🛎️ Reservas de hoteles | Administración de reservas de alojamiento (admin) y autoservicio de reserva/cancelación (cliente). |
| 📄 Reportes PDF | Generación de reportes descargables por entidad desde cada módulo administrativo. |

## 🛠️ Tecnologías utilizadas

- **C#** — Lenguaje principal de programación.
- **.NET 11** — Plataforma de desarrollo.
- **Blazor Razor Components** — Desarrollo de la interfaz web.
- **Interactive Server** — Modelo de interactividad.
- **Entity Framework Core** — Acceso y gestión de datos (SQLite).
- **ASP.NET Core Identity** — Autenticación, roles y gestión de usuarios.
- **Bootstrap 5 + Bootstrap Icons** — Diseño y estructura visual (sin CSS personalizado).
- **BlazorBootstrap** — Notificaciones (Toasts).
- **QuickGrid** — Presentación de información en tablas, con paginación y filtros.
- **QuestPDF** — Generación de reportes en PDF.
- **Git y GitHub** — Control de versiones.

## 🏗️ Arquitectura del proyecto

La solución está organizada en diferentes proyectos para separar las responsabilidades:

```text
ViajaYa/
│
├── ViajaYa/
│   ├── Components/
│   │   ├── Account/           (Login, Registro, gestion de cuenta - Identity)
│   │   ├── Layout/
│   │   └── Pages/
│   │       ├── AgentePages/
│   │       ├── AerolineaPages/
│   │       ├── ClientePages/
│   │       ├── DestinoPages/
│   │       ├── HotelPages/
│   │       ├── ReservaHotelPages/
│   │       ├── ReservaVueloPages/
│   │       ├── VueloPages/
│   │       ├── ReservarPages/      (autoservicio de reserva del cliente)
│   │       ├── MisReservasPages/   (consulta y cancelacion del cliente)
│   │       ├── InicioAdmin.razor   (dashboard /Admin)
│   │       └── InicioCliente.razor (dashboard /Cliente)
│   │
│   ├── Endpoints/
│   │   └── ReportesEndpoints.cs   (endpoints de descarga de reportes PDF)
│   │
│   └── wwwroot/
│
├── ViajaYa.Data/
│
├── ViajaYa.Services/
│   └── Reportes/                  (ReporteService, generacion de PDF con QuestPDF)
│
├── ViajaYa.Tests/
│
└── ViajaYa.sln
```

**Separación de responsabilidades:**

- `ViajaYa`: aplicación web, componentes de interfaz y endpoints.
- `ViajaYa.Data`: acceso y persistencia de datos.
- `ViajaYa.Services`: lógica y operaciones del sistema, incluyendo generación de reportes.
- `ViajaYa.Tests`: proyecto destinado a las pruebas.

## 💻 Requisitos

Para ejecutar el proyecto necesitas:

- Windows, Linux o macOS.
- Visual Studio 2022 o Visual Studio Code.
- SDK de .NET 11.
- Git.

## ⚙️ Instalación y ejecución

**1. Clonar el repositorio**

```bash
git clone URL_DEL_REPOSITORIO
```

**2. Entrar a la carpeta del proyecto**

```bash
cd ViajaYa
```

**3. Restaurar los paquetes**

```bash
dotnet restore
```

**4. Configurar el usuario Administrador inicial**

La aplicación crea automáticamente el primer usuario Administrador al arrancar, leyendo las credenciales desde **User Secrets** (nunca se guardan en el código ni en el repositorio). Configuralas así, parado en la carpeta del proyecto `ViajaYa` (el de inicio):

```bash
dotnet user-secrets init
dotnet user-secrets set "AdminSeed:Email" "admin@viajaya.com"
dotnet user-secrets set "AdminSeed:Password" "TuPasswordSegura123!"
```

> Cada integrante del equipo debe correr estos comandos una vez en su propia máquina.

**5. Compilar la solución**

```bash
dotnet build
```

**6. Ejecutar la aplicación**

```bash
dotnet run --project ViajaYa
```

La dirección local de acceso se mostrará en la consola al iniciar la aplicación. Al arrancar por primera vez, EF Core aplica las migraciones automáticamente y crea la base de datos SQLite si no existe.

## 🔑 Credenciales de administrador (primer arranque)

| Email | Contraseña |
|---|---|
| *(la que configures en `AdminSeed:Email`)* | *(la que configures en `AdminSeed:Password`)* |

> Este usuario solo se crea automáticamente si **todavía no existe ningún usuario con rol Administrador** en la base. Cualquier usuario adicional debe registrarse desde la aplicación (queda como Cliente) y, si se necesita otro Administrador, promoverlo manualmente desde la base de datos.

## 🧪 Pruebas

El proyecto incluye un módulo independiente para pruebas.

Para ejecutar las pruebas disponibles:

```bash
dotnet test
```

## 🎨 Interfaz de usuario

ViajaYa cuenta con una interfaz enfocada en la experiencia del usuario, construida **exclusivamente con clases de Bootstrap** (sin hojas de estilo personalizadas):

- Diseño moderno con identidad visual azul.
- Navegación organizada entre módulos, separada por rol (Administrador/Cliente).
- Formularios para registrar y modificar información.
- Tablas con paginación y filtros para consultar registros.
- Tarjetas con bordes redondeados y sombras suaves.
- Modales de confirmación nativos de Bootstrap para acciones destructivas (eliminar, cancelar).
- Diseño adaptable a diferentes tamaños de pantalla.
- Reportes PDF descargables desde cada módulo.

## 📚 Estado del proyecto

**En desarrollo**

El proyecto continúa evolucionando mediante mejoras en la interfaz, organización del código y funcionalidades de los diferentes módulos.

## 👨‍💻 Autores

Este proyecto fue desarrollado en colaboración por:

### Williams Rafael Sánchez Acosta

- GitHub: [@Williamsanchez056](https://github.com/Williamsanchez056)

### Dan Luis

- GitHub: [@Danluis](https://github.com/Danluis)

**Proyecto académico — Ingeniería en Sistemas**

---

<p align="center">
  ✈️ <strong>ViajaYa</strong>
  <br>
  <em>Tu próximo destino comienza aquí.</em>
</p>
