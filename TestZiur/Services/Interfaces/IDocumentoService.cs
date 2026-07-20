using TestZiur.Models;

namespace TestZiur.Services.Interfaces;

public interface IDocumentoService
{
    /// <summary>
    /// Obtiene los documentos desde la API de Ziur Software.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelar la operación en curso.</param>
    Task<List<Documento>> GetDocumentosAsync(CancellationToken cancellationToken = default);
}
