using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Impulsa_ComayaguaP.Models
{
    public class Categoria
    {
        public  int CategoriaId { get; set;  }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public Categoria() { }
        public Categoria(int categoriaId, string nombre, string descripcion)
        {
            CategoriaId = categoriaId;
            Nombre = nombre;
            Descripcion = descripcion;
        }

    }
}