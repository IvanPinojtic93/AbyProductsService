using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductsService.Domain.Entities;

namespace ProductsService.Infrastructure.Persistence;

public static class DbSeeder
{
    private const string Electronics = "electronics";
    private const string Peripherals = "peripherals";
    private const string Accessories = "accessories";
    private const string Audio = "audio";
    private const string Desk = "desk";
    private const string Ergonomics = "ergonomics";
    private const string Gaming = "gaming";
    private const string SmartHome = "smart-home";
    private const string Photography = "photography";
    private const string Mobile = "mobile";
    private const string Security = "security";
    private const string Office = "office";
    private const string Computers = "computers";
    private const string Networking = "networking";
    private const string Displays = "displays";
    private const string Storage = "storage";

    // Stable StockItem GUIDs — must match StockItemIds in inventory-service/DbSeeder.cs
    private static readonly Guid[] StockItemIds =
    [
        new("00000001-0000-0000-0002-000000000000"),
        new("00000002-0000-0000-0002-000000000000"),
        new("00000003-0000-0000-0002-000000000000"),
        new("00000004-0000-0000-0002-000000000000"),
        new("00000005-0000-0000-0002-000000000000"),
        new("00000006-0000-0000-0002-000000000000"),
        new("00000007-0000-0000-0002-000000000000"),
        new("00000008-0000-0000-0002-000000000000"),
        new("00000009-0000-0000-0002-000000000000"),
        new("0000000a-0000-0000-0002-000000000000"),
        new("0000000b-0000-0000-0002-000000000000"),
        new("0000000c-0000-0000-0002-000000000000"),
        new("0000000d-0000-0000-0002-000000000000"),
        new("0000000e-0000-0000-0002-000000000000"),
        new("0000000f-0000-0000-0002-000000000000"),
        new("00000010-0000-0000-0002-000000000000"),
        new("00000011-0000-0000-0002-000000000000"),
        new("00000012-0000-0000-0002-000000000000"),
        new("00000013-0000-0000-0002-000000000000"),
        new("00000014-0000-0000-0002-000000000000"),
        new("00000015-0000-0000-0002-000000000000"),
        new("00000016-0000-0000-0002-000000000000"),
        new("00000017-0000-0000-0002-000000000000"),
        new("00000018-0000-0000-0002-000000000000"),
        new("00000019-0000-0000-0002-000000000000"),
        new("0000001a-0000-0000-0002-000000000000"),
        new("0000001b-0000-0000-0002-000000000000"),
        new("0000001c-0000-0000-0002-000000000000"),
        new("0000001d-0000-0000-0002-000000000000"),
        new("0000001e-0000-0000-0002-000000000000"),
        new("0000001f-0000-0000-0002-000000000000"),
        new("00000020-0000-0000-0002-000000000000"),
        new("00000021-0000-0000-0002-000000000000"),
        new("00000022-0000-0000-0002-000000000000"),
        new("00000023-0000-0000-0002-000000000000"),
        new("00000024-0000-0000-0002-000000000000"),
        new("00000025-0000-0000-0002-000000000000"),
        new("00000026-0000-0000-0002-000000000000"),
        new("00000027-0000-0000-0002-000000000000"),
        new("00000028-0000-0000-0002-000000000000"),
        new("00000029-0000-0000-0002-000000000000"),
        new("0000002a-0000-0000-0002-000000000000"),
        new("0000002b-0000-0000-0002-000000000000"),
        new("0000002c-0000-0000-0002-000000000000"),
        new("0000002d-0000-0000-0002-000000000000"),
        new("0000002e-0000-0000-0002-000000000000"),
        new("0000002f-0000-0000-0002-000000000000"),
        new("00000030-0000-0000-0002-000000000000"),
        new("00000031-0000-0000-0002-000000000000"),
        new("00000032-0000-0000-0002-000000000000"),
        new("00000033-0000-0000-0002-000000000000"),
        new("00000034-0000-0000-0002-000000000000"),
        new("00000035-0000-0000-0002-000000000000"),
        new("00000036-0000-0000-0002-000000000000"),
        new("00000037-0000-0000-0002-000000000000"),
        new("00000038-0000-0000-0002-000000000000"),
        new("00000039-0000-0000-0002-000000000000"),
        new("0000003a-0000-0000-0002-000000000000"),
        new("0000003b-0000-0000-0002-000000000000"),
        new("0000003c-0000-0000-0002-000000000000"),
        new("0000003d-0000-0000-0002-000000000000"),
        new("0000003e-0000-0000-0002-000000000000"),
        new("0000003f-0000-0000-0002-000000000000"),
        new("00000040-0000-0000-0002-000000000000"),
        new("00000041-0000-0000-0002-000000000000"),
    ];

