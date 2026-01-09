# Sistema de Gestión de Tarjetas de Crédito

Sistema completo de gestión de tarjetas de crédito desarrollado con .NET Core (Backend) y Angular (Frontend).

## Tecnologías Utilizadas

### Backend
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server 2022
- Clean Architecture (Domain, Application, Infrastructure, API)

### Frontend
- Angular (última versión)
- TypeScript
- CSS
- HttpClient para consumo de API

### Infraestructura
- Docker (SQL Server y Redis)
- SQL Server 2022 en contenedor

## Estructura del Proyecto

```
PruebaTecnica/
├── TarjetasAPI.Domain/          # Entidades del dominio y enums
├── TarjetasAPI.Application/     # DTOs, Interfaces, Servicios
├── TarjetasAPI.Infrastructure/  # DbContext, Repositorios
├── TarjetasAPI.API/             # Controllers, Program.cs
└── TarjetasApp/                 # Aplicación Angular
    └── src/app/
        ├── models/              # Interfaces TypeScript
        ├── services/            # Servicios HTTP
        └── components/          # Componentes Angular
            ├── tarjeta-grid/    # Gestión de tarjetas
            └── historial-grid/  # Histórico de cambios
```

## Funcionalidades Implementadas

### 1. Menú Principal
- Navegación entre dos vistas:
  - **Gestión de Tarjetas**: Grilla principal con filtros y cambio de estado
  - **Histórico de Cambios**: Consulta del histórico de una tarjeta específica

### 2. Grilla de Gestión de Tarjetas

#### Características:
- ✅ Muestra todas las tarjetas con datos descriptivos (nombres en vez de IDs)
- ✅ Indica claramente si está **VENCIDA** o **VIGENTE** con badges de colores
- ✅ Muestra el estado actual de cada tarjeta con badge
- ✅ **Filtros implementados:**
  - Por estado de la tarjeta (HABILITADA, BLOQUEADA, etc.)
  - Por número de documento del titular
  - Botón para limpiar filtros
- ✅ Selección de una tarjeta a la vez para cambiar su estado
- ✅ Modal para cambiar estado con:
  - Selector de nuevo estado (solo estados activos con ACTIVO = 1)
  - Campo para motivo del cambio
  - Validación de campos requeridos
- ✅ Actualización automática de la grilla después del cambio
- ✅ Indicador visual de tarjeta vencida (fila con fondo rojo claro)

### 3. Grilla de Histórico de Cambios

#### Características:
- ✅ Selector de tarjeta para consultar su histórico
- ✅ Información completa de la tarjeta seleccionada:
  - Número de tarjeta
  - Titular
  - Cliente
  - Estado actual
- ✅ Tabla con historial de cambios mostrando:
  - **Fecha y hora completa** del cambio (con hora, minutos y segundos)
  - Estado anterior (badge naranja)
  - Estado nuevo (badge verde)
  - Motivo del cambio
- ✅ Ordenado por fecha más reciente primero
- ✅ Mensaje cuando no hay histórico para una tarjeta

## Arquitectura Backend

### Clean Architecture
El backend sigue los principios de Clean Architecture con separación de responsabilidades:

- **Domain**: Entidades y enumerados
  - `Cliente`, `InfoTarjeta`, `ClienteTarjeta`, `EstadoTarjeta`, `HistorialTarjeta`
  - `CardState` enum (HABILITADA, BLOQUEADA, VENCIDA, ROBADA, DENUNCIADA)

- **Application**: Lógica de negocio
  - DTOs: `TarjetaGridDTO`, `EstadoDTO`, `CambiarEstadoDTO`, `HistorialTarjetaDTO`
  - Interfaces: `ITarjetaRepository`, `ITarjetaService`
  - Servicios: `TarjetaService`

- **Infrastructure**: Acceso a datos
  - `TarjetasDbContext` con Entity Framework
  - `TarjetaRepository` implementa patrón Repository

- **API**: Endpoints REST
  - `TarjetasController` con inyección de dependencias

### Endpoints Disponibles

```
GET    /api/tarjetas                                      - Obtener todas las tarjetas
GET    /api/tarjetas/cliente/{idCliente}/no-vencidas      - Obtener tarjetas no vencidas de un cliente
GET    /api/tarjetas/estados                              - Obtener estados activos (ACTIVO = 1)
PUT    /api/tarjetas/cambiar-estado                       - Cambiar estado de una tarjeta
GET    /api/tarjetas/historial/{idTarjeta}                - Obtener histórico de una tarjeta específica
```

## Base de Datos

### Tablas
- **CLIENTE**: Datos del cliente
- **INFO_TARJETA**: Información de la tarjeta (número, vencimiento, CVV)
- **CLIENTE_TARJETA**: Relación cliente-tarjeta con estado actual
- **ESTADO_TARJETA**: Estados disponibles con campo ACTIVO
- **HIST_TARJETA**: Histórico de cambios de estado con fecha/hora completa

### Estados de Tarjeta (Enum CardState)
1. HABILITADA
2. BLOQUEADA
3. VENCIDA
4. ROBADA
5. DENUNCIADA

### Campo ACTIVO
El campo `ACTIVO` en la tabla `ESTADO_TARJETA`:
- **1 (true)**: El estado está habilitado y puede ser seleccionado al cambiar estado
- **0 (false)**: El estado está deshabilitado y no aparece como opción

## Características Técnicas Importantes

