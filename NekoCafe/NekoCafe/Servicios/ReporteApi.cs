using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace NekoCafe.Servicios
{
    public class ReporteApi
    {
        public Task<List<Dictionary<string, JsonElement>>> ObtenerReporteDinamicoAsync(
            string claveReporte,
            DateTime desde,
            DateTime hasta)
        {
            string url = $"reportes/{Uri.EscapeDataString(claveReporte)}" +
                         $"?desde={desde:yyyy-MM-dd}&hasta={hasta:yyyy-MM-dd}";

            return ApiClient.GetAsync<List<Dictionary<string, JsonElement>>>(url);
        }
    }
}
