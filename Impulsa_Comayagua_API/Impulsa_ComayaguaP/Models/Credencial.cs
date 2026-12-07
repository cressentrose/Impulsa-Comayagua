using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Impulsa_ComayaguaP.Models
{
    [Table("Credenciales")]
    public class Credencial
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(150)]
        [Index(IsUnique = true)]
        public string CorreoElectronico { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Salt { get; set; }

        [Required, StringLength(50)]
        public string Rol { get; set; }

        public int? UsuarioId { get; set; }
    }
}
