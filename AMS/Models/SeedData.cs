using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Web.Security;

namespace AMS.Models
{
    public class SeedData : DropCreateDatabaseIfModelChanges<ArchiveEntities>
    {
        protected override void Seed(ArchiveEntities context)
        {
            loadAdministratorRoleandUser(context);
            LoadArchiveType(context);
            LoadCountry(context);
            
        }

        public void loadAdministratorRoleandUser(ArchiveEntities context)
        {
            if (!Roles.RoleExists("Administrator"))
            {
                Roles.CreateRole("Administrator");
                Roles.CreateRole("Data Operator");
                //Roles.CreateRole("Internal User");

                MembershipCreateStatus status;
                Membership.CreateUser("admin", "admin123", "admin@admin.com", null, null, true, null, out status);
                if (status == MembershipCreateStatus.Success)
                {
                    Roles.AddUserToRole("admin", "Administrator");
                }

                context.SaveChanges();
            }
        }
       

        public void LoadArchiveType(ArchiveEntities context)
        {
            new List<ArchiveType>
            {
                new ArchiveType{ Type="Map"},
                new ArchiveType{ Type="Historical Documents"},
                new ArchiveType{ Type="File Records"}
            }.ForEach(c => context.ArchiveType.Add(c));

        }

        public void LoadCountry(ArchiveEntities context)
        {
            new List<Country> {
                new Country{ Name="Nepal"},
                new Country{ Name="India"},
                new Country{ Name="China"}
            }.ForEach(c => context.Country.Add(c));

        }
    }
}