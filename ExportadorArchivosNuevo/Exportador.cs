using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace ExportadorArchivosNuevo
{
    internal class Exportador
    {
        public void ExportarTXT(string ruta, DataTable tabla)
        {
            StringBuilder sb = new StringBuilder();

            // Encabezados
            foreach (DataColumn col in tabla.Columns)
                sb.Append(col.ColumnName + "\t");

            sb.AppendLine();

            // Filas
            foreach (DataRow row in tabla.Rows)
            {
                foreach (var item in row.ItemArray)
                    sb.Append(item + "\t");

                sb.AppendLine();
            }

            File.WriteAllText(ruta, sb.ToString());
        }

        public void ExportarCSV(string ruta, DataTable tabla)
        {
            StringBuilder sb = new StringBuilder();

            // Encabezados
            sb.AppendLine(string.Join(",", tabla.Columns
                .Cast<DataColumn>()
                .Select(c => c.ColumnName)));

            // Filas
            foreach (DataRow row in tabla.Rows)
            {
                sb.AppendLine(string.Join(",", row.ItemArray));
            }

            File.WriteAllText(ruta, sb.ToString());
        }

        public void ExportarJSON(string ruta, DataTable tabla)
        {
            var lista = new List<Dictionary<string, object>>();

            foreach (DataRow row in tabla.Rows)
            {
                var dict = new Dictionary<string, object>();

                foreach (DataColumn col in tabla.Columns)
                    dict[col.ColumnName] = row[col];

                lista.Add(dict);
            }

            string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(ruta, json);
        }
    }
}

