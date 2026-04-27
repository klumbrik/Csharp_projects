int[] values = [0, 12, 44, 36, 92, 54, 13, 8];
IEnumerable<int> result = values.Where(v => v < 37).OrderBy(v => -v);

foreach (var item in result)
{
    Console.WriteLine(item);
}
