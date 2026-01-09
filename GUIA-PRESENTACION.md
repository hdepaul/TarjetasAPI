# Guía de Presentación - Sistema de Gestión de Tarjetas
**Duración: 30 minutos**

## Mejoras Posibles (según contexto de 2 horas)

### Mejoras Rápidas (si tenés tiempo):

#### 1. Validación de DTOs
```csharp
// CambiarEstadoDTO.cs
using System.ComponentModel.DataAnnotations;

public class CambiarEstadoDTO
{
    [Required(ErrorMessage = "El ID de tarjeta es obligatorio")]
    [Range(1, int.MaxValue, ErrorMessage = "El ID debe ser mayor a 0")]
    public int IdTarjeta { get; set; }

    [Required(ErrorMessage = "El nuevo estado es obligatorio")]
    public int IdNuevoEstado { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio")]
    [StringLength(500, ErrorMessage = "El motivo no puede exceder 500 caracteres")]
    public string MotivoCambio { get; set; } = string.Empty;
}
```

#### 2. Async/await en Angular
```typescript
// Usar async/await en lugar de subscribe para código más limpio
async cargarTarjetas(): Promise<void> {
  try {
    const tarjetas = await firstValueFrom(this.tarjetaService.obtenerTarjetas());
    this.tarjetas = tarjetas.map(t => ({
      ...t,
      estaVencida: this.verificarVencimiento(t.vencimiento)
    }));
    this.aplicarFiltros();
  } catch (error) {
    console.error('Error cargando tarjetas:', error);
  }
}
```

#### 3. Constantes para números mágicos
```csharp
// Domain/Constants/EstadoTarjetaConstants.cs
public static class EstadoTarjetaConstants
{
    public const int HABILITADA = 1;
    public const int BLOQUEADA = 2;
    public const int VENCIDA = 3;
    public const int ROBADA = 4;
    public const int DENUNCIADA = 5;
}
```

### Mejoras para Producción (mencionar en la defensa):

#### 4. Unit Tests
```csharp
public class TarjetaServiceTests
{
    [Fact]
    public async Task CambiarEstadoTarjeta_TarjetaNoExiste_DeberiaLanzarNotFoundException()
    {
        // Arrange
        var mockRepo = new Mock<ITarjetaRepository>();
        mockRepo.Setup(r => r.GetTarjetaByIdAsync(999)).ReturnsAsync((ClienteTarjeta)null);
        var service = new TarjetaService(mockRepo.Object);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CambiarEstadoTarjetaAsync(new CambiarEstadoDTO { IdTarjeta = 999 }));
    }
}
```

#### 5. Paginación
```csharp
public async Task<PagedResult<TarjetaGridDTO>> ObtenerTarjetasPaginadasAsync(int pageNumber, int pageSize)
{
    var query = await _repository.GetAllTarjetasConRelacionesAsync();
    var total = query.Count();
    var items = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

    return new PagedResult<TarjetaGridDTO>
    {
        Items = items.Select(MapToDTO),
        TotalCount = total,
        PageNumber = pageNumber,
        PageSize = pageSize
    };
}
```

#### 6. Logging estructurado
```csharp
_logger.LogInformation("Cambiando estado de tarjeta {IdTarjeta} de {EstadoAnterior} a {EstadoNuevo}",
    dto.IdTarjeta, estadoAnterior, dto.IdNuevoEstado);
```

#### 7. Health Checks
```csharp
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("TarjetasDB"));

app.MapHealthChecks("/health");
```

#### 8. API Versioning
```csharp
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
```

---

## Estructura de Presentación (30 minutos)

### 1. Introducción (2 min)
- "Desarrollé un sistema de gestión de tarjetas de crédito con .NET Core y Angular"
- Mostrar arquitectura general: API REST + Frontend + Base de datos

### 2. Arquitectura y Patrones (8 min) ⭐ **MÁS IMPORTANTE**

