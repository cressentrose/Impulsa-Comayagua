using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Impulsa_Comayagua_DevExtreme.Models
{
    public class Usuarios
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }
        public string Pais { get; set; }
        public string Ciudad { get; set; }
        public RolUsuario Rol {  get; set; }
        public DateTime FechaRegistro = DateTime.Now;
    }
}