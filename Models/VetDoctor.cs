using System.Text.Json.Serialization;

public class VetDoctor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;

    [JsonIgnore]  // Prevent circular JSON
    public List<Pet>? Pets { get; set; }
}
