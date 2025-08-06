using System;
using System.Collections.Generic;

namespace SkillSwapMVC.Models;

public partial class Offer
{
    public int OfferId { get; set; }

    public int? UserId { get; set; }

    public int? SkillId { get; set; }

    public string? ExperienceLevel { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();

    public virtual Skill? Skill { get; set; }

    public virtual User? User { get; set; }
}