### Backend
1. **Dependency Injection**: Todos los servicios y repositorios usan DI
2. **Patrón Repository**: Separación entre lógica de negocio y acceso a datos
3. **DTOs**: Transformación de entidades a objetos de transferencia
4. **CORS**: Configurado para aceptar peticiones desde `http://localhost:4200`
5. **DateTime Completo**: El campo `FECHA_CAMBIO` incluye hora, minutos y segundos

### Frontend
1. **Componentes Standalone**: Uso de la nueva sintaxis de Angular
2. **Reactive Programming**: Uso de Observables para llamadas HTTP
3. **Two-Way Binding**: Para formularios y filtros
4. **Conditional Rendering**: Mostrar/ocultar vistas según el estado
5. **CSS Moderno**: Flexbox, Grid, y diseño responsive

## Configuración

### 1. Docker (SQL Server)

El archivo `docker-compose.yml` en `C:\Development\TestProyect\` contiene:
- SQL Server 2022
- Redis

**Iniciar contenedores:**
```bash
cd C:\Development\TestProyect
docker-compose up -d
```

### 2. Base de Datos

**String de conexión (en appsettings.json):**
```json
{
  "ConnectionStrings": {
    "TarjetasDB": "Server=localhost,1433;Database=TarjetasDB;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;"
  }
}
```

**Script de base de datos:**
`C:\Development\TestProyect\database\TarjetasDB-Setup.sql`

### 3. Backend API

**Compilar:**
```bash
cd C:\Development\PruebaTecnica
dotnet build
```

**Ejecutar:**
```bash
cd C:\Development\PruebaTecnica\TarjetasAPI.API
dotnet run
```

La API estará disponible en: `http://localhost:5103`

### 4. Frontend Angular

**Instalar dependencias (si es necesario):**
```bash
cd C:\Development\PruebaTecnica\TarjetasApp
npm install
```

**Ejecutar en modo desarrollo:**
```bash
ng serve
```

La aplicación estará disponible en: `http://localhost:4200`

**Compilar para producción:**
```bash
ng build
```

## Flujo de Uso

### Gestión de Tarjetas
1. Acceder a la aplicación en `http://localhost:4200`
2. La vista "Gestión de Tarjetas" se carga por defecto
3. Usar los filtros para buscar tarjetas específicas:
   - Por estado (ej: "HABILITADA", "BLOQUEADA")
   - Por documento del titular
4. Click en "Cambiar Estado" de cualquier tarjeta
5. Seleccionar el nuevo estado de la lista desplegable
6. Opcionalmente ingresar el motivo del cambio
7. Click en "Guardar Cambio"
8. La grilla se actualiza automáticamente mostrando el nuevo estado

### Consultar Histórico
1. Click en la pestaña "Histórico de Cambios"
2. Seleccionar una tarjeta del desplegable
3. Ver el histórico completo de cambios de estado
4. Cada cambio muestra:
   - Fecha y hora exacta (DD/MM/YYYY HH:MM:SS)
   - Estado anterior y nuevo con colores distintivos
   - Motivo del cambio si fue especificado

## Validaciones Implementadas

### Backend
- Validación de existencia de tarjeta antes de cambiar estado
- Solo estados con `ACTIVO = 1` son devueltos para selección
- Registro automático en histórico con fecha/hora completa
- Actualización transaccional del estado actual

### Frontend
- Campo "Nuevo Estado" es requerido
- No se puede guardar sin seleccionar un estado válido
- Filtros actualizan en tiempo real
- Validación de tarjeta seleccionada antes de cargar histórico
- Formato de fecha localizado (español argentino)

## Características de UX/UI

1. **Feedback Visual**:
   - Loader mientras se cargan datos
   - Fila seleccionada con fondo destacado
   - Tarjetas vencidas con fondo rojo claro
   - Badges de colores para estados

2. **Diseño Responsive**:
   - Tablas con scroll horizontal en pantallas pequeñas
   - Formularios adaptables
   - Menú responsive

3. **Colores Distintivos**:
   - **VENCIDA**: Rojo (badges y filas)
   - **VIGENTE**: Verde
   - **Estado Actual**: Azul
   - **Estado Anterior en Histórico**: Naranja
   - **Estado Nuevo en Histórico**: Verde

## Notas Importantes

1. **SQL Server**: Debe estar corriendo en Docker antes de ejecutar la API
2. **Puerto de API**: La configuración actual usa `http://localhost:5000`
3. **CORS**: Configurado para aceptar solo `http://localhost:4200`
4. **Histórico**: Se guarda automáticamente cada vez que se cambia el estado de una tarjeta
5. **Fecha/Hora**: El histórico incluye hora, minutos y segundos del cambio
6. **Estados Activos**: Solo los estados con `ACTIVO = 1` aparecen en el selector

## Próximos Pasos Sugeridos

- [ ] Agregar autenticación y autorización
- [ ] Implementar paginación en las grillas
- [ ] Agregar exportación a Excel/PDF
- [ ] Implementar notificaciones en tiempo real
- [ ] Agregar pruebas unitarias e integración
- [ ] Configurar CI/CD
- [ ] Agregar logging centralizado

## Soporte

Para cualquier problema o consulta, revisar:
1. Los logs de la API en la consola
2. La consola del navegador (F12) para errores de Angular
3. El estado de los contenedores Docker: `docker ps`
4. La conexión a SQL Server: verificar que el contenedor esté corriendo

---

**Desarrollado para Desafío Técnico**
**Fecha**: Enero 2026
