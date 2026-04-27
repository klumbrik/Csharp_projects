

abstract class PlanetMission
{
    protected float fuelPerKm;
    protected long kmPerHour;
    protected long kmToPlanet;


    public string MissionInfo()
    {
        long fuel = (long)(fuelPerKm * kmToPlanet);
        long time = kmToPlanet / kmPerHour;
        return $"We'll burn {fuel} liters of fuel over {time} hours.";
    }

}


class Mars : PlanetMission
{
    public Mars()
    {
        fuelPerKm = 1.73f;
        kmPerHour = 37000;
        kmToPlanet = 92000000;
    }
}


class Venus : PlanetMission
{
    public Venus()
    {
        fuelPerKm = 2.11f;
        kmPerHour = 29500;
        kmToPlanet = 41000000;
    }
}   