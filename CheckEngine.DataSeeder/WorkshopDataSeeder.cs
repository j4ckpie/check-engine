using Bogus;
using CheckEngine.Shared.Models;

namespace CheckEngine.DataSeeder;

// Generator danych początkowych. UseSeed i stałe daty sprawiają, że dane są
// zawsze takie same. Inaczej EF Core widziałby zmianę przy każdej migracji.
public static class WorkshopDataSeeder
{
    private const int Seed = 1234;
    private const int CustomerCount = 50;
    private const int VehicleCount = 100;
    private const int OrderCount = 130;

    // Własna lista, bo Bogus losuje markę i model niezależnie od siebie.
    private static readonly (string Brand, string Model, FuelType Fuel, int Power)[] Cars =
    [
        ("BMW", "M2", FuelType.Petrol, 460),
        ("BMW", "M3", FuelType.Petrol, 480),
        ("BMW", "M4", FuelType.Petrol, 510),
        ("BMW", "M5", FuelType.Petrol, 600),
        ("BMW", "M340i", FuelType.Petrol, 374),
        ("BMW", "330i", FuelType.Petrol, 245),
        ("BMW", "320d", FuelType.Diesel, 190),
        ("BMW", "540i", FuelType.Petrol, 333),
        ("BMW", "530d", FuelType.Diesel, 286),
        ("BMW", "X5 30d", FuelType.Diesel, 286),
        ("Audi", "RS3", FuelType.Petrol, 400),
        ("Audi", "RS6", FuelType.Petrol, 600),
        ("Audi", "R8", FuelType.Petrol, 570),
        ("Audi", "A4 40 TDI", FuelType.Diesel, 204),
        ("Audi", "A6 45 TFSI", FuelType.Petrol, 245),
        ("Mercedes-Benz", "AMG C63", FuelType.Petrol, 476),
        ("Mercedes-Benz", "AMG E63 S", FuelType.Petrol, 612),
        ("Mercedes-Benz", "AMG A45 S", FuelType.Petrol, 421),
        ("Mercedes-Benz", "C220d", FuelType.Diesel, 200),
        ("Mercedes-Benz", "E220d", FuelType.Diesel, 194),
        ("Porsche", "911 Carrera", FuelType.Petrol, 385),
        ("Volkswagen", "Golf GTI", FuelType.Petrol, 245),
        ("Volkswagen", "Golf R", FuelType.Petrol, 320),
        ("Volkswagen", "Passat", FuelType.Diesel, 150),
        ("Toyota", "GR Supra", FuelType.Petrol, 340),
        ("Toyota", "GR Yaris", FuelType.Petrol, 261),
        ("Toyota", "Corolla", FuelType.Hybrid, 140),
        ("Lexus", "RC F", FuelType.Petrol, 464),
        ("Lexus", "LC 500", FuelType.Petrol, 464),
        ("Lexus", "IS 300h", FuelType.Hybrid, 223),
        ("Mazda", "MX-5", FuelType.Petrol, 184),
        ("Mazda", "CX-5", FuelType.Petrol, 165),
        ("Honda", "Civic Type R", FuelType.Petrol, 329),
        ("Subaru", "WRX STI", FuelType.Petrol, 300),
        ("Nissan", "GT-R", FuelType.Petrol, 570),
        ("Ford", "Mustang GT", FuelType.Petrol, 450),
        ("Hyundai", "i30 N", FuelType.Petrol, 280),
        ("Skoda", "Octavia", FuelType.Diesel, 150),
        ("Opel", "Astra", FuelType.Petrol, 130),
        ("Dacia", "Duster", FuelType.Lpg, 100),
        ("BMW", "i4", FuelType.Electric, 340),
        ("Tesla", "Model 3", FuelType.Electric, 283)
    ];

