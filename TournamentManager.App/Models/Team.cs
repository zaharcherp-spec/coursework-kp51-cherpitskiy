using Enums;

public class Team : IParticipate
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<Competitor>? Competitors { get; set; }
    public Country Country { get; set; }

    public Team()
    {
        
    }
}


