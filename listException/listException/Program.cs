List<string> values = new List<string>();

values.Add("a value");

foreach (var value in values)
{
    values.Remove(value);
}