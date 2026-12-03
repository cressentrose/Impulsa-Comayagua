using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public abstract class Campana
    {
        [Key]
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Moneda { get; set; }
        public double Meta { get; set; }

        public string Historia { get; set; }
        public double MontoRecaudado { get; set; }
        public bool Activa { get; set; }
        public int? CategoriaId { get; set; }

        public DateTime FechaCreacion = DateTime.Now;
        public DateTime FechaLimite { get; set; }
        public Campana()
        {

        }
        public Campana(int id, string titulo, string moneda, double meta, string historia, double montoRecaudado, bool activa, DateTime fechaCreacion, DateTime fechalimite)
        {
            this.Id = id;
            this.Titulo = titulo;
            this.Moneda = moneda;
            this.Meta = meta;
            this.Historia = historia;
            this.MontoRecaudado = montoRecaudado;
            this.Activa = activa;
            this.FechaLimite = fechalimite;
        }
    }
}
