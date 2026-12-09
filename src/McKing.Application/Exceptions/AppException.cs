namespace McKing.Application.Exceptions;

    public sealed class AppException:Exception
    {
    public int StatusCode { get; }

    private AppException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
    //datos invalidos o no siguia la regla
     public static AppException Validacion(string mensaje) => new(400, mensaje);

     //El pedido o producto no existe   
     public static AppException NoExiste(string mensaje) => new(404, mensaje);

     //TRansacion de estado no permitido      
     public static AppException Conflicto(string mensaje) => new(409, mensaje);
    }