    // Stable GUIDs — must match inventory-service/DbSeeder.cs
    internal static readonly Guid[] ProductIds =
    [
        new("00000001-0000-0000-0000-000000000000"),
        new("00000002-0000-0000-0000-000000000000"),
        new("00000003-0000-0000-0000-000000000000"),
        new("00000004-0000-0000-0000-000000000000"),
        new("00000005-0000-0000-0000-000000000000"),
        new("00000006-0000-0000-0000-000000000000"),
        new("00000007-0000-0000-0000-000000000000"),
        new("00000008-0000-0000-0000-000000000000"),
        new("00000009-0000-0000-0000-000000000000"),
        new("0000000a-0000-0000-0000-000000000000"),
        new("0000000b-0000-0000-0000-000000000000"),
        new("0000000c-0000-0000-0000-000000000000"),
        new("0000000d-0000-0000-0000-000000000000"),
        new("0000000e-0000-0000-0000-000000000000"),
        new("0000000f-0000-0000-0000-000000000000"),
        new("00000010-0000-0000-0000-000000000000"),
        new("00000011-0000-0000-0000-000000000000"),
        new("00000012-0000-0000-0000-000000000000"),
        new("00000013-0000-0000-0000-000000000000"),
        new("00000014-0000-0000-0000-000000000000"),
        new("00000015-0000-0000-0000-000000000000"),
        new("00000016-0000-0000-0000-000000000000"),
        new("00000017-0000-0000-0000-000000000000"),
        new("00000018-0000-0000-0000-000000000000"),
        new("00000019-0000-0000-0000-000000000000"),
        new("0000001a-0000-0000-0000-000000000000"),
        new("0000001b-0000-0000-0000-000000000000"),
        new("0000001c-0000-0000-0000-000000000000"),
        new("0000001d-0000-0000-0000-000000000000"),
        new("0000001e-0000-0000-0000-000000000000"),
        new("0000001f-0000-0000-0000-000000000000"),
        new("00000020-0000-0000-0000-000000000000"),
        new("00000021-0000-0000-0000-000000000000"),
        new("00000022-0000-0000-0000-000000000000"),
        new("00000023-0000-0000-0000-000000000000"),
        new("00000024-0000-0000-0000-000000000000"),
        new("00000025-0000-0000-0000-000000000000"),
        new("00000026-0000-0000-0000-000000000000"),
        new("00000027-0000-0000-0000-000000000000"),
        new("00000028-0000-0000-0000-000000000000"),
        new("00000029-0000-0000-0000-000000000000"),
        new("0000002a-0000-0000-0000-000000000000"),
        new("0000002b-0000-0000-0000-000000000000"),
        new("0000002c-0000-0000-0000-000000000000"),
        new("0000002d-0000-0000-0000-000000000000"),
        new("0000002e-0000-0000-0000-000000000000"),
        new("0000002f-0000-0000-0000-000000000000"),
        new("00000030-0000-0000-0000-000000000000"),
        new("00000031-0000-0000-0000-000000000000"),
        new("00000032-0000-0000-0000-000000000000"),
        new("00000033-0000-0000-0000-000000000000"),
        new("00000034-0000-0000-0000-000000000000"),
        new("00000035-0000-0000-0000-000000000000"),
        new("00000036-0000-0000-0000-000000000000"),
        new("00000037-0000-0000-0000-000000000000"),
        new("00000038-0000-0000-0000-000000000000"),
        new("00000039-0000-0000-0000-000000000000"),
        new("0000003a-0000-0000-0000-000000000000"),
        new("0000003b-0000-0000-0000-000000000000"),
        new("0000003c-0000-0000-0000-000000000000"),
        new("0000003d-0000-0000-0000-000000000000"),
        new("0000003e-0000-0000-0000-000000000000"),
        new("0000003f-0000-0000-0000-000000000000"),
        new("00000040-0000-0000-0000-000000000000"),
        new("00000041-0000-0000-0000-000000000000"),
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductsDbContext>();

        await db.Database.MigrateAsync();

        if (!await db.Products.AnyAsync())
        {
            var ids = ProductIds;
            var sids = StockItemIds;
            db.Products.AddRange(
                new Product { Id = ids[0], Name = "Laptop Pro 15", Description = "High-performance 15\" laptop, 32 GB RAM, Intel Core Ultra 7", Price = 1299.99, IsAvailable = true, StockItemId = sids[0] },
                new Product { Id = ids[1], Name = "Wireless Headphones", Description = "Active noise-cancelling over-ear headphones, 40 h battery", Price = 249.99, IsAvailable = true, StockItemId = sids[1] },
                new Product { Id = ids[2], Name = "Mechanical Keyboard", Description = "Compact TKL RGB mechanical keyboard, Cherry MX switches", Price = 149.99, IsAvailable = true, StockItemId = sids[2] },
                new Product { Id = ids[3], Name = "USB-C Hub 7-in-1", Description = "HDMI 4K, USB-A x3, SD/microSD, 100 W PD passthrough", Price = 59.99, IsAvailable = true, StockItemId = sids[3] },
                new Product { Id = ids[4], Name = "Monitor 27\" 4K", Description = "IPS 4K UHD display, 144 Hz, 1 ms, HDR400", Price = 549.99, IsAvailable = true, StockItemId = sids[4] },
                new Product { Id = ids[5], Name = "Wireless Mouse", Description = "Ergonomic silent wireless mouse, 18-month battery life", Price = 49.99, IsAvailable = true, StockItemId = sids[5] },
                new Product { Id = ids[6], Name = "External SSD 2 TB", Description = "USB 3.2 Gen 2, 2 000 MB/s read, pocket-sized", Price = 129.99, IsAvailable = true, StockItemId = sids[6] },
                new Product { Id = ids[7], Name = "Laptop Stand", Description = "Foldable aluminium stand, 6 height settings", Price = 34.99, IsAvailable = true, StockItemId = sids[7] },
                new Product { Id = ids[8], Name = "Webcam 4K", Description = "4K autofocus webcam with built-in stereo microphone", Price = 89.99, IsAvailable = true, StockItemId = sids[8] },
                new Product { Id = ids[9], Name = "Smart Power Strip", Description = "6 outlets, 4 USB-A, 1 USB-C, surge protection", Price = 39.99, IsAvailable = true, StockItemId = sids[9] },
                new Product { Id = ids[10], Name = "Noise-Cancelling Earbuds", Description = "True wireless ANC earbuds, 32 h total battery", Price = 119.99, IsAvailable = true, StockItemId = sids[10] },
                new Product { Id = ids[11], Name = "Wi-Fi 6E Router", Description = "Tri-band Wi-Fi 6E, 7 200 Mbps, 6 antennas", Price = 199.99, IsAvailable = true, StockItemId = sids[11] },
                new Product { Id = ids[12], Name = "Portable Charger 20000", Description = "20 000 mAh, 65 W USB-C PD fast charge, 2× USB-A", Price = 59.99, IsAvailable = false, StockItemId = sids[12] },
                new Product { Id = ids[13], Name = "Dual Monitor Arm", Description = "Full-motion VESA 75/100 arm for two monitors up to 32\"", Price = 79.99, IsAvailable = true, StockItemId = sids[13] },
                new Product { Id = ids[14], Name = "Mechanical Numpad", Description = "Compact wireless numpad, hot-swappable switches", Price = 49.99, IsAvailable = true, StockItemId = sids[14] },
                new Product { Id = ids[15], Name = "Gaming Headset 7.1", Description = "Surround-sound USB gaming headset, 50 mm drivers, detachable mic", Price = 89.99, IsAvailable = true, StockItemId = sids[15] },
                new Product { Id = ids[16], Name = "Gaming Mouse", Description = "Lightweight optical gaming mouse, 25 600 DPI, 6 programmable buttons", Price = 69.99, IsAvailable = true, StockItemId = sids[16] },
                new Product { Id = ids[17], Name = "Gaming Mousepad XL", Description = "900 × 400 mm extended cloth mousepad, stitched edges", Price = 24.99, IsAvailable = true, StockItemId = sids[17] },
                new Product { Id = ids[18], Name = "Full-Size RGB Keyboard", Description = "Full-size mechanical keyboard, per-key RGB, linear switches", Price = 129.99, IsAvailable = true, StockItemId = sids[18] },
                new Product { Id = ids[19], Name = "Gaming Chair", Description = "Racing-style ergonomic chair, lumbar support, 160° recline", Price = 299.99, IsAvailable = true, StockItemId = sids[19] },
                new Product { Id = ids[20], Name = "Electric Standing Desk", Description = "Motorised sit-stand desk, 120 × 60 cm, memory presets", Price = 499.99, IsAvailable = true, StockItemId = sids[20] },
                new Product { Id = ids[21], Name = "Monitor 24\" 165 Hz", Description = "24\" IPS FHD 165 Hz gaming monitor, 1 ms GTG, FreeSync Premium", Price = 249.99, IsAvailable = true, StockItemId = sids[21] },
                new Product { Id = ids[22], Name = "USB Condenser Microphone", Description = "Cardioid condenser mic, USB-C, 192 kHz/24-bit, built-in headphone output", Price = 99.99, IsAvailable = true, StockItemId = sids[22] },
                new Product { Id = ids[23], Name = "Ring Light 18\" with Stand", Description = "18\" bi-colour LED ring light, 2 700–6 500 K, 2 m stand, phone clip", Price = 79.99, IsAvailable = true, StockItemId = sids[23] },
                new Product { Id = ids[24], Name = "Capture Card 4K", Description = "USB-C 4K60 passthrough capture card, zero-lag for streaming", Price = 149.99, IsAvailable = true, StockItemId = sids[24] },
                new Product { Id = ids[25], Name = "Drawing Tablet A5", Description = "8192-level pressure-sensitive pen tablet, wireless, A5 active area", Price = 119.99, IsAvailable = true, StockItemId = sids[25] },
                new Product { Id = ids[26], Name = "Smart Speaker Mini", Description = "Compact Wi-Fi & Bluetooth smart speaker, voice assistant built-in", Price = 49.99, IsAvailable = true, StockItemId = sids[26] },
                new Product { Id = ids[27], Name = "Smart Display 8\"", Description = "8\" touchscreen smart display with video calling and smart-home hub", Price = 129.99, IsAvailable = true, StockItemId = sids[27] },
                new Product { Id = ids[28], Name = "Smart Plug 4-Pack", Description = "Wi-Fi smart plugs with energy monitoring, compatible with Alexa & Google", Price = 39.99, IsAvailable = true, StockItemId = sids[28] },
                new Product { Id = ids[29], Name = "RGB Smart Bulb 4-Pack", Description = "16M-colour RGBWW E27 bulbs, 800 lm, app & voice control", Price = 44.99, IsAvailable = true, StockItemId = sids[29] },
                new Product { Id = ids[30], Name = "Indoor Security Camera", Description = "2K Wi-Fi indoor camera, pan-tilt, two-way audio, motion alerts", Price = 59.99, IsAvailable = true, StockItemId = sids[30] },
                new Product { Id = ids[31], Name = "Outdoor Security Camera", Description = "4K PoE outdoor camera, colour night vision, IP67, NAS support", Price = 99.99, IsAvailable = true, StockItemId = sids[31] },
                new Product { Id = ids[32], Name = "Video Doorbell", Description = "1080p HD video doorbell, two-way audio, motion zones, battery-powered", Price = 89.99, IsAvailable = true, StockItemId = sids[32] },
                new Product { Id = ids[33], Name = "Smart Thermostat", Description = "Learning Wi-Fi thermostat, energy-saving schedule, OLED display", Price = 149.99, IsAvailable = true, StockItemId = sids[33] },
                new Product { Id = ids[34], Name = "Robot Vacuum & Mop", Description = "LiDAR robot vacuum/mop combo, 5 000 Pa suction, auto-empty base", Price = 449.99, IsAvailable = true, StockItemId = sids[34] },
                new Product { Id = ids[35], Name = "Wireless Charger Pad 15 W", Description = "Qi2-certified 15 W fast-charge pad, USB-C, multi-device compatible", Price = 29.99, IsAvailable = true, StockItemId = sids[35] },
                new Product { Id = ids[36], Name = "Laptop Sleeve 14\"", Description = "Slim neoprene sleeve with accessory pocket, fits 13\"–14\" laptops", Price = 19.99, IsAvailable = true, StockItemId = sids[36] },
                new Product { Id = ids[37], Name = "Laptop Bag 15.6\"", Description = "Water-resistant laptop backpack, USB charging port, 30 L", Price = 59.99, IsAvailable = true, StockItemId = sids[37] },
                new Product { Id = ids[38], Name = "Cable Management Box", Description = "Wooden cable organiser box, 30 × 13 × 13 cm, 6 cable slots", Price = 22.99, IsAvailable = true, StockItemId = sids[38] },
                new Product { Id = ids[39], Name = "Monitor Light Bar", Description = "Asymmetric LED monitor light bar, auto-dimming, USB-C, no screen glare", Price = 44.99, IsAvailable = true, StockItemId = sids[39] },
                new Product { Id = ids[40], Name = "USB-C Docking Station 12-in-1", Description = "Triple-display USB-C dock: 2× HDMI, DP, 4× USB-A, 2× USB-C, SD, Ethernet", Price = 109.99, IsAvailable = true, StockItemId = sids[40] },
                new Product { Id = ids[41], Name = "USB Bluetooth Adapter 5.3", Description = "Nano USB Bluetooth 5.3 dongle, plug-and-play, 100 m range", Price = 14.99, IsAvailable = true, StockItemId = sids[41] },
                new Product { Id = ids[42], Name = "NVMe SSD 1 TB PCIe 4.0", Description = "M.2 2280 NVMe PCIe 4.0, 7 400/6 900 MB/s read/write, 5-year warranty", Price = 89.99, IsAvailable = true, StockItemId = sids[42] },
                new Product { Id = ids[43], Name = "DDR5 RAM Kit 32 GB", Description = "2 × 16 GB DDR5-6000 CL30, XMP 3.0, low-profile heat spreader", Price = 119.99, IsAvailable = true, StockItemId = sids[43] },
                new Product { Id = ids[44], Name = "240 mm AIO CPU Cooler", Description = "240 mm all-in-one liquid cooler, ARGB fans, Intel/AMD universal mount", Price = 89.99, IsAvailable = true, StockItemId = sids[44] },
                new Product { Id = ids[45], Name = "Compact 65% Keyboard", Description = "65% layout wireless mechanical keyboard, triple-mode, PBT keycaps", Price = 99.99, IsAvailable = true, StockItemId = sids[45] },
                new Product { Id = ids[46], Name = "Ergonomic Trackball Mouse", Description = "Wireless trackball mouse, thumb-operated, 2 000 DPI, palm rest", Price = 59.99, IsAvailable = true, StockItemId = sids[46] },
                new Product { Id = ids[47], Name = "Standalone VR Headset", Description = "All-in-one VR headset, 4K display, 6DoF tracking, 256 GB storage", Price = 499.99, IsAvailable = true, StockItemId = sids[47] },
                new Product { Id = ids[48], Name = "Action Camera 4K", Description = "Waterproof 4K/60fps action cam, HyperSmooth stabilisation, 10 m depth", Price = 299.99, IsAvailable = true, StockItemId = sids[48] },
                new Product { Id = ids[49], Name = "Foldable Drone with 4K Camera", Description = "Foldable GPS drone, 4K/30fps, 30-min flight time, obstacle avoidance", Price = 549.99, IsAvailable = true, StockItemId = sids[49] },
                new Product { Id = ids[50], Name = "3-Axis Gimbal Stabilizer", Description = "Smartphone 3-axis gimbal, 300 g payload, 14-h battery, subject tracking", Price = 129.99, IsAvailable = true, StockItemId = sids[50] },
                new Product { Id = ids[51], Name = "Mini Projector 1080p", Description = "Native 1080p LED projector, 900 ANSI lumens, HDMI/USB/Wi-Fi, 200\" max", Price = 299.99, IsAvailable = true, StockItemId = sids[51] },
                new Product { Id = ids[52], Name = "White Noise Machine", Description = "30 soothing sounds, timer, night light, USB-powered sleep aid", Price = 34.99, IsAvailable = true, StockItemId = sids[52] },
                new Product { Id = ids[53], Name = "Desk Organiser Set", Description = "5-piece bamboo desk organiser: pen holder, letter tray, phone stand", Price = 49.99, IsAvailable = true, StockItemId = sids[53] },
                new Product { Id = ids[54], Name = "Monitor Riser with Drawer", Description = "Bamboo monitor riser, 2-drawer storage, supports up to 27\" / 10 kg", Price = 39.99, IsAvailable = true, StockItemId = sids[54] },
                new Product { Id = ids[55], Name = "Ergonomic Footrest", Description = "Adjustable rocking footrest, memory foam top, 0–30° tilt", Price = 44.99, IsAvailable = true, StockItemId = sids[55] },
                new Product { Id = ids[56], Name = "Memory Foam Wrist Rest", Description = "Keyboard & mouse wrist rest set, memory foam, non-slip base", Price = 24.99, IsAvailable = true, StockItemId = sids[56] },
                new Product { Id = ids[57], Name = "Anti-Fatigue Standing Mat", Description = "Ergonomic standing mat, 75 × 50 cm, 3/4\" thick, bevelled edges", Price = 59.99, IsAvailable = true, StockItemId = sids[57] },
                new Product { Id = ids[58], Name = "Blue Light Blocking Glasses", Description = "Unisex blue-light-filter glasses, UV400, anti-reflective, flexible frame", Price = 29.99, IsAvailable = true, StockItemId = sids[58] },
                new Product { Id = ids[59], Name = "Portable Document Scanner", Description = "A4 duplex sheet-fed scanner, 600 DPI, USB-C, scan to PDF/JPEG", Price = 129.99, IsAvailable = true, StockItemId = sids[59] },
                new Product { Id = ids[60], Name = "Wireless Label Printer", Description = "Bluetooth thermal label printer, 300 DPI, 20–40 mm labels, iOS/Android", Price = 59.99, IsAvailable = true, StockItemId = sids[60] },
                new Product { Id = ids[61], Name = "2-Bay NAS Enclosure", Description = "2-bay NAS, Gigabit Ethernet, RAID 0/1, transcoding, up to 2 × 16 TB", Price = 229.99, IsAvailable = true, StockItemId = sids[61] },
                new Product { Id = ids[62], Name = "8-Port Gigabit Switch", Description = "Unmanaged 8-port Gigabit Ethernet switch, plug-and-play, fanless", Price = 29.99, IsAvailable = true, StockItemId = sids[62] },
                new Product { Id = ids[63], Name = "Compact Power Bank 10000 mAh", Description = "10 000 mAh slim power bank, 22.5 W USB-C PD + USB-A, airline-safe", Price = 39.99, IsAvailable = true, StockItemId = sids[63] },
                new Product { Id = ids[64], Name = "Universal Travel Adapter", Description = "Worldwide travel adapter, 2× USB-A + 1× USB-C, surge protection, 200+ countries", Price = 34.99, IsAvailable = true, StockItemId = sids[64] }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Tags.AnyAsync())
        {
            var tags = TagIds.Select(kv => new Tag { Id = kv.Value, Name = kv.Key }).ToList();
            db.Tags.AddRange(tags);
            await db.SaveChangesAsync();
        }

        var hasProductTags = await db.Products
            .AnyAsync(p => p.Tags.Any());

        if (!hasProductTags)
        {
            var tagsByName = await db.Tags.ToDictionaryAsync(t => t.Name);
            var productsById = await db.Products.Include(p => p.Tags).ToDictionaryAsync(p => p.Id);

            foreach (var (productIndex, tagNames) in ProductTagSeeds)
            {
                var productId = ProductIds[productIndex];
                if (!productsById.TryGetValue(productId, out var product)) continue;
                foreach (var tagName in tagNames)
                {
                    if (tagsByName.TryGetValue(tagName, out var tag))
                        product.Tags.Add(tag);
                }
            }

            await db.SaveChangesAsync();
        }
    }

    // Maps product array index → tag name constants used at seed time
    private static readonly (int Index, string[] Tags)[] ProductTagSeeds =
    [
        (0,  [Electronics, Computers]),
        (1,  [Electronics, Audio]),
        (2,  [Electronics, Peripherals]),
        (3,  [Electronics, Accessories]),
        (4,  [Electronics, Displays]),
        (5,  [Electronics, Peripherals]),
        (6,  [Electronics, Storage]),
        (7,  [Desk, Ergonomics]),
        (8,  [Electronics, Peripherals]),
        (9,  [Electronics, Accessories]),
        (10, [Electronics, Audio]),
        (11, [Electronics, Networking]),
        (12, [Electronics, Accessories]),
        (13, [Desk, Ergonomics]),
        (14, [Electronics, Peripherals]),
        (15, [Electronics, Audio, Gaming]),
        (16, [Electronics, Peripherals, Gaming]),
        (17, [Desk, Gaming]),
        (18, [Electronics, Peripherals, Gaming]),
        (19, [Desk, Ergonomics, Gaming]),
        (20, [Desk, Ergonomics]),
        (21, [Electronics, Displays]),
        (22, [Electronics, Audio, Office]),
        (23, [Electronics, Photography, Office]),
        (24, [Electronics, Gaming, Peripherals]),
        (25, [Electronics, Peripherals, Office]),
        (26, [Electronics, SmartHome, Audio]),
        (27, [Electronics, SmartHome]),
        (28, [Electronics, SmartHome, Accessories]),
        (29, [Electronics, SmartHome, Accessories]),
        (30, [Electronics, SmartHome, Security]),
        (31, [Electronics, SmartHome, Security]),
        (32, [Electronics, SmartHome, Security]),
        (33, [Electronics, SmartHome]),
        (34, [Electronics, SmartHome]),
        (35, [Electronics, Mobile, Accessories]),
        (36, [Accessories, Office]),
        (37, [Accessories, Office]),
        (38, [Desk, Accessories]),
        (39, [Electronics, Desk, Accessories]),
        (40, [Electronics, Accessories, Peripherals]),
        (41, [Electronics, Accessories]),
        (42, [Electronics, Storage]),
        (43, [Electronics, Computers]),
        (44, [Electronics, Computers]),
        (45, [Electronics, Peripherals]),
        (46, [Electronics, Peripherals, Ergonomics]),
        (47, [Electronics, Gaming]),
        (48, [Electronics, Photography]),
        (49, [Electronics, Photography]),
        (50, [Electronics, Photography, Accessories]),
        (51, [Electronics, Displays]),
        (52, [Electronics, Office]),
        (53, [Desk, Office]),
        (54, [Desk, Ergonomics]),
        (55, [Desk, Ergonomics]),
        (56, [Desk, Ergonomics, Peripherals]),
        (57, [Desk, Ergonomics]),
        (58, [Accessories, Office]),
        (59, [Electronics, Office]),
        (60, [Electronics, Office]),
        (61, [Electronics, Networking, Storage]),
        (62, [Electronics, Networking]),
        (63, [Electronics, Mobile, Accessories]),
        (64, [Electronics, Mobile, Accessories]),
    ];

    private static readonly Dictionary<string, Guid> TagIds = new()
    {
        [Electronics] = new Guid("00000001-0000-0000-0001-000000000000"),
        [Peripherals] = new Guid("00000002-0000-0000-0001-000000000000"),
        [Accessories] = new Guid("00000003-0000-0000-0001-000000000000"),
        [Audio] = new Guid("00000004-0000-0000-0001-000000000000"),
        [Desk] = new Guid("00000005-0000-0000-0001-000000000000"),
        [Ergonomics] = new Guid("00000006-0000-0000-0001-000000000000"),
        [Gaming] = new Guid("00000007-0000-0000-0001-000000000000"),
        [SmartHome] = new Guid("00000008-0000-0000-0001-000000000000"),
        [Photography] = new Guid("00000009-0000-0000-0001-000000000000"),
        [Mobile] = new Guid("0000000a-0000-0000-0001-000000000000"),
        [Security] = new Guid("0000000b-0000-0000-0001-000000000000"),
        [Office] = new Guid("0000000c-0000-0000-0001-000000000000"),
        [Computers] = new Guid("0000000d-0000-0000-0001-000000000000"),
        [Networking] = new Guid("0000000e-0000-0000-0001-000000000000"),
        [Displays] = new Guid("0000000f-0000-0000-0001-000000000000"),
        [Storage] = new Guid("00000010-0000-0000-0001-000000000000"),
    };
}
