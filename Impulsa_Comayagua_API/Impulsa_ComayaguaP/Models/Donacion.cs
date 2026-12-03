using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{


    public class Donacion
    {
        [Key]
        public int Id { get; set; } 
        public double Monto { get; set; }
        public DateTime FechaCreacion = DateTime.Now;
        public string Mensaje { get; set; }
        public bool Anonima { get; set; }

        public Campana CampañaId { get; set; }
        public Usuario UsuarioId { get; set; }
        public Beneficiario BeneficiarioId { get; set; }

    }
}