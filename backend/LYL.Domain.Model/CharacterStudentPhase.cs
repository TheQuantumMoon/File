using System;
using System.Text.Json.Serialization;

namespace LYL.Domain.Model;

public class CharacterStudentPhase
{
    [JsonPropertyName("allocatablePoints")]public int AllocatablePoints { get; set; }
    [JsonPropertyName("categories")] public List<StudentPhaseOption> Options { get; set; } = [];

    public CharacterStudentPhase Clone()
    {
        return new CharacterStudentPhase
        {
            AllocatablePoints = AllocatablePoints,
            Options = Options.Select(o => o.Clone()).ToList()
        };
    }
}
