using Enums;

public class Competitor : IParticipate
{
    public string Name { get; set; } = string.Empty;
    
    public Country Country { get; set; }
    public Competitor()
    {

    }
}