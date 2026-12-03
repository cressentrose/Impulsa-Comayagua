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
    public class UsuarioController : ApiController
    {
        private static readonly HttpClient client = new HttpClient();
        private Impulsa_Comayagua_DevExtremeContext context = new Impulsa_Comayagua_DevExtremeContext();
        public UsuarioController()
        {
            context = new Impulsa_Comayagua_DevExtremeContext();
        }


        [HttpGet]
        public async Task<HttpResponseMessage> Get(DataSourceLoadOptions loadOptions)
        {
            try
            {
                var url = "https://localhost:44391/api/Usuarios";
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                using (var client = new HttpClient(handler))
                {
                    var response = await client.GetAsync(url);

                    var result = response.Content.ReadAsStringAsync().Result;
                    List<Usuarios> listaUsuarios = JsonConvert.DeserializeObject<List<Usuarios>>(result);
                    return Request.CreateResponse(DataSourceLoader.Load(listaUsuarios, loadOptions));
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

            var url = "https://localhost:44391/api/Usuarios";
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

            var apiUrlGetUsuario = "https://localhost:44391/api/Usuarios/" + key;
            var respuestaUsuario = await GetAsync(apiUrlGetUsuario = "https://localhost:44391/api/Usuarios/" + key);
            Usuarios usuario = JsonConvert.DeserializeObject<Usuarios>(respuestaUsuario);

            JsonConvert.PopulateObject(values, usuario);

            string jsonString = JsonConvert.SerializeObject(usuario);
            var httpContent = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            using (var client = new HttpClient(handler))
            {
                var url = "https://localhost:44391/api/Usuarios/" + key;
                var response = await client.PutAsync(url, httpContent);

                var result = response.Content.ReadAsStringAsync().Result;
            }


            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [HttpDelete]
        public async Task<HttpResponseMessage> Delete(FormDataCollection form)
        {

            var key = Convert.ToInt32(form.Get("key"));
            var apiUrlDelUser = "https://localhost:44391/api/Usuarios/" + key;
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            using (var client = new HttpClient(handler))
            {
                var respuestaUser = await client.DeleteAsync(apiUrlDelUser);
            }
            return Request.CreateResponse(HttpStatusCode.OK);
        }



        private void PopulateModel(Usuarios model, IDictionary values)
        {
            string Usuarios_Id = nameof(Usuarios.Id);
            string Nombre_Completo = nameof(Usuarios.NombreCompleto);
            string CorreoElectroico = nameof(Usuarios.CorreoElectronico);
            string U_Telefono = nameof(Usuarios.Telefono);
            string U_Pais = nameof(Usuarios.Pais);
            string U_Ciudad = nameof(Usuarios.Ciudad);
            string U_FeRegistro = nameof(Usuarios.FechaRegistro);

            if (values.Contains(Usuarios_Id))
            {
                model.Id = Convert.ToInt32(values[Usuarios_Id]);
            }

            if (values.Contains(Nombre_Completo))
            {
                model.NombreCompleto = Convert.ToString(values[Nombre_Completo]);
            }
            if (values.Contains(CorreoElectroico))
            {
                model.CorreoElectronico = Convert.ToString(values[CorreoElectroico]);
            }
            if (values.Contains(U_Telefono))
            {
                model.Telefono = Convert.ToString(values[U_Telefono]);
            }
            if (values.Contains(U_Pais))
            {
                model.Pais = Convert.ToString(values[U_Pais]);
            }
            if (values.Contains(U_Ciudad))
            {
                model.Ciudad = Convert.ToString(values[U_Ciudad]);
            }
            if (values.Contains(U_FeRegistro))
            {
                model.FechaRegistro = Convert.ToDateTime(values[U_FeRegistro]);
            }
        }

        private string GetFullErrorMessage(System.Web.Http.ModelBinding.ModelStateDictionary modelState)
        {
            var messages = new List<string>();
            foreach (var entry in modelState)
            {
                foreach (var error in entry.Value.Errors)
                {
                    messages.Add(error.ErrorMessage);
                }
            }
            return string.Join(" | ", messages);
        }
    }

}