    // Opis usterki i Id usług, które ją naprawiają. CombustionOnly oznacza usterkę,
    // której nie ma auto elektryczne, bo nie ma silnika spalinowego.
    private static readonly (string Description, int[] TaskIds, bool CombustionOnly)[] Repairs =
    [
        ("Piski podczas hamowania", [1, 2], false),
        ("Wydłużona droga hamowania", [1, 3], false),
        ("Przygotowanie auta do zimy", [4, 5], false),
        ("Auto ściąga na prawą stronę", [6], false),
        ("Stuki w przednim zawieszeniu", [6, 7], false),
        ("Klimatyzacja słabo chłodzi", [8, 9], false),
        ("Nieprzyjemny zapach z nawiewów", [9], false),
        ("Problemy z uruchomieniem auta", [10, 11], false),
        ("Świeci się kontrolka ostrzegawcza", [11], false),
        ("Smugi na przedniej szybie", [12], false),
        ("Przegląd okresowy", [9, 13, 14], true),
        ("Wyciek oleju pod silnikiem", [13, 15], true),
        ("Spadek mocy silnika", [11, 14], true),
        ("Silnik się przegrzewa", [16, 17], true),
        ("Głośna praca wydechu", [18], true)
    ];

    public static List<Customer> GenerateCustomers()
    {
        return new Faker<Customer>("pl")
            .UseSeed(Seed)
            .RuleFor(c => c.Id, f => f.IndexFaker + 1)
            .RuleFor(c => c.FirstName, f => f.Name.FirstName())
            .RuleFor(c => c.LastName, (f, c) => MatchLastName(c.FirstName, f.Name.LastName()))
            .RuleFor(c => c.Phone, f => f.Phone.PhoneNumber("5##-###-###"))
            .RuleFor(c => c.Email, (f, c) => f.Internet.Email(c.FirstName, c.LastName, "example.com").ToLower())
            .Generate(CustomerCount);
    }

    public static List<Vehicle> GenerateVehicles()
    {
        return new Faker<Vehicle>("pl")
            .UseSeed(Seed)
            .RuleFor(v => v.Id, f => f.IndexFaker + 1)
            .RuleFor(v => v.Model, f => f.PickRandom(Cars).Model)
            .RuleFor(v => v.Brand, (f, v) => Cars.First(c => c.Model == v.Model).Brand)
            .RuleFor(v => v.Vin, f => f.Vehicle.Vin())
            .RuleFor(v => v.RegistrationNumber, f => f.PickRandom("KR", "PO", "GD", "SK") + f.Random.Replace("#####"))
            .RuleFor(v => v.CustomerId, f => f.Random.Int(1, CustomerCount))
            .Generate(VehicleCount);
    }

    public static List<VehicleDetails> GenerateVehicleDetails()
    {
        List<Vehicle> vehicles = GenerateVehicles();

        return new Faker<VehicleDetails>("pl")
            .UseSeed(Seed)
            .RuleFor(d => d.VehicleId, f => f.IndexFaker + 1)
            .RuleFor(d => d.FuelType, (f, d) => FindCar(vehicles, d.VehicleId).Fuel)
            .RuleFor(d => d.Power, (f, d) => FindCar(vehicles, d.VehicleId).Power)
            .RuleFor(d => d.Mileage, f => f.Random.Int(5000, 120000))
            .RuleFor(d => d.ProductionYear, f => f.Random.Int(2021, 2024))
            .Generate(VehicleCount);
    }

