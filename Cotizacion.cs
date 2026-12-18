// PATRÓN DECORATOR: los cargos opcionales "envuelven" la cotización base.
// Se combinan en cualquier orden y cantidad, sin parámetros bool.

public interface ICotizacion
{
    decimal Monto { get; }
    int Meses { get; }
    decimal Total { get; }
    string Detalle { get; }
}

// Cotización base: monto + interés del tipo de crédito (Strategy)
public class CotizacionBase : ICotizacion
{
    private readonly ITipoCredito tipo;
    public decimal Monto { get; }
    public int Meses { get; }

    public CotizacionBase(ITipoCredito tipo, decimal monto, int meses)
    {
        this.tipo = tipo;
        Monto = monto;
        Meses = meses;
    }

    public decimal Total => Monto + tipo.CalcularInteres(Monto, Meses);
    public string Detalle => tipo.Nombre;
}

// Decorador abstracto: delega todo en la cotización envuelta
public abstract class Cargo : ICotizacion
{
    protected readonly ICotizacion interna;
    protected Cargo(ICotizacion interna) { this.interna = interna; }

    public decimal Monto => interna.Monto;
    public int Meses => interna.Meses;
    public abstract decimal Total { get; }
    public abstract string Detalle { get; }
}

public class SeguroDesgravamen : Cargo
{
    public SeguroDesgravamen(ICotizacion interna) : base(interna) { }
    public override decimal Total => interna.Total + Monto * 0.01m;
    public override string Detalle => interna.Detalle + " + seguro de desgravamen";
}

public class ComisionApertura : Cargo
{
    public ComisionApertura(ICotizacion interna) : base(interna) { }
    public override decimal Total => interna.Total + 50;
    public override string Detalle => interna.Detalle + " + comisión de apertura";
}

// CAMBIO 2: cargo nuevo (0,5 % del monto), sin otro bool en Cotizar
public class SeguroIncendio : Cargo
{
    public SeguroIncendio(ICotizacion interna) : base(interna) { }
    public override decimal Total => interna.Total + Monto * 0.005m;
    public override string Detalle => interna.Detalle + " + seguro contra incendio";
}
