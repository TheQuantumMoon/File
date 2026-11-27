using System;
using System.Collections.Generic;
using System.Text;

namespace HWT.Domain.Models;

public class MetingModel
{
    public int Id { get; set; }
    public int StaalnameId { get; set; }
    public int ParameterId { get; set; }
    public double? Waarde { get; set; }
    public string? EenheidInBestand { get; set; }
    public string? RuweTekstWaarde { get; set; }
    public bool IsAchterafGecorrigeerd { get; set; }
}
