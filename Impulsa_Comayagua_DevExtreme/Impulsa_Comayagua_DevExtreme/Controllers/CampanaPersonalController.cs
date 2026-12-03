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
    public class CampanaPersonalController : ApiController
    {
            private Impulsa_Comayagua_DevExtremeContext _context = new Impulsa_Comayagua_DevExtremeContext();
            private static readonly HttpClient client = new HttpClient();

            [HttpGet]
            public async Task<HttpResponseMessage> Get(DataSourceLoadOptions loadOptions)
            {
                try
                {
                    var url = "https://localhost:44391/api/CampanaPersonal";
                    var handler = new HttpClientHandler();
                    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                    using (var client = new HttpClient(handler))
                    {
                        var response = await client.GetAsync(url);

                        var result = response.Content.ReadAsStringAsync().Result;
                        List<CampañaPersonal> listaCampañasP = JsonConvert.DeserializeObject<List<CampañaPersonal>>(result);
                        return Request.CreateResponse(DataSourceLoader.Load(listaCampañasP, loadOptions));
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

                var url = "https://localhost:44391/api/CampanaPersonal";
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

                var apiUrlGetCampanaP = "https://localhost:44391/api/CampanaPersonal/" + key;
                var respuestaCampanaP = await GetAsync(apiUrlGetCampanaP = "https://localhost:44391/api/CampanaPersonal/" + key);
                CampañaPersonal campanaP = JsonConvert.DeserializeObject<CampañaPersonal>(respuestaCampanaP);

                JsonConvert.PopulateObject(values, campanaP);

                string jsonString = JsonConvert.SerializeObject(campanaP);
                var httpContent = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");

                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                using (var client = new HttpClient(handler))
                {
                    var url = "https://localhost:44391/api/CampanaPersonal/" + key;
                    var response = await client.PutAsync(url, httpContent);

                    var result = response.Content.ReadAsStringAsync().Result;
                }


                return Request.CreateResponse(HttpStatusCode.OK);
            }

            [HttpDelete]
            public async Task<HttpResponseMessage> Delete(FormDataCollection form)
            {
                var key = Convert.ToInt32(form.Get("key"));
                var apiUrlDeCampP = "https://localhost:44391/api/CampanaPersonal" + key;
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                using (var client = new HttpClient(handler))
                {
                    var respuestaPelic = await client.DeleteAsync(apiUrlDeCampP);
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

