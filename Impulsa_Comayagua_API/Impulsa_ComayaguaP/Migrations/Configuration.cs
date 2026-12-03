namespace Impulsa_ComayaguaP.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Impulsa_ComayaguaP.Models.DbContextImpulsa_ComayaguaP>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
            ContextKey = "Impulsa_ComayaguaP.Models.DbContextImpulsa_ComayaguaP";
        }

        protected override void Seed(Impulsa_ComayaguaP.Models.DbContextImpulsa_ComayaguaP context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
