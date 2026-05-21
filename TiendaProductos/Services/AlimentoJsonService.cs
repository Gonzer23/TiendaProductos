using System.Text.Json;
using TiendaProductos.Models;

namespace TiendaProductos.Services;

public class AlimentoJsonService
{
    private readonly string _rutaArchivo;

    public AlimentoJsonService(IWebHostEnvironment environment)
    {
        _rutaArchivo = Path.Combine(environment.ContentRootPath, "Data", "alimentos.json");
    }

    public async Task<List<Alimento>> ObtenerAlimentosAsync()
    {
        if (!File.Exists(_rutaArchivo))
        {
            return new List<Alimento>();
        }

        string json = await File.ReadAllTextAsync(_rutaArchivo);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Alimento>();
        }

        return JsonSerializer.Deserialize<List<Alimento>>(json) ?? new List<Alimento>();
    }

    public async Task GuardarAlimentosAsync(List<Alimento> alimentos)
    {
        string carpeta = Path.GetDirectoryName(_rutaArchivo)!;

        if (!Directory.Exists(carpeta))
        {
            Directory.CreateDirectory(carpeta);
        }

        JsonSerializerOptions opciones = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(alimentos, opciones);

        await File.WriteAllTextAsync(_rutaArchivo, json);
    }
}