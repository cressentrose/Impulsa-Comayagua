using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class Beneficiario : Usuario
    {
        public int Id { get; set; }
        public int UsuarioReceptorId { get; set; }

        public Beneficiario()
        {

        }
        public Beneficiario(int usuarioReceptorId, int id, string nombreCompleto, string correoElectronico, string telefono, string pais, string ciudad, DateTime fechaRegistro) : base(id, nombreCompleto, correoElectronico, telefono, pais, ciudad, fechaRegistro)
        {
            this.UsuarioReceptorId = usuarioReceptorId;
        }

    }
}