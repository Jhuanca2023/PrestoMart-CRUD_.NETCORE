# PrestoMart-CRUD_.NETCORE

Sistema de gestión CRUD para productos y categorías desarrollado con **ASP.NET Core MVC**. Proporciona una interfaz moderna e intuitiva para el control de inventario, asegurando eficiencia y persistencia de datos mediante **MySQL**.

## Características Principales
- **Gestión de Productos**: Listado, creación, visualización de detalles, edición y eliminación.
- **Gestión de Categorías**: Organización jerárquica de ítems para una mejor administración.
- **Interfaz Premium**: Diseño visualmente atractivo utilizando CSS personalizado y componentes dinámicos.
- **Validación de Datos**: Implementación de validaciones en el servidor y cliente para integridad de información.

## Tecnologías Utilizadas
- **Backend**: .NET 9.0 (ASP.NET Core MVC)
- **Persistencia**: Entity Framework Core con **Pomelo.EntityFrameworkCore.MySql**
- **Base de Datos**: MySQL
- **Frontend**: Razor Views, CSS3, JavaScript
- **Arquitectura**: Model-View-Controller (MVC)

## Estructura del Proyecto
```text
PrestomartCrud/
├── Controllers/         # Lógica de control para Productos y Categorías
├── Data/                # Contexto de base de datos (ApplicationDbContext)
├── Models/              # Entidades de datos y ViewModels
├── Views/               # Vistas Razor para la interfaz de usuario
│   ├── Products/        # Vistas relacionadas a productos
│   ├── Categories/      # Vistas relacionadas a categorías
│   └── Shared/          # Componentes y Layouts compartidos
├── wwwroot/             # Archivos estáticos (CSS, JS, Imágenes)
├── appsettings.json     # Configuración de cadena de conexión
└── Program.cs           # Punto de entrada y configuración de servicios
```

## Instalación y Configuración

### 1. Requisitos Previos
- [.NET SDK 9.0](https://dotnet.microsoft.com/download/dotnet/9.0)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)

### 2. Clonar Repositorio
```bash
git clone https://github.com/Jhuanca2023/PrestoMart-CRUD_.NETCORE.git
```

### 3. Configuración de Base de Datos
Localizar el archivo `appsettings.json` y actualizar la cadena de conexión con las credenciales locales de MySQL:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=bd_crud;user=root;password=TU_PASSWORD"
}
```

### 4. Ejecución de Migraciones
Abrir la terminal en la raíz del proyecto y ejecutar los siguientes comandos para crear la base de datos y las tablas:

```bash
dotnet ef database update
```

### 5. Iniciar Aplicación
```bash
dotnet run
```

## Capturas de Pantalla

### Productos

#### Listado de Productos
![Product List](screanshort/Product_List.png)

#### Creación de Productos
![Product Create](screanshort/Product_Create.png)

#### Detalle de Producto
![Product Detail](screanshort/Product_Detail.png)

#### Eliminación de Producto
![Product Delete](screanshort/Product_Delete.png)

### Categorías

#### Listado de Categorías
![Category List](screanshort/Category_List.png)

#### Creación de Categorías
![Category Create](screanshort/Category_Create.png)


---
Desarrollado como una solución robusta para la gestión de inventarios.
