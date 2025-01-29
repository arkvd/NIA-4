using Microsoft.EntityFrameworkCore;
using NIA_4_CRM.Data;
using NIA_4_CRM.Models;
using System;
using System.Diagnostics;

namespace NIA_4_CRM.Data
{
    public static class CRMInitializer
    {
        /// <summary>
        /// Prepares the Database and seeds data as required
        /// </summary>
        /// <param name="serviceProvider">DI Container</param>
        /// <param name="DeleteDatabase">Delete the database and start from scratch</param>
        /// <param name="UseMigrations">Use Migrations or EnsureCreated</param>
        /// <param name="SeedSampleData">Add optional sample data</param>
        public static void Initialize(IServiceProvider serviceProvider,
            bool DeleteDatabase = false, bool UseMigrations = true, bool SeedSampleData = true)
        {
            using (var context = new CrmContext(
                serviceProvider.GetRequiredService<DbContextOptions<CrmContext>>()))
            {
                //Refresh the database as per the parameter options
                #region Prepare the Database
                try
                {
                    //Note: .CanConnect() will return false if the database is not there!
                    if (DeleteDatabase || !context.Database.CanConnect())
                    {
                        context.Database.EnsureDeleted(); //Delete the existing version 
                        if (UseMigrations)
                        {
                            context.Database.Migrate(); //Create the Database and apply all migrations
                        }
                        else
                        {
                            context.Database.EnsureCreated(); //Create and update the database as per the Model
                        }
                        
                    }
                    else //The database is already created
                    {
                        if (UseMigrations)
                        {
                            context.Database.Migrate(); //Apply all migrations
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.GetBaseException().Message);
                }
                #endregion

                //Seed data needed for production and during development
                #region Seed Required Data
                try
                {
                    // Seed Memberships
                    if (!context.Memberships.Any())
                    {
                        context.Memberships.AddRange(
                            new Membership { MembershipType = "Basic" },
                            new Membership { MembershipType = "Premium" },
                            new Membership { MembershipType = "Enterprise" },
                            new Membership { MembershipType = "Non-Profit" },
                            new Membership { MembershipType = "Government" }
                        );
                        context.SaveChanges();
                    }

                    // Seed Members
                    if (!context.Members.Any())
                    {
                        context.Members.AddRange(
                            new Member { MemberName = "ABC Corp", MemberJoinDate = DateTime.Now.AddYears(-2), MemberSize = 50, MemberCity = "New York", MemberStreet = "123 Main St", MemberPostalCode = "10001", MembershipID = 1, MemberWebsite = "http://abc.com", MemberNote = "Key client, high priority" },
                            new Member { MemberName = "XYZ Ltd", MemberJoinDate = DateTime.Now.AddYears(-1), MemberSize = 200, MemberCity = "Los Angeles", MemberStreet = "456 Market St", MemberPostalCode = "90001", MembershipID = 2, MemberWebsite = "http://xyz.com", MemberNote = "Needs follow-up" },
                            new Member { MemberName = "LMN Inc", MemberJoinDate = DateTime.Now.AddMonths(-8), MemberSize = 75, MemberCity = "Chicago", MemberStreet = "789 Broadway", MemberPostalCode = "60601", MembershipID = 3, MemberWebsite = "http://lmn.com", MemberNote = "Onboarding in progress" },
                            new Member { MemberName = "PQR Group", MemberJoinDate = DateTime.Now.AddMonths(-6), MemberSize = 150, MemberCity = "Houston", MemberStreet = "101 Park Ave", MemberPostalCode = "77001", MembershipID = 4, MemberWebsite = "http://pqr.com", MemberNote = "Slightly dissatisfied" },
                            new Member { MemberName = "DEF Enterprises", MemberJoinDate = DateTime.Now.AddMonths(-3), MemberSize = 25, MemberCity = "San Francisco", MemberStreet = "202 Elm St", MemberPostalCode = "94101", MembershipID = 5, MemberWebsite = "http://def.com", MemberNote = "Promising lead" }
                        );
                        context.SaveChanges();
                    }

                    // Seed Contact Email Types
                    if (!context.ContactEmailTypes.Any())
                    {
                        context.ContactEmailTypes.AddRange(
                            new ContactEmailType { ID = 1, ContactEmailTypeName = "VIP" },
                            new ContactEmailType { ID = 2, ContactEmailTypeName = "Personal" },
                            new ContactEmailType { ID = 3, ContactEmailTypeName = "Other" },
                            new ContactEmailType { ID = 4, ContactEmailTypeName = "School" },
                            new ContactEmailType { ID = 5, ContactEmailTypeName = "Business" }
                        );
                        context.SaveChanges();
                    }

                    // Seed Contacts
                    if (!context.Contacts.Any())
                    {
                        context.Contacts.AddRange(
                            new Contact { ID = 1, ContactFirstName = "John", ContactLastName = "Doe", ContactPhone = "1234567890", ContactEmail = "john@example.com", ContactDepartment = "Sales", ContactEmailTypeID = 1 },
                            new Contact { ID = 2, ContactFirstName = "Jane", ContactLastName = "Smith", ContactPhone = "9876543210", ContactEmail = "jane@example.com", ContactDepartment = "Marketing", ContactEmailTypeID = 2 },
                            new Contact { ID = 3, ContactFirstName = "Alice", ContactLastName = "Brown", ContactPhone = "5551234567", ContactEmail = "alice@example.com", ContactDepartment = "IT", ContactEmailTypeID = 3 },
                            new Contact { ID = 4, ContactFirstName = "Bob", ContactLastName = "White", ContactPhone = "7778889999", ContactEmail = "bob@example.com", ContactDepartment = "HR", ContactEmailTypeID = 4 },
                            new Contact { ID = 5, ContactFirstName = "Eve", ContactLastName = "Davis", ContactPhone = "2223334444", ContactEmail = "eve@example.com", ContactDepartment = "Finance", ContactEmailTypeID = 5 }
                        );
                        context.SaveChanges();
                    }

                    //Seed MemberContact 
                    if (!context.MemberContacts.Any())
                    {
                        context.MemberContacts.AddRange(
                            new MemberContact { MemberID = 1, ContactID = 1},
                            new MemberContact { MemberID = 1, ContactID = 2 },
                            new MemberContact { MemberID = 1, ContactID = 3 }
                        );
                        context.SaveChanges();
                    }

                        // Seed Cancelled Members
                    if (!context.CancelledMembers.Any())
                    {
                        context.CancelledMembers.AddRange(
                            new CancelledMember { ID = 1, CancellationReason = "Moved away", CancellationDate = DateTime.Now.AddMonths(-3), MemberID = 1 },
                            new CancelledMember { ID = 2, CancellationReason = "Financial reasons", CancellationDate = DateTime.Now.AddMonths(-2), MemberID = 2 },
                            new CancelledMember { ID = 3, CancellationReason = "Dissatisfied", CancellationDate = DateTime.Now.AddMonths(-1), MemberID = 3 },
                            new CancelledMember { ID = 4, CancellationReason = "Health issues", CancellationDate = DateTime.Now.AddDays(-20), MemberID = 4 },
                            new CancelledMember { ID = 5, CancellationReason = "Other", CancellationDate = DateTime.Now.AddDays(-10), MemberID = 5 }
                        );
                        context.SaveChanges();
                    }

                    // Seed data for NAICS Code
                    if (!context.NAICSCodes.Any())
                    {
                        context.NAICSCodes.AddRange(
                            new NAICSCode { NAICSCodeName = "Information Technology", NAICSIndustry = "Software Development" },
                            new NAICSCode { NAICSCodeName = "Healthcare", NAICSIndustry = "Medical Services" },
                            new NAICSCode { NAICSCodeName = "Manufacturing", NAICSIndustry = "Electronics" },
                            new NAICSCode { NAICSCodeName = "Finance", NAICSIndustry = "Banking and Investments" },
                            new NAICSCode { NAICSCodeName = "Retail", NAICSIndustry = "Consumer Goods" }
                        );
						context.SaveChanges();
					}

                    //Seed MemberNaicsCode
                    if (!context.MemberNAICSCodes.Any())
                    {
                        context.MemberNAICSCodes.AddRange(
                            new MemberNAICSCode { MemberID = 1, NAICScodeID = 1 },
                            new MemberNAICSCode { MemberID = 1, NAICScodeID = 2 },
                            new MemberNAICSCode { MemberID = 1, NAICScodeID = 3 }
                        );
                        context.SaveChanges();
                    }

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.GetBaseException().Message);
                }
                #endregion                
            }
        }
    }
}
