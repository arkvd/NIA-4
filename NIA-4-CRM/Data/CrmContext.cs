using Microsoft.EntityFrameworkCore;
using NIA_4_CRM.Models;
using System.Net;
using System.Numerics;

namespace NIA_4_CRM.Data
{
    public class CrmContext : DbContext 
    {
        public CrmContext(DbContextOptions<CrmContext> options)
             : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<MemberContact> MemberContacts { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactEmailType> ContactEmailTypes { get; set; }
        public DbSet<CancelledMember> CancelledMembers { get; set; }
        public DbSet<MemberNAICSCode> MemberNAICSCodes { get; set; }
        public DbSet<MemberMembership> MemberMemberships { get; set; }
        public DbSet<NAICSCode> NAICSCodes { get; set; }

        public DbSet<Opportunity> Opportunities { get; set; }
        public DbSet<OpportunityStatus> OpportunityStatuses { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            //Many to Many Intersection
            modelBuilder.Entity<MemberContact>()
            .HasKey(mc => new { mc.MemberID, mc.ContactID });

            //Many to Many Intersection
            modelBuilder.Entity<MemberNAICSCode>()
            .HasKey(mc => new { mc.MemberID, mc.NAICScodeID });

            //Many to Many Intersection
            modelBuilder.Entity<MemberMembership>()
            .HasKey(mc => new { mc.MemberID, mc.MembershipID });

            //Contact Email uniue
            modelBuilder.Entity<Contact>()
            .HasIndex(contact => contact.ContactEmail)
            .IsUnique();

            modelBuilder.Entity<Contact>()
       .HasIndex(contact => contact.ContactPhone)
       .IsUnique();
            ////Postal Code uniue
            //modelBuilder.Entity<Member>()
            //.HasIndex(member => member.MemberPostalCode)
            //.IsUnique();
            modelBuilder.Entity<Member>()
                .HasIndex(c => c.MemberName)
                .IsUnique();
            modelBuilder.Entity<Opportunity>()
                .HasIndex(n=>n.OpportunityName)
                .IsUnique();



        }
    }
}
