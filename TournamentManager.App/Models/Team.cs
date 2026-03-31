using Enums;

public class Team : IParticipate
{
    public Guid Guid { get; set; }
    public string Name { get; set; } = string.Empty;
    public Country Country { get; set; }
}

