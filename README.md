# Sistema de Tickets de Incidencias (Help Desk)
Prueba Técnica para el puesto de Programador Fullstack, realizada por **Bastián Fuentes Gaete**.

## 📄 Acerca del Proyecto
Este repositorio contiene la solución a la prueba técnica para Psinet. Es un sistema de "Help Desk" fullstack que permite a los usuarios registrarse, iniciar sesión y gestionar tickets de incidencias (Crear, Leer, Actualizar y Eliminar).

El proyecto está dividido en dos carpetas principales: `backend` (API con .NET 8) y `frontend` (Cliente con Angular).

## 🛠️ Tecnologías Utilizadas

### Backend
* **.NET 8**
* **Entity Framework Core** para el ORM
* **SQL Server** como motor de base de datos
* **Autenticación y Autorización con JWT** (Guards)
* **Arquitectura de Servicios** y uso de **DTOs** (Data Transfer Objects)
* **Swagger** para la documentación de la API

### Frontend
* **Angular** (v17+)
* **Angular Material** para los componentes de UI
* **Arquitectura Limpia** (Servicios, Interceptor HTTP para JWT, AuthGuards)
* **Variables de Entorno** para la configuración de la API

---

## 📋 Pre-requisitos
Antes de comenzar, asegúrate de tener instalado lo siguiente:
* [.NET 8 SDK](https://dotnet.microsoft.com/es-es/download/dotnet/8.0)
* [Node.js](https://nodejs.org/es) (v18+ o v20+)
* Un motor de base de datos **SQL Server** (Express, Developer, etc.)
* [Angular CLI](https://angular.io/cli) (puedes instalarlo globalmente con `npm install -g @angular/cli`)
* Un IDE de tu preferencia (Visual Studio 2022, VS Code)

---

## 🚀 Instalación y Puesta en Marcha

### 1. Backend (API .NET)

1.  Navega a la carpeta del `backend`.
2.  **Configura la conexión:** Abre el archivo `appsettings.json` y modifica el `ConnectionString` para que apunte a tu instancia local de SQL Server.
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=TU_SERVIDOR;Database=PruebaDB;Trusted_Connection=True;TrustServerCertificate=True;"
    }
    ```
3.  **Aplica las migraciones:** Abre la Consola del Administrador de Paquetes (Package Manager Console) en Visual Studio o usa la terminal de .NET CLI.
    ```bash
    # Usando la Consola del Administrador de Paquetes
    Add-Migration Initial
    Update-Database
    ```
    Esto creará la base de datos `PruebaDB` con las tablas `Usuarios` y `Tickets`.

4.  **Ejecuta la API:**
    ```bash
    dotnet run
    ```
5.  La API estará ejecutándose en `http://localhost:5062`.

### 2. Frontend (Cliente Angular)

1.  Abre una nueva terminal y navega a la carpeta del `frontend`.
2.  **Instala las dependencias:**
    ```bash
    npm install
    ```
3.  **Configura el entorno:** Abre el archivo `src/environments/environment.ts` y asegúrate de que la variable `apiUrl` apunte a la URL del backend.
    ```typescript
    export const environment = {
      production: false,
      apiUrl: 'http://localhost:5062/api'
    };
    ```
4.  **Ejecuta el cliente:**
    ```bash
    npm run start
    ```
5.  Abre tu navegador y visita `http://localhost:4200`.

---

## 🧑‍💻 Guía de Uso
Una vez que ambos servicios (backend y frontend) estén en ejecución:

1.  **Registro:** Navega a la vista de registro y crea un nuevo usuario con un correo y contraseña.
2.  **Inicio de Sesión:** Utiliza las credenciales recién creadas para iniciar sesión. El cliente Angular almacenará automáticamente el token JWT recibido.
3.  **Gestión de Tickets:** Una vez autenticado, serás redirigido al dashboard principal donde podrás realizar las operaciones CRUD (Crear, ver, editar y eliminar) sobre los tickets de incidencia.
