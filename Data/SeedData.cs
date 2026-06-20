using Bookify.Models;
using Microsoft.AspNetCore.Identity;

namespace Bookify.Data
{
    public static class SeedData
    {
        private static readonly PasswordHasher<object> _hasher = new();

        public static void Seed(BookifyDbContext context)
        {
            // =====================================================
            // CATEGORIES
            // =====================================================
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category
                    {
                        Name = "Salon",
                        Description = "Hair, nails, and beauty services"
                    },
                    new Category
                    {
                        Name = "Spa",
                        Description = "Massage, facials, and relaxation"
                    },
                    new Category
                    {
                        Name = "Photography",
                        Description = "Portrait, event, and commercial photography"
                    },
                    new Category
                    {
                        Name = "Fitness",
                        Description = "Personal training and gym sessions"
                    },
                    new Category
                    {
                        Name = "Medical",
                        Description = "Doctor visits and health consultations"
                    },
                    new Category
                    {
                        Name = "Consulting",
                        Description = "Business, legal, and financial consulting"
                    },
                    new Category
                    {
                        Name = "Dental",
                        Description = "Dental checkups and treatments"
                    },
                    new Category
                    {
                        Name = "Barbershop",
                        Description = "Haircuts, shaves, and grooming"
                    }
                );

                context.SaveChanges();
            }

            // =====================================================
            // DEMO CUSTOMER
            // =====================================================
            if (!context.Users.Any())
            {
                context.Users.Add(new User
                {
                    FullName = "Demo Customer",
                    Email = "customer@bookify.com",
                    PasswordHash = _hasher.HashPassword(null, "Password123!"),
                    PhoneNumber = "08012345678",
                    Location = "Lagos, Nigeria",
                    Description = "I love booking appointments on Bookify.",
                    CreatedAt = DateTime.Now
                });

                context.SaveChanges();
            }

