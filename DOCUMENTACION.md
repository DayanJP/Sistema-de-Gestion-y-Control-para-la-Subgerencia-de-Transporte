# Sistema de Gestión y Control para la Subgerencia de Transporte

## 📋 Descripción General

Este es un sistema integral desarrollado para la **Subgerencia de Transporte** como proyecto del curso **Programación II (2025-I)**. El sistema permite la gestión, supervisión y control de operativos de transporte, incluyendo la administración de conductores, inspectores, vehículos, multas y auditoría de operaciones.

---

## 👥 Equipo Desarrollador

- **Gabriela Estefania Cohaila Alvarado**
- **Stevie Gerald Marca Aguilar**
- **Mauricio Arian Choqueña Choque**
- **Dayan Elvis Jahuira Pilco**

---

## 🛠️ Tecnologías Utilizadas

### Lenguaje Principal
- **C# (.NET Framework)** - 100% del código

### Framework y Librerías
- **.NET Framework** (Desktop Application)
- **Windows Forms** - Interfaz de usuario
- **SQL Server** - Base de datos
- **RDLC Reports** - Generación de reportes
- **Azure.Core** - Servicios en la nube
- **Azure.Identity** - Autenticación
- **BouncyCastle.Cryptography** - Seguridad y criptografía
- **NuGet Packages** - Gestión de dependencias

---

## 📁 Estructura del Proyecto

```
Sistema-de-Gestion-y-Control-para-la-Subgerencia-de-Transporte/
│
├── PGII_CONTROL_DE_TRANSPORTE/          # Proyecto Principal (UI/Presentación)
│   ├── FrmConductores/                  # Formulario de Conductores
│   ├── FrmInspectores/                  # Formulario de Inspectores
│   ├── FrmOperativos/                   # Formulario de Operativos
│   ├── FrmMulta/                        # Formulario de Multas
│   ├── FrmUsuarios/                     # Formulario de Usuarios
│   ├── FrmReportes/                     # Formulario de Reportes
│   ├── InicioDeSesion/                  # Módulo de Autenticación
│   ├── MenuDeInicio/                    # Menú Principal
│   ├── Auditoria/                       # Módulo de Auditoría
│   ├── Estadistica/                     # Módulo de Estadísticas
│   ├── Vehiculos/                       # Gestión de Vehículos
│   ├── Reporte/                         # Reportes RDLC
│   ├── Resources/                       # Recursos visuales
│   ├── Properties/                      # Propiedades del proyecto
│   ├── App.config                       # Configuración de aplicación
│   ├── PGII_CONTROL_DE_TRANSPORTE.csproj
│   ├── Program.cs                       # Punto de entrada
│   └── UPT_TRABAJO_INSPECTORESDataSet   # Conjuntos de datos XML
│
├── clsEntidad/                          # Capa de Entidades (Modelos)
│   ├── clsUsuario_CE.cs
│   ├── clsConductor_CE.cs
│   ├── clsInspectores_CE.cs
│   ├── clsVehiculo_CE.cs
│   ├── clsOperativo_CE.cs
│   ├── clsMulta_CE.cs
│   ├── clsReporte_CE.cs
│   ├── clsAuditoriaInspector_CE.cs
│   ├── clsAuditoriaInspectores_CE.cs
│   ├── clsAuditoriaMultas_CE.cs
│   ├── clsFotoFacial_CE.cs
│   ├── clsSesion.cs
│   └── clsEntidad.csproj
│
├── clsNegocio/                          # Capa de Negocio (Lógica)
│   ├── clsUsuario_CN.cs
│   ├── clsConductor_CN.cs
│   ├── clsInspectores_CN.cs
│   ├── clsVehiculo_CN.cs
│   ├── clsOperativo_CN.cs
│   ├── clsMulta_CN.cs
│   ├── clsReporte_CN.cs
│   ├── clsEstadistica_CN.cs
│   ├── clsAuditoria_CN.cs
│   ├── clsAuditoriaInspectores_CN.cs
│   ├── clsAuditoriaMultas_CN.cs
│   ├── clsFotoFacial_CN.cs
│   ├── clsReniec_CN.cs
│   └── clsNegocio.csproj
│
├── clsDatos/                            # Capa de Datos (Acceso a BD)
│   ├── clsConexion.cs                   # Conexión a SQL Server
│   ├── clsUsuario_DB.cs
│   ├── clsConductor_DB.cs
│   ├── clsInspectores_DB.cs
│   ├── clsVehiculo_DB.cs
│   ├── clsOperativo_DB.cs
│   ├── clsMultas_DB.cs
│   ├── clsReporte_DB.cs
│   ├── clsEstadistica_DB.cs
│   ├── clsAuditoria_DB.cs
│   ├── clsAuditoriaInspectores_DB.cs
│   ├── clsAuditoriaMultas_DB.cs
│   ├── clsFotoFacial_DB.cs
│   ├── clsApiReniec.cs                  # Integración API RENIEC
│   ├── DatabaseHelper.cs
│   └── clsDatos.csproj
│
├── PGII_CONTROL_DE_TRANSPORTE.sln       # Solución Visual Studio
├── GrupoTransporte_integrantes.txt      # Información del grupo
├── upt_TrabajoInspectores.bak           # Backup de base de datos
└── packages/                            # Paquetes NuGet
```

