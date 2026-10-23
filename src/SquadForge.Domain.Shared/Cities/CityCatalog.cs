using System.Collections.Generic;
using System.Linq;

namespace SquadForge.Cities;

/// <param name="Code">Licence plate code of the province (1-81).</param>
/// <param name="Latitude">Approximate city centre, for opening maps there.</param>
public sealed record City(int Code, string Name, double Latitude, double Longitude);

/// <summary>
/// The 81 provinces of Türkiye. Teams and players pick one, and the open board matches them by it, so the values
/// are fixed codes rather than free text.
/// </summary>
public static class CityCatalog
{
    public static IReadOnlyList<City> All { get; } =
    [
        new(1, "Adana", 37.00, 35.32),
        new(2, "Adıyaman", 37.76, 38.28),
        new(3, "Afyonkarahisar", 38.76, 30.54),
        new(4, "Ağrı", 39.72, 43.05),
        new(5, "Amasya", 40.65, 35.83),
        new(6, "Ankara", 39.93, 32.86),
        new(7, "Antalya", 36.90, 30.70),
        new(8, "Artvin", 41.18, 41.82),
        new(9, "Aydın", 37.85, 27.85),
        new(10, "Balıkesir", 39.65, 27.88),
        new(11, "Bilecik", 40.14, 29.98),
        new(12, "Bingöl", 38.88, 40.50),
        new(13, "Bitlis", 38.40, 42.11),
        new(14, "Bolu", 40.74, 31.61),
        new(15, "Burdur", 37.72, 30.29),
        new(16, "Bursa", 40.19, 29.06),
        new(17, "Çanakkale", 40.15, 26.41),
        new(18, "Çankırı", 40.60, 33.62),
        new(19, "Çorum", 40.55, 34.95),
        new(20, "Denizli", 37.78, 29.09),
        new(21, "Diyarbakır", 37.91, 40.24),
        new(22, "Edirne", 41.68, 26.56),
        new(23, "Elazığ", 38.68, 39.22),
        new(24, "Erzincan", 39.75, 39.49),
        new(25, "Erzurum", 39.90, 41.27),
        new(26, "Eskişehir", 39.78, 30.52),
        new(27, "Gaziantep", 37.07, 37.38),
        new(28, "Giresun", 40.91, 38.39),
        new(29, "Gümüşhane", 40.46, 39.48),
        new(30, "Hakkari", 37.58, 43.74),
        new(31, "Hatay", 36.20, 36.16),
        new(32, "Isparta", 37.76, 30.55),
        new(33, "Mersin", 36.81, 34.64),
        new(34, "İstanbul", 41.01, 28.98),
        new(35, "İzmir", 38.42, 27.14),
        new(36, "Kars", 40.60, 43.10),
        new(37, "Kastamonu", 41.39, 33.78),
        new(38, "Kayseri", 38.73, 35.48),
        new(39, "Kırklareli", 41.73, 27.22),
        new(40, "Kırşehir", 39.15, 34.16),
        new(41, "Kocaeli", 40.77, 29.92),
        new(42, "Konya", 37.87, 32.48),
        new(43, "Kütahya", 39.42, 29.98),
        new(44, "Malatya", 38.35, 38.31),
        new(45, "Manisa", 38.61, 27.43),
        new(46, "Kahramanmaraş", 37.58, 36.94),
        new(47, "Mardin", 37.31, 40.74),
        new(48, "Muğla", 37.22, 28.36),
        new(49, "Muş", 38.74, 41.49),
        new(50, "Nevşehir", 38.62, 34.71),
        new(51, "Niğde", 37.97, 34.68),
        new(52, "Ordu", 40.98, 37.88),
        new(53, "Rize", 41.02, 40.52),
        new(54, "Sakarya", 40.78, 30.40),
        new(55, "Samsun", 41.29, 36.33),
        new(56, "Siirt", 37.93, 41.94),
        new(57, "Sinop", 42.03, 35.15),
        new(58, "Sivas", 39.75, 37.02),
        new(59, "Tekirdağ", 40.98, 27.51),
        new(60, "Tokat", 40.31, 36.55),
        new(61, "Trabzon", 41.00, 39.72),
        new(62, "Tunceli", 39.11, 39.55),
        new(63, "Şanlıurfa", 37.16, 38.80),
        new(64, "Uşak", 38.68, 29.41),
        new(65, "Van", 38.50, 43.38),
        new(66, "Yozgat", 39.82, 34.81),
        new(67, "Zonguldak", 41.46, 31.79),
        new(68, "Aksaray", 38.37, 34.03),
        new(69, "Bayburt", 40.26, 40.23),
        new(70, "Karaman", 37.18, 33.22),
        new(71, "Kırıkkale", 39.85, 33.51),
        new(72, "Batman", 37.89, 41.13),
        new(73, "Şırnak", 37.52, 42.46),
        new(74, "Bartın", 41.64, 32.34),
        new(75, "Ardahan", 41.11, 42.70),
        new(76, "Iğdır", 39.92, 44.04),
        new(77, "Yalova", 40.66, 29.27),
        new(78, "Karabük", 41.20, 32.62),
        new(79, "Kilis", 36.72, 37.12),
        new(80, "Osmaniye", 37.07, 36.25),
        new(81, "Düzce", 40.84, 31.16)
    ];

    private static readonly HashSet<int> Codes = All.Select(city => city.Code).ToHashSet();

    public static bool Exists(int code) => Codes.Contains(code);
}
