using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using InventarioApp.src.Models;

namespace InventarioApp.src.Infrastructure
{

    public class JsonInventarioStorage
    {
        private readonly FileManager _fileManager;
        private readonly JsonSerializerOptions _options;
        public JsonInventarioStorage()
        {
            _fileManager = new FileManager();
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,//identacion y saltos de lineas
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // ignorar mayusculas y minusculas
                Converters = { new JsonStringEnumConverter() } //enums a string 
            };
        }

        public void Guardar(List<Producto> productos, string ruta)
        {
            string json = JsonSerializer.Serialize(productos, _options);
            _fileManager.Escribir(ruta, json);
        }

        public List<Producto> Cargar(string ruta)
        {
            string json = _fileManager.Leer(ruta);
            return JsonSerializer.Deserialize<List<Producto>>(json, _options) ?? [];
        }

        public string? CrearBackup(string ruta)
        {
            if (!_fileManager.Existe(ruta))
            {
                return null;
            }
            string? directorio = Path.GetDirectoryName(ruta);
            string nombreSinExtension = Path.GetFileNameWithoutExtension(ruta);
            string extension = Path.GetExtension(ruta);
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string rutaBackup = Path.Combine(directorio ?? ".", $"{nombreSinExtension}_backup_{timestamp}{extension}");
            File.Copy(ruta, rutaBackup);
            return rutaBackup;
        }
    }
}