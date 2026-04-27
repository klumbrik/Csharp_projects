using System.Collections;

class PowersOfTwo : IEnumerable<int>
{
    public IEnumerator<int> GetEnumerator()
    {
        for (int i = 0; i < Math.Round(Math.Log(int.MaxValue, 2)); i++)
        {
            yield return (int)Math.Pow(i, 2);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

