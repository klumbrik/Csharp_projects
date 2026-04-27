using System.Collections;

class ManualSportSequence : IEnumerable<Sport>
{
    public IEnumerator<Sport> GetEnumerator()
    {
        return new ManualSportEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class ManualSportEnumerator : IEnumerator<Sport>
{
    int current = -1;
    public Sport Current => (Sport)current;
    public void Dispose() { }
    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        var maxEnumValue = Enum.GetValues(typeof(Sport)).Length;
        if ((int)current >= maxEnumValue - 1)
            return false;

        current++;
        return true;
    }

    public void Reset() => current = 0;

}

enum Sport { Football, Baseball, Basketball, Hockey, Boxing, Rugby, Fencing }
