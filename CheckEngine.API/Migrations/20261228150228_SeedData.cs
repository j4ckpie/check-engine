using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CheckEngine.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "FirstName", "LastName", "Phone" },
                values: new object[,]
                {
                    { 1, "osmund_winiarski@example.com", "Osmund", "Winiarski", "539-398-563" },
                    { 2, "stella.kwiecien@example.com", "Stella", "Kwiecień", "576-500-175" },
                    { 3, "kornelia.golab@example.com", "Kornelia", "Gołąb", "582-387-459" },
                    { 4, "gonsalwy78@example.com", "Gonsalwy", "Kałuża", "566-851-955" },
                    { 5, "eugenia12@example.com", "Eugenia", "Kaczmarczyk", "578-482-831" },
                    { 6, "baldwin.markiewicz@example.com", "Baldwin", "Markiewicz", "517-593-095" },
                    { 7, "patryk.kulinski@example.com", "Patryk", "Kuliński", "522-466-100" },
                    { 8, "korneliusz.twardowski@example.com", "Korneliusz", "Twardowski", "506-678-005" },
                    { 9, "platon_koza@example.com", "Platon", "Koza", "535-118-185" },
                    { 10, "andzelika_bielak@example.com", "Andżelika", "Bielak", "537-510-990" },
                    { 11, "maja.rudzinska26@example.com", "Maja", "Rudzińska", "532-641-889" },
                    { 12, "agaton.sliwa@example.com", "Agaton", "Śliwa", "582-325-300" },
                    { 13, "eliasz_kubica@example.com", "Eliasz", "Kubica", "584-533-767" },
                    { 14, "katarzyna.mroczkowska@example.com", "Katarzyna", "Mroczkowska", "533-606-234" },
                    { 15, "feliks.rybicki@example.com", "Feliks", "Rybicki", "558-027-678" },
                    { 16, "leon_koziol@example.com", "Leon", "Kozioł", "535-426-251" },
                    { 17, "marianna86@example.com", "Marianna", "Grzesik", "579-330-786" },
                    { 18, "ludwika21@example.com", "Ludwika", "Michałek", "573-979-713" },
                    { 19, "larysa_biedrzynska51@example.com", "Larysa", "Biedrzyńska", "580-826-017" },
                    { 20, "leila_jezierska23@example.com", "Leila", "Jezierska", "547-716-147" },
                    { 21, "lucjan.stolarski@example.com", "Lucjan", "Stolarski", "518-642-513" },
                    { 22, "marta_misiak@example.com", "Marta", "Misiak", "502-705-881" },
                    { 23, "ksenia_kot94@example.com", "Ksenia", "Kot", "523-032-946" },
                    { 24, "leon_borkowski@example.com", "Leon", "Borkowski", "546-959-878" },
                    { 25, "renata27@example.com", "Renata", "Ratajczak", "563-631-358" },
                    { 26, "luiza.lesniewska@example.com", "Luiza", "Leśniewska", "580-652-612" },
                    { 27, "bruno64@example.com", "Bruno", "Janiszewski", "595-462-467" },
                    { 28, "alicja.pajak74@example.com", "Alicja", "Pająk", "582-743-572" },
                    { 29, "penelopa.jagiello@example.com", "Penelopa", "Jagiełło", "526-946-262" },
                    { 30, "brygida_wawrzyniak98@example.com", "Brygida", "Wawrzyniak", "585-760-324" },
                    { 31, "eliza_rosinska@example.com", "Eliza", "Rosińska", "589-284-485" },
                    { 32, "amabela_panek@example.com", "Amabela", "Panek", "535-394-471" },
                    { 33, "rebeka70@example.com", "Rebeka", "Świerczyńska", "557-154-256" },
                    { 34, "kira.kot71@example.com", "Kira", "Kot", "543-808-346" },
                    { 35, "lilla30@example.com", "Lilla", "Słowińska", "555-226-139" },
                    { 36, "janina.jurkowska7@example.com", "Janina", "Jurkowska", "521-141-467" },
                    { 37, "walter_rzepka72@example.com", "Walter", "Rzepka", "532-120-503" },
                    { 38, "ignacy.kula@example.com", "Ignacy", "Kula", "555-432-017" },
                    { 39, "wawrzyniec.frankowski@example.com", "Wawrzyniec", "Frankowski", "575-008-147" },
                    { 40, "malgorzata71@example.com", "Małgorzata", "Grzesiak", "572-779-524" },
                    { 41, "teodora.bieniek23@example.com", "Teodora", "Bieniek", "525-204-071" },
                    { 42, "abraham68@example.com", "Abraham", "Zając", "528-725-917" },
                    { 43, "adam80@example.com", "Adam", "Jaros", "537-099-905" },
                    { 44, "laurenty_turek74@example.com", "Laurenty", "Turek", "543-457-469" },
                    { 45, "irma.lesniak25@example.com", "Irma", "Leśniak", "516-773-082" },
                    { 46, "zaneta.godlewska46@example.com", "Żaneta", "Godlewska", "580-149-459" },
                    { 47, "beatrycze.aleksandrowicz33@example.com", "Beatrycze", "Aleksandrowicz", "570-056-924" },
                    { 48, "lilianna_rakowska@example.com", "Lilianna", "Rakowska", "574-672-285" },
                    { 49, "lucja27@example.com", "Lucja", "Kania", "583-253-421" },
                    { 50, "eliza.gawron@example.com", "Eliza", "Gawron", "514-247-188" }
                });

            migrationBuilder.InsertData(
                table: "RepairTasks",
                columns: new[] { "Id", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Wymiana klocków hamulcowych", 200m },
                    { 2, "Wymiana tarcz hamulcowych", 350m },
                    { 3, "Wymiana płynu hamulcowego", 120m },
                    { 4, "Wymiana kompletu opon", 160m },
                    { 5, "Wymiana płynu do spryskiwaczy", 40m },
                    { 6, "Ustawienie geometrii kół", 180m },
                    { 7, "Wymiana amortyzatorów przednich", 600m },
                    { 8, "Napełnienie klimatyzacji", 250m },
                    { 9, "Wymiana filtra kabinowego", 90m },
                    { 10, "Wymiana akumulatora 12 V", 100m },
                    { 11, "Diagnostyka komputerowa", 150m },
                    { 12, "Wymiana wycieraczek", 60m },
                    { 13, "Wymiana oleju silnikowego z filtrem", 250m },
                    { 14, "Wymiana filtra powietrza", 80m },
                    { 15, "Wymiana uszczelki miski olejowej", 400m },
                    { 16, "Wymiana płynu chłodniczego", 180m },
                    { 17, "Wymiana termostatu", 320m },
                    { 18, "Naprawa układu wydechowego", 450m }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Brand", "CustomerId", "Model", "RegistrationNumber", "Vin" },
                values: new object[,]
                {
                    { 1, "Mercedes-Benz", 39, "AMG E63 S", "GD65001", "WBYCYTINBFWY51806" },
                    { 2, "Toyota", 28, "GR Supra", "KR23668", "J4N7VAEWRHNX57620" },
                    { 3, "BMW", 7, "320d", "PO13105", "XII6SPBRVFXA82498" },
                    { 4, "Mazda", 4, "CX-5", "GD61005", "KXC0XIH8EGH850099" },
                    { 5, "BMW", 43, "330i", "PO51181", "V2MNQW01JKIF45898" },
                    { 6, "Volkswagen", 23, "Golf R", "GD87326", "HZL1CQL62YY166671" },
                    { 7, "BMW", 22, "530d", "PO00531", "VWYS190ZW8K862104" },
                    { 8, "Hyundai", 29, "i30 N", "GD06234", "GLDDROQFRNPD41354" },
                    { 9, "BMW", 14, "530d", "PO35426", "6QJT1ASORUL039026" },
                    { 10, "Volkswagen", 48, "Golf R", "PO88573", "4LTU8SZEC1SV70956" },
                    { 11, "Mazda", 40, "CX-5", "KR17985", "ZS4D07S1T1WA68089" },
                    { 12, "Audi", 10, "R8", "KR86425", "FSQ5N4FRVKGB82429" },
                    { 13, "Audi", 18, "A6 45 TFSI", "GD93230", "J0UK17Q2KWW549604" },
                    { 14, "Audi", 36, "RS6", "SK78569", "XHMYUXB2HMYL96471" },
                    { 15, "Lexus", 21, "LC 500", "GD52612", "AND6DJTA9TMU15289" },
                    { 16, "BMW", 26, "M2", "GD82743", "3AWJHO7HMREN63331" },
                    { 17, "Honda", 30, "Civic Type R", "KR34688", "7SGQW98NZFQA71487" },
                    { 18, "Subaru", 49, "WRX STI", "SK44854", "N2B7GZPZTPWW30419" },
                    { 19, "Ford", 27, "Mustang GT", "GD71542", "MCICWFFR5LOW98815" },
                    { 20, "Lexus", 15, "LC 500", "KR78855", "5PSDGCV1TBLM96185" },
                    { 21, "BMW", 28, "X5 30d", "PO67940", "N4BZ8ARB95DF24521" },
                    { 22, "Mazda", 7, "MX-5", "GD54320", "CA3A1J0BPVS850546" },
                    { 23, "Mazda", 37, "MX-5", "PO82727", "K6B6SJ23V3MQ54491" },
                    { 24, "Tesla", 48, "Model 3", "SK17020", "K9E7PY2AK8AF10150" },
                    { 25, "Audi", 1, "RS3", "KR99905", "TR8IY6Q7O0HE76845" },
                    { 26, "Subaru", 16, "WRX STI", "GD41677", "BVGBHKQFMZTS77197" },
                    { 27, "BMW", 1, "M4", "GD97146", "V8Q09R7W35KX49056" },
                    { 28, "Subaru", 26, "WRX STI", "PO67228", "20JMZ9FQABVP76880" },
                    { 29, "Volkswagen", 40, "Golf R", "SK21424", "ITBUB8KEHADA34715" },
                    { 30, "BMW", 42, "320d", "GD12760", "STL8O391W8VH32158" },
                    { 31, "Audi", 16, "A6 45 TFSI", "GD07661", "S1NEGLFJVYHP44863" },
                    { 32, "Audi", 43, "A6 45 TFSI", "KR79824", "L2BT190ZNKMY82276" },
                    { 33, "Volkswagen", 22, "Golf GTI", "KR93543", "19IRUT6H42WJ10745" },
                    { 34, "Volkswagen", 42, "Passat", "GD88014", "7EURLP8RSERG84366" },
                    { 35, "Porsche", 48, "911 Carrera", "SK86021", "IILFSSSM8SDE96735" },
                    { 36, "Lexus", 22, "IS 300h", "GD82379", "CN726O6IK9XL15006" },
                    { 37, "BMW", 32, "320d", "KR83361", "JMI1VQX40WIV80429" },
                    { 38, "BMW", 13, "M340i", "SK06039", "OI9TW4ZGNHEI61050" },
                    { 39, "Mercedes-Benz", 48, "AMG E63 S", "SK12296", "JDJQ9J0UZ6UT12925" },
                    { 40, "Lexus", 49, "LC 500", "KR17065", "CE5D7DTQCAED75532" },
                    { 41, "Toyota", 11, "GR Yaris", "KR94301", "OBDPJXXESDIA73550" },
                    { 42, "BMW", 44, "M340i", "GD17664", "NVMFAPYK5BAY16120" },
                    { 43, "Audi", 49, "A4 40 TDI", "KR47222", "KXU20Z6AQKLR55063" },
                    { 44, "Ford", 40, "Mustang GT", "KR97327", "M1BCMHVNODSC80926" },
                    { 45, "Audi", 16, "RS6", "SK85734", "FQL7KNOZEGFW53153" },
                    { 46, "Toyota", 10, "Corolla", "KR37108", "17PFPXGYWYM661915" },
                    { 47, "Lexus", 11, "RC F", "PO58787", "AXIFB52ALWGH66445" },
                    { 48, "BMW", 20, "M3", "SK21947", "HIQQWQKRLBQ498307" },
                    { 49, "Lexus", 25, "LC 500", "SK47744", "B18OYTRUD7DZ65942" },
                    { 50, "Volkswagen", 41, "Golf GTI", "KR44099", "ZLLDNM9PRGYT42503" },
                    { 51, "Opel", 25, "Astra", "PO46331", "83I5CYUEAZJW24347" },
                    { 52, "BMW", 22, "320d", "SK40226", "MR769MYANGNO63558" },
                    { 53, "Audi", 44, "R8", "GD33903", "GGKW7UZUQNTB79313" },
                    { 54, "BMW", 50, "M340i", "KR36207", "MJT8KKZK20N286357" },
                    { 55, "Mercedes-Benz", 1, "E220d", "SK97662", "XSSCT55Q96IJ28407" },
                    { 56, "Audi", 41, "RS6", "GD70874", "NM89XG0PP1PW67903" },
                    { 57, "Nissan", 7, "GT-R", "PO15096", "TT6INBEVLFMY25820" },
                    { 58, "BMW", 31, "M4", "SK80721", "K5QNK35PSWW651403" },
                    { 59, "Nissan", 12, "GT-R", "PO64802", "3M4XGGKHSUTO78707" },
                    { 60, "BMW", 30, "540i", "PO56706", "TILRPFDIDMNI31970" },
                    { 61, "BMW", 11, "X5 30d", "PO05170", "Z23IPK4LU7YD66585" },
                    { 62, "Tesla", 13, "Model 3", "SK45208", "F785IS5U5ZON96652" },
                    { 63, "Skoda", 49, "Octavia", "GD88317", "IFK5M5F3KCQE31645" },
                    { 64, "Honda", 37, "Civic Type R", "SK76096", "P7DQNHM0VQEY17416" },
                    { 65, "Mazda", 40, "CX-5", "SK21496", "KNX8Q8LNWUBA21230" },
                    { 66, "BMW", 2, "M5", "KR54492", "PLGG5O27C9D812721" },
                    { 67, "Mercedes-Benz", 27, "AMG C63", "SK04855", "ZW3NY3KHKYYX68642" },
                    { 68, "Mercedes-Benz", 26, "C220d", "GD73725", "JKX13ONQX0LR75758" },
                    { 69, "Mazda", 45, "MX-5", "PO31684", "SB6BD9IZODRH91947" },
                    { 70, "Mazda", 8, "CX-5", "SK27774", "MYI5X5B40DZ075164" },
                    { 71, "Mazda", 10, "CX-5", "KR36141", "9MRATAE66CEM98248" },
                    { 72, "Ford", 47, "Mustang GT", "PO37818", "N0OG6O2EV5AQ99705" },
                    { 73, "Dacia", 17, "Duster", "GD60866", "U0TEQMV3L9HY90633" },
                    { 74, "Honda", 10, "Civic Type R", "SK98040", "B65VZR1WACH991200" },
                    { 75, "Audi", 42, "R8", "GD86578", "AWQS3RPO1GFL25411" },
                    { 76, "BMW", 17, "530d", "KR34080", "AWZOZRM7R6O452854" },
                    { 77, "BMW", 5, "530d", "SK97119", "9W1OQA56JOFD18611" },
                    { 78, "Mercedes-Benz", 24, "E220d", "KR09024", "99NHPIJ8FVVH99280" },
                    { 79, "BMW", 31, "M3", "SK63107", "8IDRD1BPYRA877729" },
                    { 80, "Dacia", 12, "Duster", "KR72734", "3TDV3YZS4UNM48545" },
                    { 81, "Volkswagen", 17, "Golf R", "KR70820", "H3T882EJS8SU17574" },
                    { 82, "Opel", 29, "Astra", "GD75688", "TXHMBYU4HPHE46439" },
                    { 83, "BMW", 28, "X5 30d", "GD13690", "BMTRCV29T1KV67099" },
                    { 84, "Mercedes-Benz", 39, "C220d", "GD36890", "BIEGOJZH9EER70794" },
                    { 85, "Ford", 4, "Mustang GT", "KR14363", "NOWIRXJ60YU081896" },
                    { 86, "Subaru", 23, "WRX STI", "GD85995", "JM74Y5UORXAS63108" },
                    { 87, "Audi", 35, "RS6", "KR06387", "9GEQVI78JBTP14531" },
                    { 88, "Volkswagen", 33, "Golf GTI", "PO18306", "80R87CAXDRTM55955" },
                    { 89, "Mercedes-Benz", 46, "C220d", "KR46461", "8MA2JJRTK3VR78961" },
                    { 90, "Audi", 27, "A4 40 TDI", "KR34167", "5KZ3JTWUZQD117553" },
                    { 91, "BMW", 44, "M340i", "KR03907", "TNXUQ9P7WEMQ20905" },
                    { 92, "Tesla", 10, "Model 3", "PO90275", "KDOQO015BZJD29091" },
                    { 93, "Toyota", 33, "Corolla", "PO22002", "3BNAYXC56OBN20712" },
                    { 94, "BMW", 37, "M4", "PO00470", "LE4CWQ59Q7EO40969" },
                    { 95, "Tesla", 9, "Model 3", "GD85901", "4BAQ32LS5QHJ62317" },
                    { 96, "Opel", 28, "Astra", "PO08686", "FGWZRS88MCEX16290" },
                    { 97, "Mercedes-Benz", 19, "E220d", "GD84732", "KGV5RY5HJNWJ16939" },
                    { 98, "Volkswagen", 5, "Passat", "SK90808", "JE5LI2TQA8OM50223" },
                    { 99, "Honda", 18, "Civic Type R", "KR07529", "3OADZR7EVHJ692172" },
                    { 100, "Mazda", 30, "CX-5", "PO78253", "8FCXMTVEXBLA80766" }
                });

            migrationBuilder.InsertData(
                table: "RepairOrders",
                columns: new[] { "Id", "ClosedDate", "Description", "ReceivedDate", "Status", "VehicleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stuki w przednim zawieszeniu", new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 2, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Głośna praca wydechu", new DateTime(2026, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 3, new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smugi na przedniej szybie", new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 3 },
                    { 4, new DateTime(2025, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Silnik się przegrzewa", new DateTime(2025, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4 },
                    { 5, new DateTime(2026, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2026, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5 },
                    { 6, new DateTime(2026, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wydłużona droga hamowania", new DateTime(2026, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6 },
                    { 7, new DateTime(2025, 2, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2025, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 7 },
                    { 8, new DateTime(2026, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wydłużona droga hamowania", new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 8 },
                    { 9, new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Silnik się przegrzewa", new DateTime(2026, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 9 },
                    { 10, new DateTime(2025, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Silnik się przegrzewa", new DateTime(2025, 7, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 10 },
                    { 11, new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Problemy z uruchomieniem auta", new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 11 },
                    { 12, new DateTime(2026, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Auto ściąga na prawą stronę", new DateTime(2026, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 12 },
                    { 13, new DateTime(2025, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przegląd okresowy", new DateTime(2025, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 13 },
                    { 14, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 14 },
                    { 15, new DateTime(2025, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Problemy z uruchomieniem auta", new DateTime(2025, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 15 },
                    { 16, new DateTime(2025, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2025, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 16 },
                    { 17, new DateTime(2026, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2026, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 17 },
                    { 18, new DateTime(2026, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Silnik się przegrzewa", new DateTime(2026, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 18 },
                    { 19, new DateTime(2025, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 19 },
                    { 20, new DateTime(2025, 5, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wydłużona droga hamowania", new DateTime(2025, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 20 },
                    { 21, new DateTime(2025, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wydłużona droga hamowania", new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 21 },
                    { 22, new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Silnik się przegrzewa", new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 22 },
                    { 23, new DateTime(2025, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Głośna praca wydechu", new DateTime(2025, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 23 },
                    { 24, new DateTime(2025, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przygotowanie auta do zimy", new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 24 },
                    { 25, new DateTime(2025, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stuki w przednim zawieszeniu", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 25 },
                    { 26, new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smugi na przedniej szybie", new DateTime(2025, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 26 },
                    { 27, new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2026, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 27 },
                    { 28, new DateTime(2025, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wydłużona droga hamowania", new DateTime(2025, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 28 },
                    { 29, new DateTime(2025, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2025, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 29 },
                    { 30, new DateTime(2026, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przegląd okresowy", new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 30 },
                    { 31, new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 31 },
                    { 32, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stuki w przednim zawieszeniu", new DateTime(2026, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 32 },
                    { 33, new DateTime(2025, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2025, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 33 },
                    { 34, new DateTime(2026, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przygotowanie auta do zimy", new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 34 },
                    { 35, new DateTime(2026, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spadek mocy silnika", new DateTime(2026, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 35 },
                    { 36, new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Głośna praca wydechu", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 36 },
                    { 37, new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 37 },
                    { 38, new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przygotowanie auta do zimy", new DateTime(2026, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 38 },
                    { 39, new DateTime(2025, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Głośna praca wydechu", new DateTime(2025, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 39 },
                    { 40, new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przegląd okresowy", new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 40 },
                    { 41, new DateTime(2026, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2026, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 41 },
                    { 42, new DateTime(2025, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nieprzyjemny zapach z nawiewów", new DateTime(2025, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 42 },
                    { 43, new DateTime(2025, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Silnik się przegrzewa", new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 43 },
                    { 44, new DateTime(2026, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 44 },
                    { 45, new DateTime(2025, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Głośna praca wydechu", new DateTime(2025, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 45 },
                    { 46, new DateTime(2026, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2026, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 46 },
                    { 47, new DateTime(2025, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2025, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 47 },
                    { 48, new DateTime(2025, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2025, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 48 },
                    { 49, new DateTime(2025, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nieprzyjemny zapach z nawiewów", new DateTime(2025, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 49 },
                    { 50, new DateTime(2026, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2026, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 50 },
                    { 51, new DateTime(2025, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 51 },
                    { 52, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nieprzyjemny zapach z nawiewów", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 52 },
                    { 53, new DateTime(2026, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2026, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 53 },
                    { 54, new DateTime(2025, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smugi na przedniej szybie", new DateTime(2025, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 54 },
                    { 55, new DateTime(2025, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Auto ściąga na prawą stronę", new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 55 },
                    { 56, new DateTime(2025, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2025, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 56 },
                    { 57, new DateTime(2025, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przegląd okresowy", new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 57 },
                    { 58, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 58 },
                    { 59, new DateTime(2025, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przegląd okresowy", new DateTime(2025, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 59 },
                    { 60, new DateTime(2026, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nieprzyjemny zapach z nawiewów", new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 60 },
                    { 61, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nieprzyjemny zapach z nawiewów", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 61 },
                    { 62, new DateTime(2025, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stuki w przednim zawieszeniu", new DateTime(2025, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 62 },
                    { 63, new DateTime(2025, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stuki w przednim zawieszeniu", new DateTime(2025, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 63 },
                    { 64, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 64 },
                    { 65, new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Auto ściąga na prawą stronę", new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 65 },
                    { 66, new DateTime(2026, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2026, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 66 },
                    { 67, new DateTime(2025, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przegląd okresowy", new DateTime(2025, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 67 },
                    { 68, new DateTime(2026, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stuki w przednim zawieszeniu", new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 68 },
                    { 69, new DateTime(2026, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 69 },
                    { 70, new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Głośna praca wydechu", new DateTime(2026, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 70 },
                    { 71, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 71 },
                    { 72, new DateTime(2025, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2025, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 72 },
                    { 73, new DateTime(2025, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2025, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 73 },
                    { 74, new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spadek mocy silnika", new DateTime(2026, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 74 },
                    { 75, new DateTime(2025, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 75 },
                    { 76, new DateTime(2025, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Głośna praca wydechu", new DateTime(2025, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 76 },
                    { 77, new DateTime(2026, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2026, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 77 },
                    { 78, new DateTime(2025, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2025, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 78 },
                    { 79, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smugi na przedniej szybie", new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 79 },
                    { 80, new DateTime(2025, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wyciek oleju pod silnikiem", new DateTime(2025, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 80 },
                    { 81, new DateTime(2026, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Auto ściąga na prawą stronę", new DateTime(2026, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 81 },
                    { 82, new DateTime(2025, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wydłużona droga hamowania", new DateTime(2025, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 82 },
                    { 83, new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Problemy z uruchomieniem auta", new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 83 },
                    { 84, new DateTime(2025, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przygotowanie auta do zimy", new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 84 },
                    { 85, new DateTime(2025, 8, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2025, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 85 },
                    { 86, new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Piski podczas hamowania", new DateTime(2026, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 86 },
                    { 87, new DateTime(2025, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wydłużona droga hamowania", new DateTime(2025, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 87 },
                    { 88, new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spadek mocy silnika", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 88 },
                    { 89, new DateTime(2025, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2025, 4, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 89 },
                    { 90, new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Auto ściąga na prawą stronę", new DateTime(2026, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 90 },
                    { 91, new DateTime(2025, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2025, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 91 },
                    { 92, new DateTime(2025, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stuki w przednim zawieszeniu", new DateTime(2025, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 92 },
                    { 93, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spadek mocy silnika", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 93 },
                    { 94, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wydłużona droga hamowania", new DateTime(2026, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 94 },
                    { 95, new DateTime(2025, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smugi na przedniej szybie", new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 95 },
                    { 96, new DateTime(2026, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Silnik się przegrzewa", new DateTime(2026, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 96 },
                    { 97, new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Świeci się kontrolka ostrzegawcza", new DateTime(2026, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 97 },
                    { 98, new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Przegląd okresowy", new DateTime(2026, 2, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 98 },
                    { 99, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smugi na przedniej szybie", new DateTime(2026, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 99 },
                    { 100, new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klimatyzacja słabo chłodzi", new DateTime(2025, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 100 },
                    { 101, null, "Spadek mocy silnika", new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 102, null, "Stuki w przednim zawieszeniu", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2 },
                    { 103, null, "Problemy z uruchomieniem auta", new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3 },
                    { 104, null, "Piski podczas hamowania", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4 },
                    { 105, null, "Świeci się kontrolka ostrzegawcza", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5 },
                    { 106, null, "Smugi na przedniej szybie", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6 },
                    { 107, null, "Auto ściąga na prawą stronę", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 7 },
                    { 108, null, "Piski podczas hamowania", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 8 },
                    { 109, null, "Stuki w przednim zawieszeniu", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 9 },
                    { 110, null, "Świeci się kontrolka ostrzegawcza", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 10 },
                    { 111, null, "Przegląd okresowy", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 11 },
                    { 112, null, "Problemy z uruchomieniem auta", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 12 },
                    { 113, null, "Wyciek oleju pod silnikiem", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 13 },
                    { 114, null, "Smugi na przedniej szybie", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 14 },
                    { 115, null, "Smugi na przedniej szybie", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 15 },
                    { 116, null, "Auto ściąga na prawą stronę", new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 16 },
                    { 117, null, "Problemy z uruchomieniem auta", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 17 },
                    { 118, null, "Problemy z uruchomieniem auta", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 18 },
                    { 119, null, "Auto ściąga na prawą stronę", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 19 },
                    { 120, null, "Nieprzyjemny zapach z nawiewów", new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 20 },
                    { 121, null, "Silnik się przegrzewa", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 21 },
                    { 122, null, "Auto ściąga na prawą stronę", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 22 },
                    { 123, null, "Głośna praca wydechu", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 23 },
                    { 124, null, "Nieprzyjemny zapach z nawiewów", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 24 },
                    { 125, null, "Przegląd okresowy", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 25 },
                    { 126, null, "Klimatyzacja słabo chłodzi", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 26 },
                    { 127, null, "Smugi na przedniej szybie", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 27 },
                    { 128, null, "Spadek mocy silnika", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 28 },
                    { 129, null, "Wyciek oleju pod silnikiem", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 29 },
                    { 130, null, "Piski podczas hamowania", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 30 }
                });

            migrationBuilder.InsertData(
                table: "VehicleDetails",
                columns: new[] { "VehicleId", "FuelType", "Mileage", "Power", "ProductionYear" },
                values: new object[,]
                {
                    { 1, 1, 50894, 612, 2024 },
                    { 2, 1, 41708, 340, 2024 },
                    { 3, 2, 44035, 190, 2024 },
                    { 4, 1, 97919, 165, 2023 },
                    { 5, 1, 79055, 245, 2022 },
                    { 6, 1, 52998, 320, 2024 },
                    { 7, 2, 113936, 286, 2022 },
                    { 8, 1, 90955, 280, 2023 },
                    { 9, 2, 72328, 286, 2021 },
                    { 10, 1, 14434, 320, 2021 },
                    { 11, 1, 94603, 165, 2023 },
                    { 12, 1, 67570, 570, 2021 },
                    { 13, 1, 78484, 245, 2021 },
                    { 14, 1, 106659, 600, 2022 },
                    { 15, 1, 50270, 464, 2024 },
                    { 16, 1, 91533, 460, 2022 },
                    { 17, 1, 64587, 329, 2024 },
                    { 18, 1, 65849, 300, 2021 },
                    { 19, 1, 29545, 450, 2022 },
                    { 20, 1, 81820, 464, 2023 },
                    { 21, 2, 101822, 286, 2023 },
                    { 22, 1, 22018, 184, 2024 },
                    { 23, 1, 64374, 184, 2023 },
                    { 24, 5, 24583, 283, 2024 },
                    { 25, 1, 85599, 400, 2022 },
                    { 26, 1, 94173, 300, 2024 },
                    { 27, 1, 55441, 510, 2024 },
                    { 28, 1, 37006, 300, 2024 },
                    { 29, 1, 45459, 320, 2021 },
                    { 30, 2, 40390, 190, 2021 },
                    { 31, 1, 12451, 245, 2023 },
                    { 32, 1, 19614, 245, 2023 },
                    { 33, 1, 69412, 245, 2024 },
                    { 34, 2, 45341, 150, 2021 },
                    { 35, 1, 112571, 385, 2023 },
                    { 36, 4, 59707, 223, 2021 },
                    { 37, 2, 51750, 190, 2022 },
                    { 38, 1, 37601, 374, 2021 },
                    { 39, 1, 56239, 612, 2023 },
                    { 40, 1, 75052, 464, 2021 },
                    { 41, 1, 10040, 261, 2021 },
                    { 42, 1, 72043, 374, 2021 },
                    { 43, 2, 18734, 204, 2024 },
                    { 44, 1, 11753, 450, 2023 },
                    { 45, 1, 79448, 600, 2023 },
                    { 46, 4, 107380, 140, 2021 },
                    { 47, 1, 9922, 464, 2023 },
                    { 48, 1, 69591, 480, 2022 },
                    { 49, 1, 53704, 464, 2022 },
                    { 50, 1, 46138, 245, 2023 },
                    { 51, 1, 22670, 130, 2021 },
                    { 52, 2, 103156, 190, 2021 },
                    { 53, 1, 101900, 570, 2023 },
                    { 54, 1, 59805, 374, 2024 },
                    { 55, 2, 74401, 194, 2021 },
                    { 56, 1, 46399, 600, 2023 },
                    { 57, 1, 72231, 570, 2021 },
                    { 58, 1, 14370, 510, 2024 },
                    { 59, 1, 113235, 570, 2021 },
                    { 60, 1, 77413, 333, 2023 },
                    { 61, 2, 104051, 286, 2023 },
                    { 62, 5, 48033, 283, 2021 },
                    { 63, 2, 75736, 150, 2022 },
                    { 64, 1, 27093, 329, 2024 },
                    { 65, 1, 107802, 165, 2024 },
                    { 66, 1, 97582, 600, 2021 },
                    { 67, 1, 35881, 476, 2021 },
                    { 68, 2, 117803, 200, 2024 },
                    { 69, 1, 32776, 184, 2022 },
                    { 70, 1, 31764, 165, 2023 },
                    { 71, 1, 50172, 165, 2021 },
                    { 72, 1, 8183, 450, 2023 },
                    { 73, 3, 46812, 100, 2021 },
                    { 74, 1, 55032, 329, 2024 },
                    { 75, 1, 58037, 570, 2023 },
                    { 76, 2, 48310, 286, 2022 },
                    { 77, 2, 93457, 286, 2023 },
                    { 78, 2, 89520, 194, 2022 },
                    { 79, 1, 94070, 480, 2023 },
                    { 80, 3, 71747, 100, 2022 },
                    { 81, 1, 45063, 320, 2023 },
                    { 82, 1, 15248, 130, 2023 },
                    { 83, 2, 33140, 286, 2022 },
                    { 84, 2, 57558, 200, 2023 },
                    { 85, 1, 27115, 450, 2021 },
                    { 86, 1, 88743, 300, 2023 },
                    { 87, 1, 99187, 600, 2021 },
                    { 88, 1, 39262, 245, 2024 },
                    { 89, 2, 84574, 200, 2024 },
                    { 90, 2, 102548, 204, 2022 },
                    { 91, 1, 7412, 374, 2022 },
                    { 92, 5, 51304, 283, 2022 },
                    { 93, 4, 72747, 140, 2022 },
                    { 94, 1, 36911, 510, 2023 },
                    { 95, 5, 36962, 283, 2023 },
                    { 96, 1, 18869, 130, 2023 },
                    { 97, 2, 97813, 194, 2024 },
                    { 98, 2, 31514, 150, 2024 },
                    { 99, 1, 118457, 329, 2022 },
                    { 100, 1, 45586, 165, 2021 }
                });

            migrationBuilder.InsertData(
                table: "RepairOrderRepairTask",
                columns: new[] { "RepairOrderId", "RepairTaskId" },
                values: new object[,]
                {
                    { 1, 6 },
                    { 1, 7 },
                    { 2, 18 },
                    { 3, 12 },
                    { 4, 16 },
                    { 4, 17 },
                    { 5, 13 },
                    { 5, 15 },
                    { 6, 1 },
                    { 6, 3 },
                    { 7, 13 },
                    { 7, 15 },
                    { 8, 1 },
                    { 8, 3 },
                    { 9, 16 },
                    { 9, 17 },
                    { 10, 16 },
                    { 10, 17 },
                    { 11, 10 },
                    { 11, 11 },
                    { 12, 6 },
                    { 13, 9 },
                    { 13, 13 },
                    { 13, 14 },
                    { 14, 11 },
                    { 15, 10 },
                    { 15, 11 },
                    { 16, 13 },
                    { 16, 15 },
                    { 17, 13 },
                    { 17, 15 },
                    { 18, 16 },
                    { 18, 17 },
                    { 19, 8 },
                    { 19, 9 },
                    { 20, 1 },
                    { 20, 3 },
                    { 21, 1 },
                    { 21, 3 },
                    { 22, 16 },
                    { 22, 17 },
                    { 23, 18 },
                    { 24, 4 },
                    { 24, 5 },
                    { 25, 6 },
                    { 25, 7 },
                    { 26, 12 },
                    { 27, 1 },
                    { 27, 2 },
                    { 28, 1 },
                    { 28, 3 },
                    { 29, 1 },
                    { 29, 2 },
                    { 30, 9 },
                    { 30, 13 },
                    { 30, 14 },
                    { 31, 1 },
                    { 31, 2 },
                    { 32, 6 },
                    { 32, 7 },
                    { 33, 8 },
                    { 33, 9 },
                    { 34, 4 },
                    { 34, 5 },
                    { 35, 11 },
                    { 35, 14 },
                    { 36, 18 },
                    { 37, 8 },
                    { 37, 9 },
                    { 38, 4 },
                    { 38, 5 },
                    { 39, 18 },
                    { 40, 9 },
                    { 40, 13 },
                    { 40, 14 },
                    { 41, 8 },
                    { 41, 9 },
                    { 42, 9 },
                    { 43, 16 },
                    { 43, 17 },
                    { 44, 1 },
                    { 44, 2 },
                    { 45, 18 },
                    { 46, 8 },
                    { 46, 9 },
                    { 47, 8 },
                    { 47, 9 },
                    { 48, 11 },
                    { 49, 9 },
                    { 50, 11 },
                    { 51, 13 },
                    { 51, 15 },
                    { 52, 9 },
                    { 53, 11 },
                    { 54, 12 },
                    { 55, 6 },
                    { 56, 11 },
                    { 57, 9 },
                    { 57, 13 },
                    { 57, 14 },
                    { 58, 1 },
                    { 58, 2 },
                    { 59, 9 },
                    { 59, 13 },
                    { 59, 14 },
                    { 60, 9 },
                    { 61, 9 },
                    { 62, 6 },
                    { 62, 7 },
                    { 63, 6 },
                    { 63, 7 },
                    { 64, 11 },
                    { 65, 6 },
                    { 66, 8 },
                    { 66, 9 },
                    { 67, 9 },
                    { 67, 13 },
                    { 67, 14 },
                    { 68, 6 },
                    { 68, 7 },
                    { 69, 11 },
                    { 70, 18 },
                    { 71, 13 },
                    { 71, 15 },
                    { 72, 1 },
                    { 72, 2 },
                    { 73, 1 },
                    { 73, 2 },
                    { 74, 11 },
                    { 74, 14 },
                    { 75, 1 },
                    { 75, 2 },
                    { 76, 18 },
                    { 77, 13 },
                    { 77, 15 },
                    { 78, 13 },
                    { 78, 15 },
                    { 79, 12 },
                    { 80, 13 },
                    { 80, 15 },
                    { 81, 6 },
                    { 82, 1 },
                    { 82, 3 },
                    { 83, 10 },
                    { 83, 11 },
                    { 84, 4 },
                    { 84, 5 },
                    { 85, 1 },
                    { 85, 2 },
                    { 86, 1 },
                    { 86, 2 },
                    { 87, 1 },
                    { 87, 3 },
                    { 88, 11 },
                    { 88, 14 },
                    { 89, 11 },
                    { 90, 6 },
                    { 91, 8 },
                    { 91, 9 },
                    { 92, 6 },
                    { 92, 7 },
                    { 93, 11 },
                    { 93, 14 },
                    { 94, 1 },
                    { 94, 3 },
                    { 95, 12 },
                    { 96, 16 },
                    { 96, 17 },
                    { 97, 11 },
                    { 98, 9 },
                    { 98, 13 },
                    { 98, 14 },
                    { 99, 12 },
                    { 100, 8 },
                    { 100, 9 },
                    { 101, 11 },
                    { 101, 14 },
                    { 102, 6 },
                    { 102, 7 },
                    { 103, 10 },
                    { 103, 11 },
                    { 104, 1 },
                    { 104, 2 },
                    { 105, 11 },
                    { 106, 12 },
                    { 107, 6 },
                    { 108, 1 },
                    { 108, 2 },
                    { 109, 6 },
                    { 109, 7 },
                    { 110, 11 },
                    { 111, 9 },
                    { 111, 13 },
                    { 111, 14 },
                    { 112, 10 },
                    { 112, 11 },
                    { 113, 13 },
                    { 113, 15 },
                    { 114, 12 },
                    { 115, 12 },
                    { 116, 6 },
                    { 117, 10 },
                    { 117, 11 },
                    { 118, 10 },
                    { 118, 11 },
                    { 119, 6 },
                    { 120, 9 },
                    { 121, 16 },
                    { 121, 17 },
                    { 122, 6 },
                    { 123, 18 },
                    { 124, 9 },
                    { 125, 9 },
                    { 125, 13 },
                    { 125, 14 },
                    { 126, 8 },
                    { 126, 9 },
                    { 127, 12 },
                    { 128, 11 },
                    { 128, 14 },
                    { 129, 13 },
                    { 129, 15 },
                    { 130, 1 },
                    { 130, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 1, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 2, 18 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 3, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 4, 16 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 4, 17 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 5, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 5, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 6, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 7, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 7, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 8, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 8, 3 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 9, 16 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 9, 17 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 10, 16 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 10, 17 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 11, 10 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 11, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 12, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 13, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 13, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 13, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 14, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 15, 10 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 15, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 16, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 16, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 17, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 17, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 18, 16 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 18, 17 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 19, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 19, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 20, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 20, 3 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 21, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 21, 3 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 22, 16 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 22, 17 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 23, 18 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 24, 4 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 24, 5 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 25, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 25, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 26, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 27, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 27, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 28, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 28, 3 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 29, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 29, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 30, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 30, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 30, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 31, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 31, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 32, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 32, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 33, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 33, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 34, 4 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 34, 5 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 35, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 35, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 36, 18 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 37, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 37, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 38, 4 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 38, 5 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 39, 18 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 40, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 40, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 40, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 41, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 41, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 42, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 43, 16 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 43, 17 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 44, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 44, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 45, 18 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 46, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 46, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 47, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 47, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 48, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 49, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 50, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 51, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 51, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 52, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 53, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 54, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 55, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 56, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 57, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 57, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 57, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 58, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 58, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 59, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 59, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 59, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 60, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 61, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 62, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 62, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 63, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 63, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 64, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 65, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 66, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 66, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 67, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 67, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 67, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 68, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 68, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 69, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 70, 18 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 71, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 71, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 72, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 72, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 73, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 73, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 74, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 74, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 75, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 75, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 76, 18 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 77, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 77, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 78, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 78, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 79, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 80, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 80, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 81, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 82, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 82, 3 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 83, 10 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 83, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 84, 4 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 84, 5 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 85, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 85, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 86, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 86, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 87, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 87, 3 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 88, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 88, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 89, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 90, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 91, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 91, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 92, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 92, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 93, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 93, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 94, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 94, 3 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 95, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 96, 16 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 96, 17 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 97, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 98, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 98, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 98, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 99, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 100, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 100, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 101, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 101, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 102, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 102, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 103, 10 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 103, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 104, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 104, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 105, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 106, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 107, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 108, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 108, 2 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 109, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 109, 7 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 110, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 111, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 111, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 111, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 112, 10 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 112, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 113, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 113, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 114, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 115, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 116, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 117, 10 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 117, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 118, 10 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 118, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 119, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 120, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 121, 16 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 121, 17 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 122, 6 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 123, 18 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 124, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 125, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 125, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 125, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 126, 8 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 126, 9 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 127, 12 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 128, 11 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 128, 14 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 129, 13 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 129, 15 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 130, 1 });

            migrationBuilder.DeleteData(
                table: "RepairOrderRepairTask",
                keyColumns: new[] { "RepairOrderId", "RepairTaskId" },
                keyValues: new object[] { 130, 2 });

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "VehicleDetails",
                keyColumn: "VehicleId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "RepairOrders",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "RepairTasks",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 50);
        }
    }
}