            // =====================================================
            // DEMO BUSINESSES
            // =====================================================
            if (!context.Businesses.Any())
            {
                var salonCategoryId = context.Categories
                    .First(c => c.Name == "Salon").CategoryId;

                var spaCategoryId = context.Categories
                    .First(c => c.Name == "Spa").CategoryId;

                var barberCategoryId = context.Categories
                    .First(c => c.Name == "Barbershop").CategoryId;

                var fitnessCategoryId = context.Categories
                    .First(c => c.Name == "Fitness").CategoryId;

                context.Businesses.AddRange(

                    new Business
                    {
                        Name = "Glamour Hair Studio",
                        Email = "glamour@bookify.com",
                        PasswordHash = _hasher.HashPassword(null, "Password123!"),
                        Description = "Premium hair salon offering cuts, coloring, and styling.",
                        Location = "Victoria Island, Lagos",
                        PhoneNumber = "08011112222",
                        CategoryId = salonCategoryId,
                        ProfileImage = "/images/demo-salon.jpg",
                        Thumbnail = "/images/demo-salon.jpg",
                        IsPublic = true,
                        ProfileCompleted = true,
                        IsApproved = true,
                        PricePerSlot = 5000,
                        CreatedAt = DateTime.Now
                    },

                    new Business
                    {
                        Name = "Serenity Spa & Wellness",
                        Email = "serenity@bookify.com",
                        PasswordHash = _hasher.HashPassword(null, "Password123!"),
                        Description = "Luxury spa treatments for full mind and body relaxation.",
                        Location = "Lekki, Lagos",
                        PhoneNumber = "08022223333",
                        CategoryId = spaCategoryId,
                        ProfileImage = "/images/demo-spa.jpg",
                        Thumbnail = "/images/demo-spa.jpg",
                        IsPublic = true,
                        ProfileCompleted = true,
                        IsApproved = true,
                        PricePerSlot = 8000,
                        CreatedAt = DateTime.Now
                    },

                    new Business
                    {
                        Name = "Kings Barbershop",
                        Email = "kings@bookify.com",
                        PasswordHash = _hasher.HashPassword(null, "Password123!"),
                        Description = "Professional barbershop for clean cuts and grooming.",
                        Location = "Ikeja, Lagos",
                        PhoneNumber = "08033334444",
                        CategoryId = barberCategoryId,
                        ProfileImage = "/images/demo-barber.jpg",
                        Thumbnail = "/images/demo-barber.jpg",
                        IsPublic = true,
                        ProfileCompleted = true,
                        IsApproved = true,
                        PricePerSlot = 3000,
                        CreatedAt = DateTime.Now
                    },

                    new Business
                    {
                        Name = "FitLife Personal Training",
                        Email = "fitlife@bookify.com",
                        PasswordHash = _hasher.HashPassword(null, "Password123!"),
                        Description = "One-on-one personal training sessions for all fitness levels.",
                        Location = "Surulere, Lagos",
                        PhoneNumber = "08044445555",
                        CategoryId = fitnessCategoryId,
                        ProfileImage = "/images/demo-fitness.jpg",
                        Thumbnail = "/images/demo-fitness.jpg",
                        IsPublic = true,
                        ProfileCompleted = true,
                        IsApproved = true,
                        PricePerSlot = 6000,
                        CreatedAt = DateTime.Now
                    }
                );

                context.SaveChanges();

                // =====================================================
                // DEMO SERVICES
                // =====================================================
                var glamour = context.Businesses.First(b => b.Email == "glamour@bookify.com");
                var serenity = context.Businesses.First(b => b.Email == "serenity@bookify.com");
                var kings = context.Businesses.First(b => b.Email == "kings@bookify.com");
                var fitlife = context.Businesses.First(b => b.Email == "fitlife@bookify.com");

                context.Services.AddRange(

                    // SALON
                    new Service
                    {
                        BusinessId = glamour.BusinessId,
                        Name = "Haircut & Styling",
                        Description = "Wash, cut, and style for all hair types.",
                        Price = 5000,
                        DurationMinutes = 60,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Service
                    {
                        BusinessId = glamour.BusinessId,
                        Name = "Hair Coloring",
                        Description = "Full color, highlights, and balayage.",
                        Price = 15000,
                        DurationMinutes = 120,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Service
                    {
                        BusinessId = glamour.BusinessId,
                        Name = "Nail Manicure",
                        Description = "Classic and gel manicure with nail art.",
                        Price = 4000,
                        DurationMinutes = 45,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },

                    // SPA
                    new Service
                    {
                        BusinessId = serenity.BusinessId,
                        Name = "Full Body Massage",
                        Description = "60-minute relaxing full body massage.",
                        Price = 12000,
                        DurationMinutes = 60,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Service
                    {
                        BusinessId = serenity.BusinessId,
                        Name = "Deep Tissue Massage",
                        Description = "Therapeutic deep tissue massage for muscle relief.",
                        Price = 15000,
                        DurationMinutes = 90,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Service
                    {
                        BusinessId = serenity.BusinessId,
                        Name = "Facial Treatment",
                        Description = "Cleansing, exfoliating, and hydrating facial.",
                        Price = 8000,
                        DurationMinutes = 45,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },

                    // BARBER
                    new Service
                    {
                        BusinessId = kings.BusinessId,
                        Name = "Haircut",
                        Description = "Clean fade, taper, or scissor cut.",
                        Price = 2500,
                        DurationMinutes = 30,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Service
                    {
                        BusinessId = kings.BusinessId,
                        Name = "Haircut & Beard",
                        Description = "Full haircut with beard shaping and lining.",
                        Price = 4000,
                        DurationMinutes = 45,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Service
                    {
                        BusinessId = kings.BusinessId,
                        Name = "Hot Towel Shave",
                        Description = "Classic straight razor shave with hot towel.",
                        Price = 3000,
                        DurationMinutes = 30,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },

                    // FITNESS
                    new Service
                    {
                        BusinessId = fitlife.BusinessId,
                        Name = "1-on-1 Training Session",
                        Description = "Personalized one-hour training with a certified trainer.",
                        Price = 8000,
                        DurationMinutes = 60,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Service
                    {
                        BusinessId = fitlife.BusinessId,
                        Name = "Fitness Assessment",
                        Description = "Full body composition and fitness level assessment.",
                        Price = 5000,
                        DurationMinutes = 45,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Service
                    {
                        BusinessId = fitlife.BusinessId,
                        Name = "Monthly Training Package",
                        Description = "8 sessions per month with a personal trainer.",
                        Price = 50000,
                        DurationMinutes = 60,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                );

                // =====================================================
                // DEMO BUSINESS HOURS (Mon–Fri 9am–5pm)
                // =====================================================
                var allBusinesses = new[]
                {
                    glamour.BusinessId,
                    serenity.BusinessId,
                    kings.BusinessId,
                    fitlife.BusinessId
                };

                foreach (var businessId in allBusinesses)
                {
                    // Monday to Friday open
                    for (int day = 1; day <= 5; day++)
                    {
                        context.BusinessHours.Add(new BusinessHour
                        {
                            BusinessId = businessId,
                            DayOfWeek = day,
                            StartTime = new TimeOnly(9, 0),
                            EndTime = new TimeOnly(17, 0),
                            IsOpen = true
                        });
                    }

                    // Saturday and Sunday closed
                    foreach (int day in new[] { 0, 6 })
                    {
                        context.BusinessHours.Add(new BusinessHour
                        {
                            BusinessId = businessId,
                            DayOfWeek = day,
                            StartTime = new TimeOnly(9, 0),
                            EndTime = new TimeOnly(17, 0),
                            IsOpen = false
                        });
                    }
                }

                context.SaveChanges();
            }
        }
    }
}