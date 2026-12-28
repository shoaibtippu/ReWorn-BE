using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReWorn.Adapters.PostgreSql.Contexts;
using ReWorn.Application.Enum;
using ReWorn.Application.Models;

namespace ReWorn.Host;

public class DataSeeder(UserManager<IdentityUser> userManager, ApplicationDbContext db)
{
    private static readonly DateTime Now = DateTime.UtcNow;

    public async Task SeedAsync()
    {
        if (await db.Categories.AnyAsync()) return;

        var categories = await SeedCategoriesAsync();
        var brands = await SeedBrandsAsync();
        var profiles = await SeedUsersAsync();
        await SeedProductsAsync(categories, brands, profiles);
    }

    // ── Categories ────────────────────────────────────────────────────────
    private async Task<Dictionary<string, Category>> SeedCategoriesAsync()
    {
        var list = new[]
        {
            new Category { Id = Guid.NewGuid(), Name = "Women",       Slug = "women",       SortOrder = 1, IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Category { Id = Guid.NewGuid(), Name = "Men",         Slug = "men",         SortOrder = 2, IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Category { Id = Guid.NewGuid(), Name = "Kids",        Slug = "kids",        SortOrder = 3, IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Category { Id = Guid.NewGuid(), Name = "Bags",        Slug = "bags",        SortOrder = 4, IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Category { Id = Guid.NewGuid(), Name = "Shoes",       Slug = "shoes",       SortOrder = 5, IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Category { Id = Guid.NewGuid(), Name = "Accessories", Slug = "accessories", SortOrder = 6, IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Category { Id = Guid.NewGuid(), Name = "Outerwear",   Slug = "outerwear",   SortOrder = 7, IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Category { Id = Guid.NewGuid(), Name = "Formal",      Slug = "formal",      SortOrder = 8, IsActive = true, CreatedAt = Now, ModifiedAt = Now },
        };

        db.Categories.AddRange(list);
        await db.SaveChangesAsync();
        return list.ToDictionary(c => c.Name);
    }

    // ── Brands ────────────────────────────────────────────────────────────
    private async Task<Dictionary<string, Brand>> SeedBrandsAsync()
    {
        var list = new[]
        {
            new Brand { Id = Guid.NewGuid(), Name = "Zara",      Slug = "zara",      IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "H&M",       Slug = "hm",        IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "Mango",     Slug = "mango",     IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "Levi's",    Slug = "levis",     IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "Nike",      Slug = "nike",      IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "Adidas",    Slug = "adidas",    IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "Khaadi",    Slug = "khaadi",    IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "Gul Ahmed", Slug = "gul-ahmed", IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "Sapphire",  Slug = "sapphire",  IsActive = true, CreatedAt = Now, ModifiedAt = Now },
            new Brand { Id = Guid.NewGuid(), Name = "Bonanza",   Slug = "bonanza",   IsActive = true, CreatedAt = Now, ModifiedAt = Now },
        };

        db.Brands.AddRange(list);
        await db.SaveChangesAsync();
        return list.ToDictionary(b => b.Name);
    }

    // ── Users ─────────────────────────────────────────────────────────────
    private async Task<Dictionary<string, UserProfile>> SeedUsersAsync()
    {
        var seedUsers = new[]
        {
            (Email: "admin@reworn.com",  Password: "Admin@123456",  Role: "Admin",  DisplayName: "RE:WORN Admin",  Username: "admin",   City: "Karachi",   IsVerified: false),
            (Email: "sarah@reworn.com",  Password: "Test@123456",   Role: "Seller", DisplayName: "Sarah Ahmed",    Username: "sarah_a", City: "Karachi",   IsVerified: true),
            (Email: "amna@reworn.com",   Password: "Test@123456",   Role: "Seller", DisplayName: "Amna Malik",     Username: "amna_m",  City: "Islamabad", IsVerified: true),
            (Email: "zara@reworn.com",   Password: "Test@123456",   Role: "Buyer",  DisplayName: "Zara Khan",      Username: "zara_k",  City: "Lahore",    IsVerified: false),
        };

        var profiles = new Dictionary<string, UserProfile>();

        foreach (var u in seedUsers)
        {
            if (await userManager.FindByEmailAsync(u.Email) is not null) continue;

            var identity = new IdentityUser { UserName = u.Email, Email = u.Email, EmailConfirmed = true };
            await userManager.CreateAsync(identity, u.Password);
            await userManager.AddToRoleAsync(identity, u.Role);

            var profile = new UserProfile
            {
                Id = Guid.NewGuid(),
                UserIdentityId = identity.Id,
                DisplayName = u.DisplayName,
                Username = u.Username,
                City = u.City,
                IsVerifiedSeller = u.IsVerified,
                CreatedAt = Now,
                ModifiedAt = Now,
            };

            db.Users.Add(profile);
            profiles[u.Email] = profile;
        }

        await db.SaveChangesAsync();
        return profiles;
    }

    // ── Products ──────────────────────────────────────────────────────────
    private async Task SeedProductsAsync(
        Dictionary<string, Category> cats,
        Dictionary<string, Brand> brands,
        Dictionary<string, UserProfile> profiles)
    {
        if (!profiles.TryGetValue("sarah@reworn.com", out var sarah) ||
            !profiles.TryGetValue("amna@reworn.com", out var amna))
            return;

        var products = new List<(Product Product, string[] ImageSeeds)>
        {
            (new Product
            {
                Id = Guid.NewGuid(), Title = "Zara Floral Midi Dress",
                Description = "Gorgeous floral midi dress from Zara. Only worn twice to events. No stains or damage. Perfect for weddings or parties.",
                Price = 4500, OriginalPrice = 9500, IsNegotiable = true, MinAcceptablePrice = 3800,
                Condition = ProductCondition.LikeNew, Status = ProductStatus.Active,
                Size = "S", Color = "Blush Pink", City = "Karachi",
                CategoryId = cats["Women"].Id, BrandId = brands["Zara"].Id, SellerId = sarah.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["dress-floral", "dress-detail"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Levi's 501 Original Jeans",
                Description = "Classic Levi's 501 in dark indigo. Worn a few times, like new condition. Waist 32, length 32.",
                Price = 6500, OriginalPrice = 12000, IsNegotiable = false,
                Condition = ProductCondition.Excellent, Status = ProductStatus.Active,
                Size = "32x32", Color = "Dark Indigo", City = "Karachi",
                CategoryId = cats["Men"].Id, BrandId = brands["Levi's"].Id, SellerId = sarah.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["jeans-levis", "jeans-detail"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Khaadi Embroidered Lawn Suit",
                Description = "3-piece embroidered lawn suit from Khaadi summer collection. Never stitched, in original packaging.",
                Price = 5800, OriginalPrice = 8500, IsNegotiable = true, MinAcceptablePrice = 5000,
                Condition = ProductCondition.BrandNew, Status = ProductStatus.Active,
                Size = "M", Color = "Sage Green", City = "Karachi",
                CategoryId = cats["Women"].Id, BrandId = brands["Khaadi"].Id, SellerId = sarah.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["lawn-suit", "lawn-embroidery"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Nike Air Max 270 — White",
                Description = "Nike Air Max 270 in white/black. Size UK 9. Worn 5-6 times only, soles still clean.",
                Price = 11000, OriginalPrice = 22000, IsNegotiable = true, MinAcceptablePrice = 9500,
                Condition = ProductCondition.Good, Status = ProductStatus.Active,
                Size = "UK 9", Color = "White/Black", City = "Islamabad",
                CategoryId = cats["Shoes"].Id, BrandId = brands["Nike"].Id, SellerId = amna.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["nike-air-max", "nike-sole"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Mango Leather Tote Bag — Tan",
                Description = "Mango genuine leather tote in tan. Spacious interior with laptop sleeve. Minor scratch on bottom corner.",
                Price = 8900, OriginalPrice = 18000, IsNegotiable = false,
                Condition = ProductCondition.Good, Status = ProductStatus.Active,
                Size = "One Size", Color = "Tan", City = "Islamabad",
                CategoryId = cats["Bags"].Id, BrandId = brands["Mango"].Id, SellerId = amna.Id,
                CreatedAt = Now, ModifiedAt = Now,
                Defects = "Minor scratch on bottom-left corner."
            }, ["tote-bag", "bag-interior"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Adidas Oversized Hoodie — Black",
                Description = "Classic Adidas trefoil hoodie in black. Size L. Cozy and thick, great for winters.",
                Price = 3200, OriginalPrice = 7000, IsNegotiable = true, MinAcceptablePrice = 2800,
                Condition = ProductCondition.Excellent, Status = ProductStatus.Active,
                Size = "L", Color = "Black", City = "Islamabad",
                CategoryId = cats["Men"].Id, BrandId = brands["Adidas"].Id, SellerId = amna.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["hoodie-adidas", "hoodie-logo"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Sapphire Formal Shalwar Kameez",
                Description = "Sapphire formal men's suit in dark charcoal grey. Tailored fit. Worn once to a wedding.",
                Price = 7500, OriginalPrice = 14000, IsNegotiable = false,
                Condition = ProductCondition.LikeNew, Status = ProductStatus.Active,
                Size = "M", Color = "Charcoal Grey", City = "Karachi",
                CategoryId = cats["Formal"].Id, BrandId = brands["Sapphire"].Id, SellerId = sarah.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["formal-suit", "suit-detail"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "H&M Kids Puffer Jacket — Red",
                Description = "H&M kids winter puffer jacket, age 5-6 years. Barely used, all zippers and snaps work perfectly.",
                Price = 2200, OriginalPrice = 4500, IsNegotiable = true, MinAcceptablePrice = 1800,
                Condition = ProductCondition.Excellent, Status = ProductStatus.Active,
                Size = "5-6Y", Color = "Red", City = "Lahore",
                CategoryId = cats["Kids"].Id, BrandId = brands["H&M"].Id, SellerId = amna.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["kids-jacket", "kids-jacket-back"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Gul Ahmed Karandi Suit — Winter Collection",
                Description = "Warm karandi fabric suit from Gul Ahmed. Unstitched. Beautiful thread work on neckline.",
                Price = 4200, OriginalPrice = 6800, IsNegotiable = false,
                Condition = ProductCondition.BrandNew, Status = ProductStatus.Active,
                Size = "One Size", Color = "Maroon", City = "Karachi",
                CategoryId = cats["Women"].Id, BrandId = brands["Gul Ahmed"].Id, SellerId = sarah.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["karandi-suit", "karandi-work"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Gold Hoop Earrings Set",
                Description = "Three-piece hoop earring set in gold tone. Perfect condition, no tarnish. Wore only twice.",
                Price = 1200, OriginalPrice = 2800, IsNegotiable = true, MinAcceptablePrice = 900,
                Condition = ProductCondition.LikeNew, Status = ProductStatus.Active,
                Size = "One Size", Color = "Gold", City = "Lahore",
                CategoryId = cats["Accessories"].Id, SellerId = amna.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["earrings-gold", "earrings-set"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Zara Trench Coat — Camel",
                Description = "Classic camel trench coat from Zara. Double-breasted with belt. Size M. Great for autumn.",
                Price = 14500, OriginalPrice = 28000, IsNegotiable = true, MinAcceptablePrice = 12000,
                Condition = ProductCondition.Excellent, Status = ProductStatus.Active,
                Size = "M", Color = "Camel", City = "Islamabad",
                CategoryId = cats["Outerwear"].Id, BrandId = brands["Zara"].Id, SellerId = amna.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["trench-coat", "trench-back"]),

            (new Product
            {
                Id = Guid.NewGuid(), Title = "Bonanza Satrangi Kurta — Eid Edition",
                Description = "Limited edition Eid kurta from Bonanza Satrangi. Intricate embroidery. Size L. Worn once.",
                Price = 3800, OriginalPrice = 7200, IsNegotiable = false,
                Condition = ProductCondition.LikeNew, Status = ProductStatus.Active,
                Size = "L", Color = "Ivory White", City = "Karachi",
                CategoryId = cats["Men"].Id, BrandId = brands["Bonanza"].Id, SellerId = sarah.Id,
                CreatedAt = Now, ModifiedAt = Now,
            }, ["kurta-bonanza", "kurta-embroidery"]),
        };

        var allImages = new List<ProductImage>();

        foreach (var (product, imageSeeds) in products)
        {
            db.Products.Add(product);

            for (var i = 0; i < imageSeeds.Length; i++)
            {
                allImages.Add(new ProductImage
                {
                    Id = Guid.NewGuid(),
                    Url = $"https://picsum.photos/seed/{imageSeeds[i]}/600/800",
                    IsCover = i == 0,
                    SortOrder = i,
                    ProductId = product.Id,
                    CreatedAt = Now,
                    ModifiedAt = Now,
                });
            }
        }

        db.ProductImages.AddRange(allImages);
        await db.SaveChangesAsync();
    }
}
