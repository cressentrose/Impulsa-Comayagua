using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set ; }
        public string Pais { get; set; }
        public string Ciudad { get; set; }
        public DateTime FechaRegistro = DateTime.Now;
        public Usuario()
        {

        }
        public Usuario(int id, string nombreCompleto, string correoElectronico, string telefono, string pais, string ciudad, DateTime fechaRegistro)
        {
            this.Id = id;
            this.NombreCompleto = nombreCompleto;
            this.CorreoElectronico = correoElectronico;
            this.Telefono = telefono;
            this.Pais = pais;
            this.Ciudad = ciudad;
        }

    }

}