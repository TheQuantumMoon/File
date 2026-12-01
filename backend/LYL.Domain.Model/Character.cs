using System;
using System.Text.Json.Serialization;

namespace LYL.Domain.Model;

public class Character
{
    [JsonPropertyName("profile")] public required CharacterProfile Profile { get; set; }
    public int AllocatablePoints { get; private set; } = 3;
    [JsonPropertyName("studentPhase")] public required CharacterStudentPhase StudentPhase { get; set; }
    [JsonPropertyName("career")] public required CharacterCareer Career { get; set; }
    public Job? ChosenJob { get; set; }
    
    public LivingSituation? LivingSituation {get; set;}

    public void AssignRandomJob()
    {
        if (Career.AvailableJobs.Count == 0)
        {
            throw new InvalidOperationException("Character has no available jobs to assign.");
        }

        int randomNumber = Random.Shared.Next(Career.AvailableJobs.Count);
        ChosenJob = Career.AvailableJobs[randomNumber];
    }

    public Character Clone()
    {
        return new Character
        {
            Profile = Profile.Clone(),
            AllocatablePoints = AllocatablePoints,
            StudentPhase = StudentPhase.Clone(),
            Career = Career.Clone(),
            ChosenJob = ChosenJob?.Clone(),
            LivingSituation = LivingSituation?.Clone()
        };
    }
}
