// Cotizar ya no decide nada: solo da formato al resultado.
// No cambia cuando aparecen tipos de crédito o cargos nuevos.
public class Cotizador
{
    public string Cotizar(ICotizacion c) =>
        $"{c.Detalle}: total Bs {c.Total:0.00}, cuota Bs {c.Total / c.Meses:0.00}";
}
