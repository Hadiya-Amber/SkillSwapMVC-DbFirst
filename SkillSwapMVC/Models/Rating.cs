using System;
using System.Collections.Generic;

namespace SkillSwapMVC.Models;

public partial class Rating
{
    public int RatingId { get; set; }

    public int? MatchId { get; set; }

    public int? RatedBy { get; set; }

    public int? Rating1 { get; set; }

    public string? Feedback { get; set; }

    public virtual Match? Match { get; set; }

    public virtual User? RatedByNavigation { get; set; }
}