---

## 🏗️ Arquitectura del Sistema

El proyecto utiliza una **Arquitectura de 3 Capas**:

### 1. **Capa de Presentación (UI)**
- **Proyecto:** `PGII_CONTROL_DE_TRANSPORTE`
- **Tecnología:** Windows Forms
- Formularios para gestión de:
  - Conductores
  - Inspectores
  - Operativos
  - Vehículos
  - Multas
  - Usuarios
  - Reportes
- Módulo de autenticación y control de sesiones
- Generación de reportes con RDLC

### 2. **Capa de Negocio**
- **Proyecto:** `clsNegocio`
- Implementa la lógica de negocio
- Validaciones y reglas de negocio
- Procesamiento de datos
- Clases con sufijo `_CN` (Clase Negocio)

### 3. **Capa de Datos**
- **Proyecto:** `clsDatos`
- Acceso a la base de datos SQL Server
- Operaciones CRUD (Create, Read, Update, Delete)
- Conexión y gestión de transacciones
- Integración con API RENIEC para validación de datos
- Clases con sufijo `_DB` (Database)

### 4. **Capa de Entidades**
- **Proyecto:** `clsEntidad`
- Define los modelos de datos
- Clases con sufijo `_CE` (Clase Entidad)
- Propiedades y atributos del dominio

---

## 💾 Base de Datos

### Sistema Gestor
- **SQL Server** (Base de datos relacional)
- Archivo de backup: `upt_TrabajoInspectores.bak`

### Entidades Principales
1. **Usuarios** - Administración de usuarios del sistema
2. **Conductores** - Datos de conductores
3. **Inspectores** - Información de inspectores de transporte
4. **Vehículos** - Registro de vehículos
5. **Operativos** - Control de operaciones de transporte
6. **Multas** - Registro de infracciones y multas
7. **Reportes** - Generación de reportes estadísticos
8. **Auditoría** - Historial de cambios en el sistema

---

## ⚙️ Funcionalidades Principales

### 1. **Gestión de Usuarios**
- Registro y autenticación de usuarios
- Control de permisos y roles
- Cierre de sesión

### 2. **Gestión de Conductores**
- Crear, consultar, actualizar y eliminar conductores
- Validación con API RENIEC
- Gestión de fotos faciales
- Historial de infracciones

### 3. **Gestión de Inspectores**
- Crear y mantener registro de inspectores
- Asignación a operativos
- Auditoría de actividades

### 4. **Gestión de Vehículos**
- Registro de vehículos
- Datos técnicos y de propiedad
- Estado y disponibilidad

### 5. **Operativos de Transporte**
- Crear y planificar operativos
- Asignación de inspectores
- Registro de actividades

### 6. **Sistema de Multas**
- Registro de infracciones
- Cálculo automático de multas
- Estado de pago

### 7. **Reportes y Estadísticas**
- Reportes por período (día, mes, año)
- Generación en formato RDLC
- Estadísticas de operativos
- Auditoría de cambios

