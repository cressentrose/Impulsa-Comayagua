using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Impulsa_Comayagua_DevExtreme.Models;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading.Tasks;
using System.Web.Http;

namespace Impulsa_Comayagua_DevExtreme.Controllers
{
    public class SuscripcionController : ApiController
    {
        private static readonly HttpClient client = new HttpClient();

        [HttpGet]
        public async Task<HttpResponseMessage> Get(DataSourceLoadOptions loadOptions)
        {
            try
            {
                var url = "https://localhost:44391/api/Suscripcion";
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                using (var client = new HttpClient(handler))
                {
                    var response = await client.GetAsync(url);

                    var result = response.Content.ReadAsStringAsync().Result;
                    List<Suscripcion> listaSuscripcion = JsonConvert.DeserializeObject<List<Suscripcion>>(result);
                    return Request.CreateResponse(DataSourceLoader.Load(listaSuscripcion, loadOptions));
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

            var url = "https://localhost:44391/api/Suscripcion";
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            using (var client = new HttpClient(handler))
            {
                var response = await client.PostAsync(url, httpContent);

                var result = response.Content.ReadAsStringAsync().Result;
            }

            return Request.CreateResponse(HttpStatusCode.Created);
        }

        [HttpPut]
        public async Task<HttpResponseMessage> Put(FormDataCollection form)
        {
            var key = Convert.ToInt32(form.Get("key"));
            var values = form.Get("values");

            var apiUrlGetSuscripcion = "https://localhost:44391/api/Suscripcion/" + key;
            var respuestaSuscripcion = await GetAsync(apiUrlGetSuscripcion = "https://localhost:44391/api/Suscripcion/" + key);
            Suscripcion suscripcion = JsonConvert.DeserializeObject<Suscripcion>(respuestaSuscripcion);

            JsonConvert.PopulateObject(values, suscripcion);

            string jsonString = JsonConvert.SerializeObject(suscripcion);
            var httpContent = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            using (var client = new HttpClient(handler))
            {
                var url = "https://localhost:44391/api/Suscripcion/" + key;
                var response = await client.PutAsync(url, httpContent);

                var result = response.Content.ReadAsStringAsync().Result;
            }


            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [HttpDelete]
        public async Task<HttpResponseMessage> Delete(FormDataCollection form)
        {
            var key = Convert.ToInt32(form.Get("key"));

            var apiUrlDelSuscripcion = "https://localhost:44391/api/Suscripcion/" + key;
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            using (var client = new HttpClient(handler))
            {
                var respuestaSuscripcion = await client.DeleteAsync(apiUrlDelSuscripcion);
            }
            return Request.CreateResponse(HttpStatusCode.OK);
        }
    }
}
