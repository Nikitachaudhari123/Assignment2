using System.Text.Json.Serialization;

public class Pet
{
    public int Id { get; set; }
    public string MicrochipId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;

    public int VetDoctorId { get; set; }

    [JsonIgnore]  // Avoid VetDoctor.Pets.Pet loop
    public VetDoctor? VetDoctor { get; set; }

    [JsonIgnore]  // Avoid Pet.Profile.Pet loop
    public PetProfile? Profile { get; set; }
}