    public static List<RepairTask> GetRepairTasks()
    {
        return
        [
            new() { Id = 1, Name = "Wymiana klocków hamulcowych", Price = 200m },
            new() { Id = 2, Name = "Wymiana tarcz hamulcowych", Price = 350m },
            new() { Id = 3, Name = "Wymiana płynu hamulcowego", Price = 120m },
            new() { Id = 4, Name = "Wymiana kompletu opon", Price = 160m },
            new() { Id = 5, Name = "Wymiana płynu do spryskiwaczy", Price = 40m },
            new() { Id = 6, Name = "Ustawienie geometrii kół", Price = 180m },
            new() { Id = 7, Name = "Wymiana amortyzatorów przednich", Price = 600m },
            new() { Id = 8, Name = "Napełnienie klimatyzacji", Price = 250m },
            new() { Id = 9, Name = "Wymiana filtra kabinowego", Price = 90m },
            new() { Id = 10, Name = "Wymiana akumulatora 12 V", Price = 100m },
            new() { Id = 11, Name = "Diagnostyka komputerowa", Price = 150m },
            new() { Id = 12, Name = "Wymiana wycieraczek", Price = 60m },
            new() { Id = 13, Name = "Wymiana oleju silnikowego z filtrem", Price = 250m },
            new() { Id = 14, Name = "Wymiana filtra powietrza", Price = 80m },
            new() { Id = 15, Name = "Wymiana uszczelki miski olejowej", Price = 400m },
            new() { Id = 16, Name = "Wymiana płynu chłodniczego", Price = 180m },
            new() { Id = 17, Name = "Wymiana termostatu", Price = 320m },
            new() { Id = 18, Name = "Naprawa układu wydechowego", Price = 450m }
        ];
    }

    // Zlecenia 1-100 są zamknięte, po jednym na pojazd. Zlecenia 101-130 są otwarte
    // i dotyczą pojazdów 1-30, więc żaden pojazd nie ma dwóch otwartych.
    public static List<RepairOrder> GenerateRepairOrders()
    {
        List<VehicleDetails> details = GenerateVehicleDetails();

        return new Faker<RepairOrder>("pl")
            .UseSeed(Seed)
            .RuleFor(o => o.Id, f => f.IndexFaker + 1)
            .RuleFor(o => o.VehicleId, f => f.IndexFaker % VehicleCount + 1)
            .RuleFor(o => o.Status, (f, o) => o.Id <= VehicleCount ? RepairOrderStatus.Closed : RepairOrderStatus.Open)
            .RuleFor(o => o.ReceivedDate, (f, o) => o.Status == RepairOrderStatus.Closed
                ? f.Date.Between(new DateTime(2025, 1, 1), new DateTime(2026, 11, 15)).Date
                : f.Date.Between(new DateTime(2026, 12, 1), new DateTime(2026, 12, 20)).Date)
            .RuleFor(o => o.ClosedDate, (f, o) => o.Status == RepairOrderStatus.Closed
                ? o.ReceivedDate.AddDays(f.Random.Int(1, 7))
                : null)
            .RuleFor(o => o.Description, (f, o) =>
            {
                bool isElectric = details.First(d => d.VehicleId == o.VehicleId).FuelType == FuelType.Electric;
                return f.PickRandom(Repairs.Where(r => !isElectric || !r.CombustionOnly)).Description;
            })
            .Generate(OrderCount);
    }

    // Wiersze tabeli łączącej (N:M): do każdego zlecenia usługi pasujące do opisu.
    public static List<object> GenerateRepairOrderTasks()
    {
        List<object> links = [];

        foreach (RepairOrder order in GenerateRepairOrders())
        {
            foreach (int taskId in Repairs.First(r => r.Description == order.Description).TaskIds)
            {
                links.Add(new { RepairOrderId = order.Id, RepairTaskId = taskId });
            }
        }

        return links;
    }

    // Bogus daje męskie nazwiska także kobietom, np. "Maja Rudziński".
    private static string MatchLastName(string firstName, string lastName)
    {
        bool isFemale = firstName.EndsWith('a');
        return isFemale && lastName.EndsWith("ki") ? lastName[..^1] + "a" : lastName;
    }

    private static (string Brand, string Model, FuelType Fuel, int Power) FindCar(List<Vehicle> vehicles, int vehicleId)
    {
        Vehicle vehicle = vehicles.First(v => v.Id == vehicleId);
        return Cars.First(c => c.Model == vehicle.Model);
    }
}