```
Diagrama de Arquitectura:

┌─────────────────────────────────────────┐
│         ANGULAR FRONTEND                │
│  - Standalone Components                │
│  - Services con HttpClient              │
│  - Reactive Forms                       │
└──────────────┬──────────────────────────┘
               │ HTTP REST
               ▼
┌─────────────────────────────────────────┐
│         .NET CORE API                   │
│                                         │
│  ┌─────────────────────────────────┐   │
│  │  API Layer (Controllers)        │   │
│  │  - TarjetasController           │   │
│  │  - ErrorHandlingMiddleware      │   │
│  └────────────┬────────────────────┘   │
│               │                         │
│  ┌────────────▼────────────────────┐   │
│  │  Application Layer              │   │
│  │  - TarjetaService (lógica)      │   │
│  │  - DTOs                         │   │
│  │  - Interfaces                   │   │
│  │  - Custom Exceptions            │   │
│  └────────────┬────────────────────┘   │
│               │                         │
│  ┌────────────▼────────────────────┐   │
│  │  Infrastructure Layer           │   │
│  │  - TarjetaRepository (queries)  │   │
│  │  - DbContext (EF Core)          │   │
│  └────────────┬────────────────────┘   │
│               │                         │
│  ┌────────────▼────────────────────┐   │
│  │  Domain Layer                   │   │
│  │  - Entities (modelos)           │   │
│  │  - Enums (CardState)            │   │
│  └─────────────────────────────────┘   │
└──────────────┬──────────────────────────┘
               │
               ▼
         SQL SERVER (Docker)
```

**Patrones Implementados:**
- ✅ **Clean Architecture**: Separación en capas (Domain, Application, Infrastructure, API)
- ✅ **Repository Pattern**: Abstrae acceso a datos
- ✅ **Dependency Injection**: Bajo acoplamiento, fácil testing
- ✅ **DTO Pattern**: Separación entre entidades de BD y respuestas API
- ✅ **Middleware Pattern**: Manejo centralizado de errores
- ✅ **SOLID Principles**:
  - SRP: Cada clase tiene una responsabilidad
  - DIP: Dependemos de abstracciones (interfaces)

### 3. Demo en Vivo (10 min)

**Mostrar en este orden:**

#### a) Swagger (http://localhost:5103/swagger)
- "Documentación automática de la API"
- Mostrar endpoints disponibles
- Ejecutar GET /api/tarjetas

#### b) Angular - Grilla Principal
- Mostrar todas las tarjetas
- Filtrar por estado: "BLOQUEADA"
- Filtrar por documento: mostrar ejemplo
- Cambiar estado de una tarjeta
- Mostrar badge "VENCIDA" en tarjetas vencidas

#### c) Angular - Histórico
- Mostrar histórico de una tarjeta específica
- Explicar que guarda quién cambió qué y cuándo

#### d) Manejo de Errores
- En Swagger, intentar cambiar estado de tarjeta ID 9999 (no existe)
- Mostrar respuesta JSON estructurada con error 404

### 4. Código Destacado (7 min)

**Archivos clave a mostrar:**

#### a) TarjetaService.cs (líneas 62-88) - Lógica de cambio de estado
```csharp
// Destacar:
- Validación con custom exception
- Guardado en histórico
- Transaction implícita con SaveChangesAsync()
```

#### b) ErrorHandlingMiddleware.cs (líneas 19-30) - Manejo global de errores
```csharp
// Destacar:
- Catch centralizado
- Logging automático
- Response estructurado
```

#### c) Program.cs (líneas 19-21) - Dependency Injection
```csharp
// Destacar:
- Registro de servicios
- Scoped lifetime
```

### 5. Preguntas Frecuentes Preparadas (3 min)

#### P: "¿Por qué Clean Architecture?"
**R:** "Separa concerns, facilita testing, permite cambiar tecnologías sin afectar lógica de negocio"

#### P: "¿Por qué no usar try/catch en cada controller?"
**R:** "El middleware centraliza manejo de errores, evita código repetitivo (DRY), garantiza formato consistente de respuestas"

#### P: "¿Cómo testearías esto?"
**R:** "Con mocks de ITarjetaRepository gracias a DI. Puedo testear TarjetaService sin base de datos real"

#### P: "¿Qué falta para producción?"
**R:** "Autenticación/Autorización (JWT), unit tests, paginación, logging estructurado (Serilog), health checks, rate limiting, manejo de concurrencia"

#### P: "¿Por qué Entity Framework?"
**R:** "ORM maduro, type-safe, migrations automáticas, permite cambiar DB engine fácilmente"

#### P: "¿Cómo manejarías concurrencia?"
**R:** "Optimistic concurrency con RowVersion/Timestamp en EF Core, o pessimistic locking con transacciones"

