using Microsoft.EntityFrameworkCore;
using NIA_4_CRM.Models;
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
                            new Membership { MembershipType = "Industrial" },
                            new Membership { MembershipType = "Associate" },
                            new Membership { MembershipType = "Non-local Industrial" }

                        );
                        context.SaveChanges();
                    }


                    // Seed Members
                    if (!context.Members.Any())
                    {
                        context.Members.AddRange(
                            new Member { MemberName = "Abatement Technologies", MemberJoinDate = DateTime.Now.AddYears(-2), MemberSize = 50, MemberCity = "St. Catharines", MemberStreet = "123 Main St", MemberPostalCode = "K1A 0B1", MemberWebsite = "http://abc.com", MemberNote = "Key client, high priority" },
                            new Member { MemberName = "Accelerated Payments", MemberJoinDate = DateTime.Now.AddYears(-1), MemberSize = 200, MemberCity = "Fort Erie", MemberStreet = "456 Market St", MemberPostalCode = "M5V 3L9", MemberWebsite = "http://xyz.com", MemberNote = "Needs follow-up" },
                            new Member { MemberName = "Radar Technologies", MemberJoinDate = DateTime.Now.AddMonths(-8), MemberSize = 75, MemberCity = "Lincoln", MemberStreet = "789 Broadway", MemberPostalCode = "V6B 1V2", MemberWebsite = "http://lmn.com", MemberNote = "Onboarding in progress" },
                            new Member { MemberName = "Advance Security", MemberJoinDate = DateTime.Now.AddMonths(-6), MemberSize = 150, MemberCity = "Grimsby", MemberStreet = "101 Park Ave", MemberPostalCode = "T2P 5H1", MemberWebsite = "http://pqr.com", MemberNote = "Slightly dissatisfied" },
                            new Member { MemberName = "Air Solutions", MemberJoinDate = DateTime.Now.AddMonths(-3), MemberSize = 25, MemberCity = "Pelham", MemberStreet = "202 Elm St", MemberPostalCode = "R3C 4M8", MemberWebsite = "http://def.com", MemberNote = "Promising lead" },
                            new Member { MemberName = "Skyline Digital", MemberJoinDate = DateTime.Now.AddMonths(-5), MemberSize = 350, MemberCity = "Pelham", MemberStreet = "1111 Oakdale Rd", MemberPostalCode = "H3B 2Y5", MemberWebsite = "http://skyline.com", MemberNote = "Digital marketing specialists" },
                            new Member { MemberName = "CyberTech Systems", MemberJoinDate = DateTime.Now.AddMonths(-10), MemberSize = 300, MemberCity = "Grimsby", MemberStreet = "404 Queen St", MemberPostalCode = "B3J 1S5", MemberWebsite = "http://cybertech.com", MemberNote = "High potential for growth" },
                            new Member { MemberName = "NextGen Robotics", MemberJoinDate = DateTime.Now.AddMonths(-4), MemberSize = 100, MemberCity = "Niagara Falls", MemberStreet = "505 Yonge St", MemberPostalCode = "S7K 1J5", MemberWebsite = "http://nextgen.com", MemberNote = "Looking for new partnerships" },
                            new Member { MemberName = "Green Power Solutions", MemberJoinDate = DateTime.Now.AddMonths(-2), MemberSize = 40, MemberCity = "Pelham", MemberStreet = "606 Oak St", MemberPostalCode = "E2L 4L8", MemberWebsite = "http://greenpower.com", MemberNote = "Eco-friendly initiatives" },
                            new Member { MemberName = "TechnoWorks", MemberJoinDate = DateTime.Now.AddYears(-1), MemberSize = 200, MemberCity = "Pelham", MemberStreet = "707 Maple St", MemberPostalCode = "G1R 4P5", MemberWebsite = "http://techno.com", MemberNote = "Innovative startup" },
                            new Member { MemberName = "Quantum Industries", MemberJoinDate = DateTime.Now.AddMonths(-7), MemberSize = 250, MemberCity = "St. Catharines", MemberStreet = "808 Birch St", MemberPostalCode = "P7E 5M7", MemberWebsite = "http://quantum.com", MemberNote = "Tech-savvy and expanding" },
                            new Member { MemberName = "EcoPro Engineering", MemberJoinDate = DateTime.Now.AddMonths(-9), MemberSize = 90, MemberCity = "St. Catharines", MemberStreet = "909 Pine St", MemberPostalCode = "C1A 7V4", MemberWebsite = "http://ecopro.com", MemberNote = "Sustainable growth" },
                            new Member { MemberName = "Blue Sky Technologies", MemberJoinDate = DateTime.Now.AddYears(-3), MemberSize = 60, MemberCity = "Grimsby", MemberStreet = "1010 Cedar St", MemberPostalCode = "Y1A 3T2", MemberWebsite = "http://bluesky.com", MemberNote = "Stable and reliable" }
                        );
                        context.SaveChanges();
                    }

                    // Seed Contact Email Types
                    if (!context.ContactEmailTypes.Any())
                    {
                        context.ContactEmailTypes.AddRange(
                            new ContactEmailType { ID = 1, ContactEmailTypeName = "VIP" },
                            new ContactEmailType { ID = 2, ContactEmailTypeName = "Personal" },
                            new ContactEmailType { ID = 3, ContactEmailTypeName = "Other" }
                        );
                        context.SaveChanges();
                    }

                    if (!context.OpportunityStatuses.Any())
                    {
                        context.OpportunityStatuses.AddRange(
                            new OpportunityStatus { ID = 1, Status = "New" },
                            new OpportunityStatus { ID = 2, Status = "In Progress" },
                            new OpportunityStatus { ID = 3, Status = "Closed" }
                        );
                        context.SaveChanges();
                    }

                    if (!context.Opportunities.Any())
                    {
                        context.Opportunities.AddRange(
                            new Opportunity
                            {
                                OpportunityName = "TechNova Solutions",
                                OpportunityEmail = "contact@technova.com",
                                OpportunityPhone = "123-456-7890",
                                OpportunityNote = "Potential client for software services",
                                OpportunityStatusID = 1
                            },
                            new Opportunity
                            {
                                OpportunityName = "Greenfield Enterprises",
                                OpportunityEmail = "info@greenfield.com",
                                OpportunityPhone = "987-654-3210",
                                OpportunityNote = "Interested in partnership opportunities",
                                OpportunityStatusID = 2
                            },
                            new Opportunity
                            {
                                OpportunityName = "Skyline Builders",
                                OpportunityEmail = "support@skylinebuilders.com",
                                OpportunityPhone = "555-789-1234",
                                OpportunityNote = "Looking for construction management software",
                                OpportunityStatusID = 3
                            },
                            new Opportunity
                            {
                                OpportunityName = "BrightPath Consulting",
                                OpportunityEmail = "hello@brightpath.com",
                                OpportunityPhone = "444-333-2222",
                                OpportunityNote = "Consulting services inquiry",
                                OpportunityStatusID = 1
                            },
                            new Opportunity
                            {
                                OpportunityName = "OceanWave Logistics",
                                OpportunityEmail = "sales@oceanwave.com",
                                OpportunityPhone = "321-123-4567",
                                OpportunityNote = "Shipping management software demo",
                                OpportunityStatusID = 2
                            },
                            new Opportunity
                            {
                                OpportunityName = "Sunrise Tech Hub",
                                OpportunityEmail = "contact@sunrisetech.com",
                                OpportunityPhone = "123-789-4560",
                                OpportunityNote = "Exploring AI services",
                                OpportunityStatusID = 3
                            },
                            new Opportunity
                            {
                                OpportunityName = "NextGen Energy",
                                OpportunityEmail = "info@nextgenenergy.com",
                                OpportunityPhone = "789-456-1230",
                                OpportunityNote = "Renewable energy solutions inquiry",
                                OpportunityStatusID = 1
                            },
                            new Opportunity
                            {
                                OpportunityName = "ClearView Analytics",
                                OpportunityEmail = "support@clearview.com",
                                OpportunityPhone = "456-789-1230",
                                OpportunityNote = "Data analytics platform trial",
                                OpportunityStatusID = 2
                            },
                            new Opportunity
                            {
                                OpportunityName = "NovaCare Health",
                                OpportunityEmail = "contact@novacare.com",
                                OpportunityPhone = "333-444-5555",
                                OpportunityNote = "Healthcare software demo",
                                OpportunityStatusID = 3
                            },
                            new Opportunity
                            {
                                OpportunityName = "PrimeFoods Inc.",
                                OpportunityEmail = "sales@primefoods.com",
                                OpportunityPhone = "222-333-4444",
                                OpportunityNote = "Interested in supply chain solutions",
                                OpportunityStatusID = 1
                            },
                            new Opportunity
                            {
                                OpportunityName = "BlueSky Airlines",
                                OpportunityEmail = "info@bluesky.com",
                                OpportunityPhone = "111-222-3333",
                                OpportunityNote = "CRM system inquiry",
                                OpportunityStatusID = 2
                            },
                            new Opportunity
                            {
                                OpportunityName = "EcoLife Products",
                                OpportunityEmail = "hello@ecolife.com",
                                OpportunityPhone = "789-123-4567",
                                OpportunityNote = "Sustainability solutions proposal",
                                OpportunityStatusID = 3
                            },
                            new Opportunity
                            {
                                OpportunityName = "FusionTech Ltd.",
                                OpportunityEmail = "support@fusiontech.com",
                                OpportunityPhone = "555-666-7777",
                                OpportunityNote = "Cloud services trial request",
                                OpportunityStatusID = 1
                            },
                            new Opportunity
                            {
                                OpportunityName = "Urban Trends",
                                OpportunityEmail = "contact@urbantrends.com",
                                OpportunityPhone = "999-888-7777",
                                OpportunityNote = "E-commerce platform inquiry",
                                OpportunityStatusID = 2
                            },
                            new Opportunity
                            {
                                OpportunityName = "Vista Finance Group",
                                OpportunityEmail = "info@vistafinance.com",
                                OpportunityPhone = "666-777-8888",
                                OpportunityNote = "Financial software demo",
                                OpportunityStatusID = 3
                            }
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
                            new Contact { ID = 4, ContactFirstName = "Bob", ContactLastName = "White", ContactPhone = "7778889999", ContactEmail = "bob@example.com", ContactDepartment = "HR", ContactEmailTypeID = 2 },
                            new Contact { ID = 5, ContactFirstName = "Eve", ContactLastName = "Davis", ContactPhone = "2223334444", ContactEmail = "eve@example.com", ContactDepartment = "Finance", ContactEmailTypeID = 3 },
                            new Contact { ID = 6, ContactFirstName = "Emma", ContactLastName = "Garcia", ContactPhone = "5556667777", ContactEmail = "emma.garcia@example.com", ContactDepartment = "HR", ContactEmailTypeID = 2 },
                            new Contact { ID = 7, ContactFirstName = "Lucas", ContactLastName = "Martinez", ContactPhone = "8887776666", ContactEmail = "lucas.martinez@example.com", ContactDepartment = "Operations", ContactEmailTypeID = 3 },
                            new Contact { ID = 8, ContactFirstName = "Sophia", ContactLastName = "Rodriguez", ContactPhone = "4445556666", ContactEmail = "sophia.rodriguez@example.com", ContactDepartment = "Finance", ContactEmailTypeID = 1 },
                            new Contact { ID = 9, ContactFirstName = "David", ContactLastName = "Hernandez", ContactPhone = "7776665555", ContactEmail = "david.hernandez@example.com", ContactDepartment = "IT", ContactEmailTypeID = 2 },
                            new Contact { ID = 10, ContactFirstName = "Mia", ContactLastName = "Lopez", ContactPhone = "9998887777", ContactEmail = "mia.lopez@example.com", ContactDepartment = "Customer Support", ContactEmailTypeID = 3 }
                        );
                        context.SaveChanges();
                    }

                    //Seed MemberContact 
                    if (!context.MemberContacts.Any())
                    {
                        context.MemberContacts.AddRange(
                            new MemberContact { MemberID = 1, ContactID = 1 },
                            new MemberContact { MemberID = 1, ContactID = 2 },
                            new MemberContact { MemberID = 1, ContactID = 3 },
                            new MemberContact { MemberID = 2, ContactID = 4 },
                            new MemberContact { MemberID = 2, ContactID = 5 },
                            new MemberContact { MemberID = 3, ContactID = 6 },
                            new MemberContact { MemberID = 3, ContactID = 7 },
                            new MemberContact { MemberID = 4, ContactID = 8 },
                            new MemberContact { MemberID = 4, ContactID = 9 },
                            new MemberContact { MemberID = 5, ContactID = 10 },
                            new MemberContact { MemberID = 5, ContactID = 1 },
                            new MemberContact { MemberID = 6, ContactID = 2 },
                            new MemberContact { MemberID = 6, ContactID = 3 },
                            new MemberContact { MemberID = 7, ContactID = 4 },
                            new MemberContact { MemberID = 7, ContactID = 5 }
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
                            new NAICSCode { NAICSCodeName = "511210", NAICSIndustry = "Software Publishers" },
                            new NAICSCode { NAICSCodeName = "621111", NAICSIndustry = "Offices of Physicians (except Mental Health Specialists)" },
                            new NAICSCode { NAICSCodeName = "334310", NAICSIndustry = "Audio and Video Equipment Manufacturing" },
                            new NAICSCode { NAICSCodeName = "522110", NAICSIndustry = "Commercial Banking" },
                            new NAICSCode { NAICSCodeName = "311111", NAICSIndustry = "Dog and Cat Food Manufacturing" },
                            new NAICSCode { NAICSCodeName = "517311", NAICSIndustry = "Wired Telecommunications Carriers" },
                            new NAICSCode { NAICSCodeName = "531210", NAICSIndustry = "Offices of Real Estate Agents and Brokers" },
                            new NAICSCode { NAICSCodeName = "611310", NAICSIndustry = "Colleges, Universities, and Professional Schools" },
                            new NAICSCode { NAICSCodeName = "445110", NAICSIndustry = "Supermarkets and Other Grocery (except Convenience) Stores" },
                            new NAICSCode { NAICSCodeName = "484121", NAICSIndustry = "General Freight Trucking, Long-Distance, Truckload" },
                            new NAICSCode { NAICSCodeName = "236220", NAICSIndustry = "Commercial and Institutional Building Construction" },
                            new NAICSCode { NAICSCodeName = "721110", NAICSIndustry = "Hotels (except Casino Hotels) and Motels" },
                            new NAICSCode { NAICSCodeName = "332710", NAICSIndustry = "Machine Shops" },
                            new NAICSCode { NAICSCodeName = "221118", NAICSIndustry = "Other Electric Power Generation" },
                            new NAICSCode { NAICSCodeName = "111998", NAICSIndustry = "All Other Miscellaneous Crop Farming" },
                            new NAICSCode { NAICSCodeName = "212299", NAICSIndustry = "All Other Metal Ore Mining" },
                            new NAICSCode { NAICSCodeName = "511130", NAICSIndustry = "Book Publishers" },
                            new NAICSCode { NAICSCodeName = "524126", NAICSIndustry = "Direct Property and Casualty Insurance Carriers" },
                            new NAICSCode { NAICSCodeName = "541110", NAICSIndustry = "Offices of Lawyers" },
                            new NAICSCode { NAICSCodeName = "921190", NAICSIndustry = "Other General Government Support" }
                        );
                        context.SaveChanges();
                    }

                    //Seed MemberNaicsCode
                    if (!context.MemberNAICSCodes.Any())
                    {
                        context.MemberNAICSCodes.AddRange(
                            new MemberNAICSCode { MemberID = 1, NAICScodeID = 1 },
                            new MemberNAICSCode { MemberID = 1, NAICScodeID = 2 },
                            new MemberNAICSCode { MemberID = 1, NAICScodeID = 3 },
                            new MemberNAICSCode { MemberID = 2, NAICScodeID = 4 },
                            new MemberNAICSCode { MemberID = 2, NAICScodeID = 5 },
                            new MemberNAICSCode { MemberID = 3, NAICScodeID = 6 },
                            new MemberNAICSCode { MemberID = 3, NAICScodeID = 7 },
                            new MemberNAICSCode { MemberID = 4, NAICScodeID = 8 },
                            new MemberNAICSCode { MemberID = 4, NAICScodeID = 9 },
                            new MemberNAICSCode { MemberID = 5, NAICScodeID = 10 },
                            new MemberNAICSCode { MemberID = 5, NAICScodeID = 11 },
                            new MemberNAICSCode { MemberID = 6, NAICScodeID = 12 },
                            new MemberNAICSCode { MemberID = 6, NAICScodeID = 13 },
                            new MemberNAICSCode { MemberID = 7, NAICScodeID = 14 },
                            new MemberNAICSCode { MemberID = 7, NAICScodeID = 15 },
                            new MemberNAICSCode { MemberID = 8, NAICScodeID = 1 },
                            new MemberNAICSCode { MemberID = 8, NAICScodeID = 6 },
                            new MemberNAICSCode { MemberID = 9, NAICScodeID = 8 },
                            new MemberNAICSCode { MemberID = 9, NAICScodeID = 10 },
                            new MemberNAICSCode { MemberID = 10, NAICScodeID = 3 },
                            new MemberNAICSCode { MemberID = 10, NAICScodeID = 9 }
                        );
                        context.SaveChanges();
                    }

					//Seed MemberMembership
					if (!context.MemberMemberships.Any())
					{
						context.MemberMemberships.AddRange(
							new MemberMembership { MemberID = 1, MembershipID = 1 },
							new MemberMembership { MemberID = 1, MembershipID = 2 },
							new MemberMembership { MemberID = 2, MembershipID = 3 },
							new MemberMembership { MemberID = 2, MembershipID = 1 },
							new MemberMembership { MemberID = 3, MembershipID = 2 },
							new MemberMembership { MemberID = 3, MembershipID = 3 },
							new MemberMembership { MemberID = 4, MembershipID = 1 },
							new MemberMembership { MemberID = 4, MembershipID = 2 },
							new MemberMembership { MemberID = 5, MembershipID = 3 },
							new MemberMembership { MemberID = 6, MembershipID = 1 },
							new MemberMembership { MemberID = 7, MembershipID = 2 },
							new MemberMembership { MemberID = 7, MembershipID = 3 },
							new MemberMembership { MemberID = 8, MembershipID = 2 },
							new MemberMembership { MemberID = 8, MembershipID = 3 },
							new MemberMembership { MemberID = 9, MembershipID = 1 },
							new MemberMembership { MemberID = 9, MembershipID = 2 },
							new MemberMembership { MemberID = 10, MembershipID = 3 }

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
