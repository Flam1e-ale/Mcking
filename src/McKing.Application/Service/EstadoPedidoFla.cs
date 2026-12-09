using McKing.Application.Enums;
using McKing.Application.Exceptions;
namespace McKing.Application.Service;

    public class EstadoPedidoFla
    {
        private static readonly IReadOnlyDictionary<EstadoPedido, EstadoPedido[]> Permitidas =
        new Dictionary<EstadoPedido, EstadoPedido[]>
        {
          [EstadoPedido.PendientePago] = [EstadoPedido.Confirmado, EstadoPedido.Cancelado],
            [EstadoPedido.Confirmado] = [EstadoPedido.EnPreparacion, EstadoPedido.Cancelado],
            [EstadoPedido.EnPreparacion] = [EstadoPedido.Listo],
            [EstadoPedido.Listo] = [EstadoPedido.Entregado],
            [EstadoPedido.Entregado] = [],
            [EstadoPedido.Cancelado] = []  
        };
        public static bool PuedeTransicionar(EstadoPedido actual, EstadoPedido nuevo) =>
        Permitidas.TryGetValue(actual, out var siguientes) && siguientes.Contains(nuevo);

         public static IReadOnlyList<EstadoPedido> Siguientes(EstadoPedido actual) =>
        Permitidas.TryGetValue(actual, out var siguientes) ? siguientes : [];

        public static void Validar(EstadoPedido actual, EstadoPedido nuevo)
    {
        if (PuedeTransicionar(actual, nuevo)) return;

        var siguientes = Permitidas.TryGetValue(actual, out var s) ? s : [];
        var permitidos = siguientes.Length == 0
            ? "ninguno (estado final)"
            : string.Join(", ", siguientes);

        throw Exceptions.AppException.Conflicto(
            $"El pedido está en estado '{actual}' y no puede pasar a '{nuevo}'. Estados posibles: {permitidos}."
            );
    }
    }
