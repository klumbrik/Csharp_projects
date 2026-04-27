var array = new[] { 1, 2, 3, 4 };
var result = array
    .OrderByDescending(i => i)
    .Select(i => i * 2);

foreach (var item in result)
{
    Console.WriteLine(item);
}