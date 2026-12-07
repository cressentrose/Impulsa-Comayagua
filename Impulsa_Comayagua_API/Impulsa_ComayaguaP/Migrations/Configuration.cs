namespace Impulsa_ComayaguaP.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using Impulsa_ComayaguaP.Models;
    using Impulsa_ComayaguaP.Security;

    internal sealed class Configuration : DbMigrationsConfiguration<Impulsa_ComayaguaP.Models.DbContextImpulsa_ComayaguaP>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            ContextKey = "Impulsa_ComayaguaP.Models.DbContextImpulsa_ComayaguaP";
        }

        protected override void Seed(Impulsa_ComayaguaP.Models.DbContextImpulsa_ComayaguaP context)
        {
            const string correoAdmin = "admin@impulsa.hn";

            if (!context.Credenciales.Any(c => c.CorreoElectronico == correoAdmin))
            {
                var salt = PasswordHasher.GenerarSalt();
                context.Credenciales.Add(new Credencial
                {
                    CorreoElectronico = correoAdmin,
                    Salt = salt,
                    PasswordHash = PasswordHasher.Hash("Admin12345!", salt),
                    Rol = "Administrador"
                });
            }
        }
    }
}
