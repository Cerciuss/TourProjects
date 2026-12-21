namespace TourProjects.DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<TourProjects.DataAccessLayer.Context.TourProjectsContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            // Migration history key from before the project rename; keeps existing databases in sync.
            ContextKey = "CSharpEgitimKampi301.DataAccessLayer.Migrations.Configuration";
        }

        protected override void Seed(TourProjects.DataAccessLayer.Context.TourProjectsContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
