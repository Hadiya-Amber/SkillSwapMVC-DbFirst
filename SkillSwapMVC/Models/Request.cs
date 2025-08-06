using System;
using System.Collections.Generic;

namespace SkillSwapMVC.Models;

public partial class Request
{
    public int RequestId { get; set; }

    public int? UserId { get; set; }

    public int? SkillId { get; set; }

    public string? DesiredLevel { get; set; }

    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();

    public virtual Skill? Skill { get; set; }

    public virtual User? User { get; set; }
}
