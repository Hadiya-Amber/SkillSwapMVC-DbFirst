using System;
using System.Collections.Generic;

namespace SkillSwapMVC.Models;

public partial class Match
{
    public int MatchId { get; set; }

    public int? OfferId { get; set; }

    public int? RequestId { get; set; }

    public DateTime? MatchedOn { get; set; }

    public virtual Offer? Offer { get; set; }

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual Request? Request { get; set; }
}
