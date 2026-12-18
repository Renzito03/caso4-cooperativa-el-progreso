// Valoración 02 - Caso 4: Cooperativa El Progreso (cotización de créditos)
// Reorganizado con Strategy (tipo de crédito) y Decorator (cargos opcionales).
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var cotizador = new Cotizador();

// --- Las 4 líneas originales: la salida debe ser idéntica ---
Console.WriteLine(cotizador.Cotizar(
    new CotizacionBase(TiposCredito.Obtener("CONSUMO"), 10000, 12)));

Console.WriteLine(cotizador.Cotizar(
    new SeguroDesgravamen(
        new CotizacionBase(TiposCredito.Obtener("VIVIENDA"), 60000, 24))));

Console.WriteLine(cotizador.Cotizar(
    new ComisionApertura(
        new SeguroDesgravamen(
            new CotizacionBase(TiposCredito.Obtener("MICROCREDITO"), 4000, 10)))));

Console.WriteLine(cotizador.Cotizar(
    new ComisionApertura(
        new CotizacionBase(TiposCredito.Obtener("CONSUMO"), 6000, 6))));

// --- Paso 5: los dos cambios pedidos ---
// Cambio 1: crédito EDUCATIVO (6 % anual)
Console.WriteLine(cotizador.Cotizar(
    new CotizacionBase(TiposCredito.Obtener("EDUCATIVO"), 8000, 12)));

// Cambio 2: seguro contra incendio, combinado con los otros dos cargos
Console.WriteLine(cotizador.Cotizar(
    new SeguroIncendio(
        new ComisionApertura(
            new SeguroDesgravamen(
                new CotizacionBase(TiposCredito.Obtener("VIVIENDA"), 60000, 24))))));
