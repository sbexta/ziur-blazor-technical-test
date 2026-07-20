# TestZiur - Prueba Técnica Ziur Software

## Descripción del proyecto

Aplicación **Blazor Web App** (render mode Interactive Server) desarrollada como prueba técnica para Ziur Software. Consume la API REST de Ziur mediante autenticación Bearer Token y muestra el listado de documentos en una tabla, con manejo de estados de carga, sin datos y error, siguiendo una arquitectura en capas (UI / Servicios / Modelos / Configuración) con inyección de dependencias.

Se eligió Interactive Server (en vez de WebAssembly) para mantener el Bearer Token en el servidor y evitar exponer credenciales al cliente.

## Características

- Consumo de API REST mediante `IHttpClientFactory` / `HttpClient` tipado.
- Autenticación Bearer Token configurada centralmente en `Program.cs`.
- Tabla responsive con Bootstrap (orden por Código, hover, encabezado destacado).
- Indicador de carga, estado vacío y estado de error, sin excepciones visibles en pantalla.
- Manejo explícito de errores HTTP (timeout, 401, 404, 500).
- Configuración mediante Options Pattern con validación al iniciar (`ValidateOnStart`).
- Logging estructurado con `ILogger<T>`.

## Tecnologías

- .NET 8
- Blazor Web App (Interactive Server)
- Bootstrap 5
- `IHttpClientFactory` / `HttpClient` tipado
- `System.Text.Json`
- Options Pattern (`IOptions<ApiSettings>`)
- Inyección de dependencias nativa de .NET
- `ILogger<T>`

## Arquitectura

```
TestZiur
├── Components
│   ├── Layout                  Layout general de la app
│   ├── Pages
│   │      Home.razor           Página que consume el servicio y muestra la tabla
│   └── Shared
│          DocumentosTable.razor   Componente reutilizable de tabla (recibe List<Documento>)
│
├── Models
│      Documento.cs             Modelo con Codigo, Descripcion, VActiva
│
├── Services
│      Interfaces
│           IDocumentoService.cs
│      DocumentoService.cs      Consume la API, deserializa y traduce errores HTTP
│      DocumentoServiceException.cs
│
├── Configuration
│      ApiSettings.cs           BaseUrl, DocumentosEndpoint y Token (vía appsettings)
│
├── Program.cs                  Registro de DI, Options Pattern y HttpClient tipado con Bearer
└── appsettings.json
```

La página `Home.razor` únicamente invoca `IDocumentoService` y delega el renderizado de la tabla al componente `DocumentosTable`, sin lógica de presentación ni de consumo de API dentro del componente de tabla.

## Configuración

El token y la URL base de la API se leen desde configuración (sección `ApiSettings`), nunca están escritos dentro del servicio:

```json
{
  "ApiSettings": {
    "BaseUrl": "https://mainserver.ziursoftware.com/",
    "DocumentosEndpoint": "Ziur.API/basedatos_01/ZiurServiceRest.svc/api/DocumentosFillsCombos",
    "Token": ""
  }
}
```

`appsettings.json` se versiona con el `Token` vacío a propósito, ya que este repositorio es público y el Bearer Token no debe quedar expuesto en el código. El valor real se configura localmente mediante **User Secrets** de .NET (fuera del control de versiones):

```
dotnet user-secrets set "ApiSettings:Token" "TU_TOKEN_AQUI"
```

(Alternativa: variable de entorno `ApiSettings__Token`.)

> Nota: para la evaluación puede utilizarse el Bearer Token suministrado en el enunciado de la prueba técnica.

## Ejecución

Requisitos: .NET SDK 8.0.

```
dotnet restore
dotnet user-secrets set "ApiSettings:Token" "TU_TOKEN_AQUI"
dotnet run
```

La app queda disponible en la URL que indique la consola (por defecto `https://localhost:xxxx`).

## Capturas de pantalla

**Listado de documentos** — tabla ordenada por Código, con hover, encabezado Bootstrap y `VActiva` mostrado como Sí/No:

![Listado de documentos](docs/screenshots/home.png)

## Manejo de errores

`DocumentoService` captura timeouts y errores HTTP (401, 404, 500, y otros códigos no exitosos) y los traduce en un mensaje controlado mediante `DocumentoServiceException`, que la UI muestra como una alerta Bootstrap sin romper la aplicación ni exponer excepciones en pantalla.

## Decisiones técnicas

- **Interactive Server en vez de WebAssembly**: el `HttpClient` con el Bearer Token vive en el servidor, evitando exponer el token al navegador y simplificando el consumo de la API.
- **`AddHttpClient<IDocumentoService, DocumentoService>`**: `BaseAddress`, `Timeout` (30s) y los headers `Authorization`/`Accept` se configuran una sola vez en `Program.cs`, no dentro del servicio — este último solo conoce la ruta relativa del endpoint.
- **Validación de configuración al arrancar** (`ValidateDataAnnotations().ValidateOnStart()`): si falta `BaseUrl`, `DocumentosEndpoint` o `Token` en la configuración, la aplicación falla inmediatamente al iniciar en vez de fallar en el primer request.
- **`CancellationToken` en `GetDocumentosAsync`**: permite cancelar la operación en curso (por ejemplo si el usuario navega fuera de la página) sin tratarlo como un error de negocio.
- **Excepción propia (`DocumentoServiceException`)**: separa errores de infraestructura (HTTP, timeout, deserialización) de la lógica de UI, que solo necesita mostrar `ex.Message` en una alerta.
- **Componentización de la tabla**: `DocumentosTable.razor` es un componente de presentación puro (recibe `List<Documento>`), reutilizable y sin acoplamiento al servicio HTTP.

## Uso de herramientas de Inteligencia Artificial

Durante el desarrollo se utilizaron herramientas de asistencia como **Claude AI** para acelerar la generación de la estructura base y la implementación de las distintas fases del proyecto, siguiendo en todo momento revisión y validación manual del código, la arquitectura y el comportamiento de la aplicación.

## Licencia

Proyecto desarrollado exclusivamente como prueba técnica para Ziur Software.
