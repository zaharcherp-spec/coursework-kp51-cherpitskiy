using Enums;

public class Competitor : IParticipate
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Country Country { get; set; }
    public Competitor()
    {

    }
}
