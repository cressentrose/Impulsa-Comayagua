using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{ 
    public class RolUsuario
    {
        [Key]
        public int UsuarioId { get; set; }

        public string TipoRol { get; set; }
        public DateTime FechaAsignacion = DateTime.Now;

    }
}

