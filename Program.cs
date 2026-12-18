// Valoración 02 - Caso 4: Cooperativa El Progreso (cotización de créditos)
// El programa funciona. El problema es lo que cuesta cambiarlo.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var cotizador = new Cotizador();
Console.WriteLine(cotizador.Cotizar("CONSUMO", 10000, 12, false, false));
Console.WriteLine(cotizador.Cotizar("VIVIENDA", 60000, 24, true, false));
Console.WriteLine(cotizador.Cotizar("MICROCREDITO", 4000, 10, true, true));
Console.WriteLine(cotizador.Cotizar("CONSUMO", 6000, 6, false, true));

class Cotizador
{
    public string Cotizar(string tipo, decimal monto, int meses, bool conSeguro, bool conComision)
    {
        decimal interes;
        if (tipo == "CONSUMO")
        {
            interes = monto * 0.18m * meses / 12;
        }
        else if (tipo == "VIVIENDA")
        {
            interes = monto * 0.08m * meses / 12;
        }
        else if (tipo == "MICROCREDITO")
        {
            interes = monto * 0.14m * meses / 12;
            if (monto <= 5000) interes = interes * 0.90m;     // incentivo a montos pequeños
        }
        else
        {
            throw new ArgumentException("Tipo de crédito desconocido");
        }

        decimal total = monto + interes;
        string detalle = tipo;

        if (conSeguro)
        {
            total = total + monto * 0.01m;
            detalle = detalle + " + seguro de desgravamen";
        }
        if (conComision)
        {
            total = total + 50;
            detalle = detalle + " + comisión de apertura";
        }

        return $"{detalle}: total Bs {total:0.00}, cuota Bs {total / meses:0.00}";
    }
}
