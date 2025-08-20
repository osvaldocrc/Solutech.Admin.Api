using System.Net;
using System.Text.Json;

public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }


    /// <summary>
    /// Método principal del middleware que intercepta cada solicitud HTTP.
    /// Captura cualquier excepción no manejada en la pipeline y la envía
    /// al método de manejo centralizado de errores.
    /// </summary>
    /// <param name="context">El contexto HTTP de la solicitud actual.</param>
    /// <returns>Una tarea asincrónica que representa la ejecución del middleware.</returns>
    public async Task Invoke(HttpContext context)
    {
        try
        {
            // Llama al siguiente middleware
            await _next(context);
        }
        catch (Exception ex)
        {
            // Maneja la excepción
            await HandleExceptionAsync(context, ex);
        }
    }


    /// <summary>
    /// Maneja de manera centralizada las excepciones lanzadas en la pipeline HTTP.
    /// Configura la respuesta HTTP con el código de estado adecuado y un mensaje JSON.
    /// </summary>
    /// <param name="context">El contexto HTTP de la solicitud actual.</param>
    /// <param name="exception">La excepción capturada que se va a manejar.</param>
    /// <returns>Una tarea asincrónica que representa la escritura de la respuesta HTTP.</returns>
    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Tipo de respuesta predeterminada
        var statusCode = HttpStatusCode.InternalServerError;
        var mensaje = exception.Message;

        // Manejo específico según tipo de excepción
        switch (exception)
        {
            case KeyNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                break;
            case InvalidOperationException:
            case Microsoft.EntityFrameworkCore.DbUpdateException:
                statusCode = HttpStatusCode.Conflict;
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var result = JsonSerializer.Serialize(new
        {
            mensaje,
            tipo = exception.GetType().Name
        });

        return context.Response.WriteAsync(result);
    }
}
