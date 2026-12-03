using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class SolicitudRetiro
    {
        [Key]
        public int Id { get; set; }
        public int Campanald { get; set; }
        public int ReceptorUsuariold { get; set; }
        public double Monto { get; set; }
        public string ReferenciaCuentaDestino { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public DateTime FechaProcesamiento { get; set; }
        public string ReferenciaTransferencia { get; set; }


    }
}