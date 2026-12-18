// PATRÓN STRATEGY: cada tipo de crédito sabe calcular su propio interés.
// Agregar un tipo nuevo = crear una clase y registrarla; Cotizar no se toca.

public interface ITipoCredito
{
    string Nombre { get; }
    decimal CalcularInteres(decimal monto, int meses);
}

public class Consumo : ITipoCredito
{
    public string Nombre => "CONSUMO";
    public decimal CalcularInteres(decimal monto, int meses) => monto * 0.18m * meses / 12;
}

public class Vivienda : ITipoCredito
{
    public string Nombre => "VIVIENDA";
    public decimal CalcularInteres(decimal monto, int meses) => monto * 0.08m * meses / 12;
}

public class Microcredito : ITipoCredito
{
    public string Nombre => "MICROCREDITO";
    public decimal CalcularInteres(decimal monto, int meses)
    {
        decimal interes = monto * 0.14m * meses / 12;
        if (monto <= 5000) interes = interes * 0.90m;   // incentivo a montos pequeños
        return interes;
    }
}

// CAMBIO 1: tipo nuevo, sin tocar Cotizar
public class Educativo : ITipoCredito
{
    public string Nombre => "EDUCATIVO";
    public decimal CalcularInteres(decimal monto, int meses) => monto * 0.06m * meses / 12;
}

// Registro de estrategias: único lugar donde se "enchufa" un tipo nuevo.
public static class TiposCredito
{
    private static readonly Dictionary<string, ITipoCredito> tipos = new[]
    {
        (ITipoCredito)new Consumo(),
        new Vivienda(),
        new Microcredito(),
        new Educativo()
    }.ToDictionary(t => t.Nombre);

    public static ITipoCredito Obtener(string nombre) =>
        tipos.TryGetValue(nombre, out var tipo)
            ? tipo
            : throw new ArgumentException("Tipo de crédito desconocido");
}
