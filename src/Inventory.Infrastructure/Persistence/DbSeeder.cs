using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence;

public static class DbSeeder
{
    private static readonly (string Sku, string Name, int Cat, decimal Cost, decimal Price, int Rp, int Rq)[] ProductData =
    {
        ("BRK-1001", "Front Brake Pad Set, Ceramic", 0, 38.00m, 64.99m, 30, 60),
        ("BRK-1002", "Rear Brake Pad Set, Ceramic", 0, 32.00m, 54.99m, 25, 50),
        ("BRK-1003", "Front Brake Rotor, Vented", 0, 45.00m, 79.99m, 20, 40),
        ("BRK-1004", "Rear Brake Rotor, Solid", 0, 38.00m, 68.99m, 15, 30),
        ("BRK-1005", "Brake Fluid DOT 4, 1 L", 0, 7.50m, 13.99m, 40, 80),

        ("FLT-2001", "Engine Oil Filter, Standard", 1, 3.80m, 8.99m, 120, 240),
        ("FLT-2002", "Engine Air Filter", 1, 9.50m, 18.99m, 60, 120),
        ("FLT-2003", "Cabin Air Filter", 1, 8.00m, 16.99m, 60, 120),
        ("FLT-2004", "Fuel Filter, Inline", 1, 11.00m, 21.99m, 25, 50),
        ("FLT-2005", "Transmission Filter Kit", 1, 24.00m, 44.99m, 10, 20),

        ("BAT-3001", "Car Battery, Group 24F", 2, 95.00m, 159.99m, 15, 30),
        ("BAT-3002", "Car Battery, Group 35", 2, 105.00m, 174.99m, 15, 30),
        ("BAT-3003", "Alternator, Remanufactured", 2, 118.00m, 199.99m, 8, 16),
        ("BAT-3004", "Starter Motor, Remanufactured", 2, 98.00m, 169.99m, 8, 16),
        ("BAT-3005", "Booster Cables, 6 Gauge 20 ft", 2, 22.00m, 39.99m, 12, 24),

        ("ENG-4001", "Spark Plug, Iridium", 3, 4.90m, 10.99m, 150, 300),
        ("ENG-4002", "Ignition Coil", 3, 28.00m, 49.99m, 30, 60),
        ("ENG-4003", "Serpentine Belt", 3, 14.00m, 27.99m, 30, 60),
        ("ENG-4004", "Timing Belt Kit", 3, 78.00m, 139.99m, 8, 16),
        ("ENG-4005", "Thermostat with Housing", 3, 16.00m, 31.99m, 20, 40),

        ("LGT-5001", "Headlight Bulb H11, Halogen (Pair)", 4, 9.00m, 18.99m, 50, 100),
        ("LGT-5002", "Headlight Bulb 9005, Halogen (Pair)", 4, 9.00m, 18.99m, 50, 100),
        ("LGT-5003", "LED Headlight Kit, H11", 4, 42.00m, 79.99m, 15, 30),
        ("LGT-5004", "Brake and Tail Bulb 7443 (2-Pack)", 4, 3.60m, 8.49m, 80, 160),
        ("LGT-5005", "Turn Signal Bulb 3157 (2-Pack)", 4, 3.40m, 7.99m, 80, 160),

        ("FLD-6001", "Synthetic Motor Oil 5W-30, 5 L", 5, 26.00m, 44.99m, 80, 160),
        ("FLD-6002", "Synthetic Motor Oil 0W-20, 5 L", 5, 27.00m, 46.99m, 80, 160),
        ("FLD-6003", "Antifreeze Coolant 50/50, 3.78 L", 5, 11.00m, 19.99m, 60, 120),
        ("FLD-6004", "Windshield Washer Fluid -40, 4 L", 5, 2.60m, 5.99m, 150, 300),
        ("FLD-6005", "Automatic Transmission Fluid, 1 L", 5, 8.50m, 15.99m, 40, 80),

        ("WPR-7001", "Wiper Blade 22 in, Beam", 6, 8.50m, 17.99m, 70, 140),
        ("WPR-7002", "Wiper Blade 24 in, Beam", 6, 9.00m, 18.99m, 70, 140),
        ("WPR-7003", "Wiper Blade 26 in, Beam", 6, 9.50m, 19.99m, 60, 120),
        ("WPR-7004", "Rear Wiper Blade 12 in", 6, 5.50m, 11.99m, 40, 80),
        ("WPR-7005", "Rain Repellent Windshield Treatment", 6, 6.00m, 12.99m, 30, 60),

        ("SUS-8001", "Front Strut Assembly", 7, 92.00m, 159.99m, 10, 20),
        ("SUS-8002", "Rear Shock Absorber", 7, 48.00m, 84.99m, 12, 24),
        ("SUS-8003", "Outer Tie Rod End", 7, 14.00m, 27.99m, 20, 40),
        ("SUS-8004", "Lower Ball Joint", 7, 22.00m, 39.99m, 15, 30),
        ("SUS-8005", "Sway Bar End Link", 7, 11.00m, 21.99m, 25, 50)
    };

