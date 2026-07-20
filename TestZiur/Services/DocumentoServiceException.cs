namespace TestZiur.Services;

public class DocumentoServiceException : Exception
{
    public DocumentoServiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