#### P: "¿Por qué no Stored Procedures?"
**R:** "Para este caso, Entity Framework es suficiente. SPs serían útiles para operaciones complejas o legacy systems"

---

## Checklist Pre-Presentación

```bash
# 1. Verificar que todo esté corriendo
docker ps  # SQL Server debe estar up

# 2. Levantar API
cd C:\Development\PruebaTecnica\TarjetasAPI.API
dotnet run

# 3. Levantar Angular
cd C:\Development\PruebaTecnica\TarjetasApp
npm start

# 4. Abrir tabs en Chrome:
# - http://localhost:5103/swagger (API docs)
# - http://localhost:4200 (Angular app)
# - SQL Server Management Studio (para mostrar BD si preguntan)
```

---

## Script de Apertura

**"Buenos días/tardes. Desarrollé un sistema completo de gestión de tarjetas de crédito en 2 horas.**

**Backend**: API REST en .NET Core con Clean Architecture, separando responsabilidades en 4 capas: Domain (entidades), Application (lógica de negocio), Infrastructure (acceso a datos) y API (controllers).

**Frontend**: Angular con standalone components, dos vistas principales: una grilla con filtros para gestionar tarjetas, y otra para consultar histórico de cambios de estado.

**Patrones**: Repository para acceso a datos, Dependency Injection para bajo acoplamiento, DTOs para separar capas, y Middleware para manejo centralizado de errores.

**¿Empezamos con la demo?**"

---

## Tips Durante la Presentación

### ✅ SÍ hacer:
- "No lo implementé por tiempo, pero en producción usaría [solución]"
- "Es un trade-off válido. Elegí [opción A] porque [razón], pero [opción B] también sería válida si [escenario]"
- Reconocer mejoras posibles
- Explicar el "por qué" de cada decisión

### ❌ NO hacer:
- Decir "No sé" sin proponer alternativas
- Inventar respuestas
- Defender decisiones malas sin reconocer mejoras posibles
- Criticar el enunciado del challenge

---

## Ejemplo de Concurrencia

### Problema de Concurrencia en el Sistema

**Escenario:**
Dos operadores intentan cambiar el estado de la MISMA tarjeta al MISMO tiempo:

```
T=0s: Operador A lee tarjeta ID=1 (Estado actual: HABILITADA)
T=1s: Operador B lee tarjeta ID=1 (Estado actual: HABILITADA)
T=2s: Operador A cambia a BLOQUEADA
T=3s: Operador B cambia a ROBADA (pisando el cambio de A!)
```

**Resultado:** El cambio de A se perdió (lost update problem)

### Solución 1: Optimistic Concurrency (Recomendada)

**Implementación con EF Core:**

```csharp
// 1. Agregar campo RowVersion a la entidad
public class ClienteTarjeta
{
    public int IdTarjeta { get; set; }
    public int IdEstadoActual { get; set; }

    [Timestamp]  // ← Campo para detectar cambios concurrentes
    public byte[] RowVersion { get; set; }

    // ... resto de propiedades
}

// 2. Configurar en DbContext
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<ClienteTarjeta>()
        .Property(ct => ct.RowVersion)
        .IsRowVersion();
}

// 3. Manejar el conflicto en el servicio
public async Task<bool> CambiarEstadoTarjetaAsync(CambiarEstadoDTO dto)
{
    try
    {
        var tarjeta = await _repository.GetTarjetaByIdAsync(dto.IdTarjeta);

        if (tarjeta == null)
            throw new NotFoundException("Tarjeta", dto.IdTarjeta);

        await _repository.ActualizarEstadoTarjetaAsync(dto.IdTarjeta, dto.IdNuevoEstado);

        // Si el RowVersion cambió desde que lo leímos, lanza DbUpdateConcurrencyException
        await _repository.SaveChangesAsync();

        return true;
    }
    catch (DbUpdateConcurrencyException)
    {
        throw new BusinessException(
            "Otro usuario modificó esta tarjeta. Por favor, recargue los datos e intente nuevamente."
        );
    }
}
```