    public static async Task SeedAsync(InventoryDbContext db)
    {
        if (await db.Products.AnyAsync())
        {
            return;
        }

        var categories = new[]
        {
            new Category { Name = "Brakes", Description = "Pads, rotors and brake fluid" },
            new Category { Name = "Filters", Description = "Oil, air, cabin, fuel and transmission filters" },
            new Category { Name = "Batteries and Electrical", Description = "Batteries, alternators and starters" },
            new Category { Name = "Engine and Ignition", Description = "Spark plugs, coils, belts and cooling parts" },
            new Category { Name = "Lighting", Description = "Headlight and signal bulbs" },
            new Category { Name = "Fluids and Chemicals", Description = "Motor oil, coolant and fluids" },
            new Category { Name = "Wipers and Visibility", Description = "Wiper blades and treatments" },
            new Category { Name = "Suspension and Steering", Description = "Struts, shocks and steering parts" }
        };

        var specialists = new[]
        {
            new Supplier { Name = "Northern Brake Systems Ltd.", City = "Mississauga", Province = "ON", ContactEmail = "orders@northernbrake.example" },
            new Supplier { Name = "ClearFlow Filtration Inc.", City = "Burlington", Province = "ON", ContactEmail = "sales@clearflow.example" },
            new Supplier { Name = "VoltEdge Electrical Supply", City = "Montreal", Province = "QC", ContactEmail = "orders@voltedge.example" },
            new Supplier { Name = "Pinnacle Engine Components", City = "Hamilton", Province = "ON", ContactEmail = "sales@pinnacle-engine.example" },
            new Supplier { Name = "BrightBeam Lighting Co.", City = "Markham", Province = "ON", ContactEmail = "orders@brightbeam.example" },
            new Supplier { Name = "Lakeshore Fluids and Lubricants", City = "London", Province = "ON", ContactEmail = "sales@lakeshorefluids.example" },
            new Supplier { Name = "AllWeather Wiper Corp.", City = "Laval", Province = "QC", ContactEmail = "orders@allweather.example" },
            new Supplier { Name = "SteerTech Suspension Parts", City = "Kitchener", Province = "ON", ContactEmail = "sales@steertech.example" }
        };

        var generalist = new Supplier
        {
            Name = "National Auto Parts Supply",
            City = "Toronto",
            Province = "ON",
            ContactEmail = "orders@nationalparts.example"
        };

        var locations = new[]
        {
            new Location { Code = "WIN", Name = "Windsor Distribution Centre", City = "Windsor", Province = "ON" },
            new Location { Code = "LON", Name = "London Warehouse", City = "London", Province = "ON" },
            new Location { Code = "GTA", Name = "Greater Toronto Warehouse", City = "Mississauga", Province = "ON" }
        };

        var products = ProductData.Select(p => new Product
        {
            Sku = p.Sku,
            Name = p.Name,
            Category = categories[p.Cat],
            UnitCost = p.Cost,
            UnitPrice = p.Price,
            ReorderPoint = p.Rp,
            ReorderQuantity = p.Rq
        }).ToList();

        db.Categories.AddRange(categories);
        db.Suppliers.AddRange(specialists);
        db.Suppliers.Add(generalist);
        db.Locations.AddRange(locations);
        db.Products.AddRange(products);

        var supplierProducts = new List<SupplierProduct>();
        for (var i = 0; i < products.Count; i++)
        {
            var product = products[i];
            var cat = ProductData[i].Cat;
            var moq = Math.Max(1, product.ReorderQuantity / 5);

            supplierProducts.Add(new SupplierProduct
            {
                Supplier = specialists[cat],
                Product = product,
                SupplierSku = "S-" + product.Sku,
                UnitCost = product.UnitCost,
                LeadTimeDays = 5 + (i % 6),
                MinimumOrderQuantity = moq,
                IsPreferred = true
            });

            if (cat is 0 or 1 or 5)
            {
                supplierProducts.Add(new SupplierProduct
                {
                    Supplier = generalist,
                    Product = product,
                    SupplierSku = "NAP-" + product.Sku,
                    UnitCost = Math.Round(product.UnitCost * 1.08m, 2),
                    LeadTimeDays = 12 + (i % 7),
                    MinimumOrderQuantity = moq * 2,
                    IsPreferred = false
                });
            }
        }
        db.SupplierProducts.AddRange(supplierProducts);

        var random = new Random(42);
        var locationShare = new[] { 1.4, 1.0, 1.2 };

        foreach (var product in products)
        {
            for (var l = 0; l < locations.Length; l++)
            {
                var quantity = (int)(product.ReorderPoint * (0.5 + random.NextDouble() * 2.0) * locationShare[l]);

                var level = new StockLevel
                {
                    Product = product,
                    Location = locations[l]
                };
                level.Apply(quantity);
                db.StockLevels.Add(level);

                db.StockMovements.Add(new StockMovement
                {
                    Product = product,
                    Location = locations[l],
                    Type = MovementType.Adjustment,
                    QuantityChange = quantity,
                    Note = "Opening balance",
                    CreatedBy = "seed"
                });
            }
        }

        await db.SaveChangesAsync();
        Console.WriteLine($"Seeded {products.Count} products, {supplierProducts.Count} supplier-product links.");
    }
}