### 8. **Módulo de Auditoría**
- Registro de todas las operaciones
- Historial de cambios
- Rastreo de usuarios

---

## 📊 Reportes Disponibles

El sistema incluye los siguientes reportes RDLC:

1. **ReportOperativosHoy.rdlc** - Operativos del día actual
2. **ReportOperativosMes.rdlc** - Operativos del mes
3. **ReportOperativosAño.rdlc** - Operativos del año
4. **ReporteCompletoHoy.rdlc** - Reporte completo del día
5. **ReporteCompletoMes.rdlc** - Reporte completo del mes
6. **ReporteCompletoAño.rdlc** - Reporte completo del año
7. **ReporteMulta.rdlc** - Reporte de multas

---

## 🔐 Seguridad

- **Autenticación:** Sistema de login con validación de credenciales
- **Criptografía:** Utiliza BouncyCastle.Cryptography
- **Sesiones:** Control de sesiones de usuario
- **Auditoría:** Registro de todas las operaciones
- **Validación:** Integración con API RENIEC para validar datos

---

## 📦 Dependencias Principales

```xml
<!-- Paquetes NuGet utilizados -->
- Azure.Core (v1.38.0)
- Azure.Identity (v1.11.4)
- BouncyCastle.Cryptography (v2.4.0)
```

---

## 🚀 Requisitos del Sistema

### Hardware Mínimo
- Procesador: Intel Core i3 o equivalente
- RAM: 4 GB
- Espacio en disco: 500 MB

### Software Requerido
- **.NET Framework 4.7.2+**
- **SQL Server 2016 o superior**
- **Visual Studio 2016 o superior** (para desarrollo)
- **Windows 7 o superior**

---

## 📖 Cómo Usar

### 1. **Instalación**
1. Clonar el repositorio
2. Restaurar la base de datos desde `upt_TrabajoInspectores.bak`
3. Configurar la cadena de conexión en `App.config`
4. Compilar la solución en Visual Studio

### 2. **Ejecución**
1. Ejecutar `PGII_CONTROL_DE_TRANSPORTE.exe`
2. Ingresar credenciales de usuario
3. Acceder al menú principal

### 3. **Configuración de Base de Datos**
- Editar `App.config` con los datos de conexión:
```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Server=YOUR_SERVER;Database=UPT_TRABAJO_INSPECTORES;User Id=sa;Password=YOUR_PASSWORD;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

---

## 🔧 Estructura de Clases

### Patrón de Nombramiento
- **Entidades:** `cls[Nombre]_CE.cs`
- **Negocio:** `cls[Nombre]_CN.cs`
- **Datos:** `cls[Nombre]_DB.cs`

### Ejemplo: Gestión de Usuarios
```
clsUsuario_CE.cs    → Define propiedades del usuario
clsUsuario_CN.cs    → Lógica de validación y negocio
clsUsuario_DB.cs    → Operaciones con la base de datos
```

---

## 📝 Notas de Desarrollo

- La solución está organizada en 4 proyectos separados para mantener la separación de responsabilidades
- Se utiliza SQL Server como gestor de base de datos
- Los reportes se generan con Microsoft Reporting Services (RDLC)
- La integración con API RENIEC permite validar datos de conductores
- El sistema mantiene un registro de auditoría completo de todas las operaciones

---

## ⚠️ Consideraciones Importantes

1. **Base de Datos:** Asegúrate de restaurar el backup `upt_TrabajoInspectores.bak` antes de ejecutar
2. **Conexión:** Verifica la cadena de conexión en `App.config`
3. **Permisos:** El usuario de SQL Server debe tener permisos suficientes
4. **Licencias:** Respeta las licencias de las librerías utilizadas

---

## 📞 Soporte

Para preguntas o problemas relacionados con el proyecto, contacta al equipo de desarrollo:
- Gabriela Estefania Cohaila Alvarado
- Stevie Gerald Marca Aguilar
- Mauricio Arian Choqueña Choque
- Dayan Elvis Jahuira Pilco

---

## 📄 Licencia

Proyecto académico - Programación II (2025-I)

---

**Última actualización:** Marzo 2026
