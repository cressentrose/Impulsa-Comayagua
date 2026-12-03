using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Impulsa_Comayagua_DevExtreme.Models
{
    public class Campañas
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El título de la campaña es requerido.")]
        [Display(Name = "Título.")]
        public string Titulo { get; set; }

        public string Moneda { get; set; }
        [Required(ErrorMessage = "La meta a alcanzar es requerida.")]
        [Display(Name = "Meta.")]
        public double Meta { get; set; }
        [Required(ErrorMessage = "Los detalles descritos en la historia/descripción son requeridos.")]
        [Display(Name = "Historia.")]
        public string Historia { get; set; }
        public double MontoRecaudado { get; set; }
        public bool Activa { get; set; }
        public Categorias CategoriaId { get; set; }
        public DateTime FechaCreacion = DateTime.Now;
        public DateTime FechaFinalizacion {  get; set; }
    }
}