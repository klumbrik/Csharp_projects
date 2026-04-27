namespace JimmyLinq;

public class Comic(string name, int issue)
{
    public static readonly IEnumerable<Review> Reviews = [
   new Review(36, Critics.MuddyCritic, 37.6),
   new Review(74, Critics.RottenTornadoes, 22.8),
   new Review(74, Critics.MuddyCritic, 84.2),
   new Review(83, Critics.RottenTornadoes, 89.4),
   new Review(97, Critics.MuddyCritic, 98.1),
];

    public static readonly IEnumerable<Comic> Catalog = [
        new Comic("Johny America vs. the Pinko", 6),
        new Comic("Rock and Roll (limited edition)", 19),
        new Comic("Woman's Work", 36),
        new Comic("Hippie Madness (misprinted)", 57),
        new Comic("Revenge of the New Wave Freak", 68),
        new Comic("Black Monday", 74),
        new Comic("Beyond the Alternative", 83),
        new Comic("The Death of the Object", 97)
        ];

    public static readonly IReadOnlyDictionary<int, decimal> Prices =
        new Dictionary<int, decimal>
        {
            { 6, 3600m },
            { 19, 500m },
            { 36, 6509m },
            { 57, 13525m },
            { 68, 250m },
            { 74, 75m },
            { 83, 25.75m },
            { 97, 35.25m },
        };
    public string Name { get { return name; } }
    public int Issue { get { return issue; } }

    public override string ToString() => $"{Name} (Issue #{Issue})";
}