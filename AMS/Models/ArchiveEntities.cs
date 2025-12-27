using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

using jdx.UserActionSecurity.Interface;
using jdx.UserActionSecurity.Model;

namespace AMS.Models
{
    public class ArchiveEntities: DbContext, IUserDbContext
    {
        public DbSet<Country> Country { get; set; }
        public DbSet<ArchiveType> ArchiveType { get; set; }
        public DbSet<Archive> Archive { get; set; }
        public DbSet<ArchiveImage> ArchiveImage { get; set; }

        public DbSet<UserProfile> UserProfile { get; set; }


        public DbContext UserContext { get { return this; } }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RoleAction> RoleActions { get; set; }
        public DbSet<UserAction> UserActions { get; set; }

        public string GetFirstName(int userid)
        {
            var p = this.UserProfile.Where(m => m.UserID == userid).FirstOrDefault();
            return (p == null ? "" : p.FirstName);

        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}