**Flujo con Optimistic Concurrency:**
```
T=0s: Operador A lee tarjeta (RowVersion=0x001)
T=1s: Operador B lee tarjeta (RowVersion=0x001)
T=2s: Operador A guarda cambio → RowVersion=0x002 ✅
T=3s: Operador B intenta guardar con RowVersion=0x001
      → ERROR: DbUpdateConcurrencyException ❌
      → Usuario B ve mensaje: "Otro usuario modificó esta tarjeta"
```

### Solución 2: Pessimistic Locking (Para operaciones críticas)

```csharp
public async Task<bool> CambiarEstadoTarjetaAsync(CambiarEstadoDTO dto)
{
    // Iniciar transacción con nivel de aislamiento
    using var transaction = await _context.Database.BeginTransactionAsync(
        IsolationLevel.Serializable
    );

    try
    {
        // Esta query BLOQUEA la fila hasta que termine la transacción
        var tarjeta = await _context.ClienteTarjetas
            .FromSqlRaw("SELECT * FROM CLIENTE_TARJETA WITH (UPDLOCK, ROWLOCK) WHERE ID_TARJETA = {0}", dto.IdTarjeta)
            .FirstOrDefaultAsync();

        if (tarjeta == null)
            throw new NotFoundException("Tarjeta", dto.IdTarjeta);

        tarjeta.IdEstadoActual = dto.IdNuevoEstado;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

**Flujo con Pessimistic Locking:**
```
T=0s: Operador A lee y BLOQUEA tarjeta
T=1s: Operador B intenta leer → ESPERA ⏳
T=2s: Operador A guarda y LIBERA lock ✅
T=3s: Operador B ahora puede leer → Ve estado actualizado por A
```

### Comparación:

| Aspecto | Optimistic | Pessimistic |
|---------|-----------|-------------|
| **Performance** | ✅ Mejor (no bloquea) | ❌ Peor (bloquea) |
| **Uso** | Conflictos RAROS | Conflictos FRECUENTES |
| **Complejidad** | ✅ Simple | ❌ Más compleja |
| **UX** | Usuario ve error | Usuario espera |
| **Deadlocks** | ✅ No ocurren | ❌ Pueden ocurrir |

### Recomendación para tu proyecto:

**Usar Optimistic Concurrency** porque:
- Es poco probable que dos operadores cambien la misma tarjeta al mismo tiempo
- Mejor performance
- Más simple de implementar
- EF Core lo maneja automáticamente con `[Timestamp]`

---

## Endpoints de la API

### GET /api/tarjetas
Obtiene todas las tarjetas con información completa

### GET /api/tarjetas/cliente/{idCliente}/no-vencidas
Obtiene tarjetas no vencidas de un cliente específico

### GET /api/tarjetas/estados
Obtiene estados activos disponibles para cambio de estado

### PUT /api/tarjetas/cambiar-estado
Cambia el estado de una tarjeta y registra en histórico

**Body:**
```json
{
  "idTarjeta": 1,
  "idNuevoEstado": 2,
  "motivoCambio": "Cliente reportó robo"
}
```

### GET /api/tarjetas/historial/{idTarjeta}
Obtiene el histórico de cambios de estado de una tarjeta específica

---

## Principales Fortalezas del Proyecto

1. ✅ **Arquitectura limpia y escalable**
2. ✅ **Separación de responsabilidades**
3. ✅ **Manejo centralizado de errores**
4. ✅ **Código testeable (gracias a DI)**
5. ✅ **Documentación automática (Swagger)**
6. ✅ **Frontend reactivo con filtros**
7. ✅ **Histórico completo de cambios**
8. ✅ **Validación de reglas de negocio**

---

## Posibles Debilidades (y cómo defenderlas)

### "No tiene autenticación"
**R:** "Por el scope de 2 horas me enfoqué en la funcionalidad core. En producción implementaría JWT con roles (Admin, Operador) para controlar quién puede cambiar estados"

### "No tiene tests"
**R:** "La arquitectura está preparada para testing. Gracias a DI puedo mockear ITarjetaRepository fácilmente. En producción agregaría xUnit con tests unitarios y de integración"

### "No maneja concurrencia"
**R:** "Correcto. En producción agregaría Optimistic Concurrency con RowVersion en EF Core para evitar lost updates cuando dos usuarios editan la misma tarjeta"

### "No tiene paginación"
**R:** "Para el volumen esperado en 2 horas no era crítico. En producción implementaría paginación server-side con Skip/Take y retornaría PagedResult con total de registros"
