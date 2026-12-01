using System;

namespace LYL.Domain.Model;

public class LivingSituation
{
    public int Children {get; set;}
    public Partner Partner { get; set; } = new();
    public List<Partner> AllPartners {get; set;}
    public bool IsShown = false;
    private Random random = new Random();

    public LivingSituation(List<Partner> partners)
    {
        AllPartners = partners.Select(p => p.Clone()).ToList();
        AssignChildren();
        AssignPartner();
    }

    private LivingSituation()
    {
        AllPartners = [];
    }

    public void AssignPartner()
    {
        if (AllPartners.Count == 0)
        {
            Partner = new Partner();
            return;
        }

        Partner = AllPartners[random.Next(AllPartners.Count)].Clone();
    }
    public void AssignChildren()
    {
        Children = random.Next(0, 4);
    }

    public LivingSituation Clone()
    {
        return new LivingSituation
        {
            Children = Children,
            Partner = Partner.Clone(),
            AllPartners = AllPartners?.Select(p => p.Clone()).ToList() ?? [],
            IsShown = IsShown
        };
    }

}
