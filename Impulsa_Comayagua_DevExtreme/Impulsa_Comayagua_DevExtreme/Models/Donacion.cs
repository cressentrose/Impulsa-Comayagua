using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_Comayagua_DevExtreme.Models
{
    public class Donacion
    {
        public int Id { get; set; }
        public double Monto { get; set; }
        public DateTime FechaCreacion = DateTime.Now;
        public string Mensaje { get; set; }
        public bool Anonima { get; set; }

        public Campañas CampañaId { get; set; }
        public Usuarios UsuarioId { get; set; }
        public Beneficiarios BeneficiarioId { get; set; }
    }
}