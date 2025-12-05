using System.Text.Json.Serialization;

public class PetProfile
{
    public int Id { get; set; }
    public int PetId { get; set; }

    [JsonIgnore]
    public Pet? Pet { get; set; }

    public string? VetNotes { get; set; }
}
