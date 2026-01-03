using ContactlistAPI.Models.Entities;
using ContactlistAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace ContactlistAPI.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        { 

        }

        //DbSet
        public DbSet<User> Users =>Set<User>();
        public DbSet<UserContact> UserContacts =>Set<UserContact>();
        public DbSet<UserGroup> UserGroups =>Set<UserGroup>();
        public DbSet<UserGroupContact> UserGroupContacts =>Set<UserGroupContact>();
        public DbSet<CallHistory> CallHistories =>Set<CallHistory>();
        public DbSet<MessageHistory> MessageHistories =>Set<MessageHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ConfigureUser(modelBuilder);
            ConfigureUserContact(modelBuilder);
            ConfigureUserGroup(modelBuilder);
            ConfigureUserGroupContact(modelBuilder);
            ConfigureCallHistory(modelBuilder);
            ConfigureMessageHistory(modelBuilder);

            SeedData(modelBuilder);


        }
        private static void ConfigureUser(ModelBuilder modelBuilder) 
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.IsActive)
                        .HasDefaultValue(true);
            });
        }
        private static void ConfigureUserContact(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserContact>(entity =>
            {
                entity.HasOne(uc => uc.User)
                      .WithMany(u => u.UserContacts)
                      .HasForeignKey(uc => uc.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
        private static void ConfigureUserGroup(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserGroup>(entity =>
            {
                entity
                .HasOne(ug => ug.User)
                .WithMany(u => u.UserGroups)
                .HasForeignKey(ug => ug.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            });
        }
        private static void ConfigureUserGroupContact(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserGroupContact>(entity =>
            {
                entity.HasIndex(x => new { x.UserGroupId, x.UserContactId })
                      .IsUnique();

                entity.HasOne(ugc => ugc.UserGroup)
                      .WithMany(ug => ug.UserGroupContacts)
                      .HasForeignKey(ugc => ugc.UserGroupId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ugc => ugc.UserContact)
                      .WithMany(uc => uc.UserGroupContacts)
                      .HasForeignKey(ugc => ugc.UserContactId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
        private static void ConfigureCallHistory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CallHistory>(entity =>
            {
                entity.HasOne(ch => ch.User)
                      .WithMany(u => u.CallHistories)
                      .HasForeignKey(ch => ch.UserId);
            });
        }
        private static void ConfigureMessageHistory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MessageHistory>(entity =>
            {
                entity.Property(m => m.SendDateTime)
                      .HasDefaultValueSql("NOW()");
                entity.HasOne(m => m.User)
                      .WithMany(u => u.MessageHistories);
            });
        }
        private static void SeedData(ModelBuilder modelBuilder)
        {
            //var vinaryPassword = SecurityService.HashPassword("1111");
            //var hiralPassword = SecurityService.HashPassword("2222");

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Vinay",
                    Email = "vinay@gmail.com",
                    Mobile = "01041245353",
                    Password = "vinaryPassword",
                    IsActive = true
                },
                new User
                {
                    Id = 2,
                    Name = "Hiral",
                    Email = "hiral@gmail.com",
                    Mobile = "9530403394334",
                    Password ="hiralPassword",
                    IsActive = true
                }
            );
        }



    }
}
