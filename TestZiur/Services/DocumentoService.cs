using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using TestZiur.Configuration;
using TestZiur.Models;
using TestZiur.Services.Interfaces;

namespace TestZiur.Services;

public class DocumentoService : IDocumentoService
{
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _apiSettings;
    private readonly ILogger<DocumentoService> _logger;

    public DocumentoService(
        HttpClient httpClient,
        IOptions<ApiSettings> apiSettings,
        ILogger<DocumentoService> logger)
    {
        _httpClient = httpClient;
        _apiSettings = apiSettings.Value;
        _logger = logger;
    }

    public async Task<List<Documento>> GetDocumentosAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync(_apiSettings.DocumentosEndpoint, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new DocumentoServiceException(
                    BuildStatusCodeMessage(response.StatusCode),
                    new HttpRequestException(response.ReasonPhrase, null, response.StatusCode));
            }

            var documentos = await response.Content.ReadFromJsonAsync<List<Documento>>(cancellationToken);
            return documentos ?? [];
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Tiempo de espera agotado al consultar {Endpoint}.", _apiSettings.DocumentosEndpoint);
            throw new DocumentoServiceException(
                "La API tardó demasiado en responder. Intenta nuevamente.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de conexión al consultar {Endpoint}.", _apiSettings.DocumentosEndpoint);
            throw new DocumentoServiceException(
                "No fue posible conectarse con la API de documentos.", ex);
        }
        catch (DocumentoServiceException)
        {
            throw;
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Error inesperado al procesar la respuesta de {Endpoint}.", _apiSettings.DocumentosEndpoint);
            throw new DocumentoServiceException(
                "No fue posible procesar la información de documentos.", ex);
        }
    }

    private static string BuildStatusCodeMessage(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.Unauthorized => "No autorizado: el token de acceso no es válido.",
        HttpStatusCode.NotFound => "El recurso solicitado no fue encontrado.",
        HttpStatusCode.InternalServerError => "La API presentó un error interno.",
        _ => $"La API respondió con el código {(int)statusCode}."
    };
}
