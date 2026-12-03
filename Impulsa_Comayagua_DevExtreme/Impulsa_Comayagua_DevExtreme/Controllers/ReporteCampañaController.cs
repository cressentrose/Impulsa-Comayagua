using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Impulsa_Comayagua_DevExtreme.Models;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading.Tasks;
using System.Web.Http;

namespace Impulsa_Comayagua_DevExtreme.Controllers
{
    public class ReporteCampañaController : ApiController
    {
        private Impulsa_Comayagua_DevExtremeContext _context = new Impulsa_Comayagua_DevExtremeContext();
        private static readonly HttpClient client = new HttpClient();

        [HttpGet]
        public async Task<HttpResponseMessage> Get(DataSourceLoadOptions loadOptions)
        {
            try
            {
                var url = "https://localhost:44391/api/ReporteCampana";
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                using (var client = new HttpClient(handler))
                {
                    var response = await client.GetAsync(url);

                    var result = response.Content.ReadAsStringAsync().Result;
                    List<ReporteCampaña> listaReportes = JsonConvert.DeserializeObject<List<ReporteCampaña>>(result);
                    return Request.CreateResponse(DataSourceLoader.Load(listaReportes, loadOptions));
                }
            }
            catch (Exception ex)
            {
                String e = ex.Message;
                return null;
            }
        }

        public static async Task<string> GetAsync(string uri)
        {
            var response = await client.GetAsync(uri);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        [HttpPost]
        public async Task<HttpResponseMessage> Post(FormDataCollection form)
        {

            var values = form.Get("values");

            var httpContent = new StringContent(values, System.Text.Encoding.UTF8, "application/json");

            var url = "https://localhost:44391/api/ReporteCampana";
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            using (var client = new HttpClient(handler))
            {
                var response = await client.PostAsync(url, httpContent);

                var result = response.Content.ReadAsStringAsync().Result;
            }

            return Request.CreateResponse(HttpStatusCode.Created);
        }


        public async Task<HttpResponseMessage> Put(FormDataCollection form)
        {
            var key = Convert.ToInt32(form.Get("key"));
            var values = form.Get("values");

            var apiUrlGetReporte = "https://localhost:44391/api/ReporteCampana/" + key;
            var respuestaReporte = await GetAsync(apiUrlGetReporte = "https://localhost:44391/api/ReporteCampana/" + key);
            ReporteCampaña reporte = JsonConvert.DeserializeObject<ReporteCampaña>(respuestaReporte);

            JsonConvert.PopulateObject(values, reporte);

            string jsonString = JsonConvert.SerializeObject(reporte);
            var httpContent = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            using (var client = new HttpClient(handler))
            {
                var url = "https://localhost:44391/api/ReporteCampana/" + key;
                var response = await client.PutAsync(url, httpContent);

                var result = response.Content.ReadAsStringAsync().Result;
            }


            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [HttpDelete]
        public async Task<HttpResponseMessage> Delete(FormDataCollection form)
        {
            var key = Convert.ToInt32(form.Get("key"));
            var apiUrlDelReporte = "https://localhost:44391/api/ReporteCampana" + key;
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            using (var client = new HttpClient(handler))
            {
                var respuestaReporte = await client.DeleteAsync(apiUrlDelReporte);
            }
            return Request.CreateResponse(HttpStatusCode.OK);
        }


        private void PopulateModel(Beneficiarios model, IDictionary values)
        {
            string ID = nameof(Beneficiarios.Id);

            if (values.Contains(ID))
            {
                model.Id = Convert.ToInt32(values[ID]);
            }
        }



        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
