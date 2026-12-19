namespace CarLedger.WebServices.Application.Imports;

/// <summary>Downloadable CSV template (design B-11).</summary>
public static class ImportTemplate
{
    public const string FileName = "plantilla-historial-carledger.csv";

    public const string Csv =
        "fecha,tipo,concepto,valor,km,galones,descripcion,proveedor\r\n"
        + "2025-01-15,gasto,cambio de aceite,180000,45230,,Aceite sintético,Lubricentro El Sol\r\n"
        + "2025-01-20,tanqueo,,95000,45510,6.5,,Terpel Calle 80\r\n"
        + "2025-02-01,ingreso,,250000,,,Alquiler de fin de semana,\r\n";
}
