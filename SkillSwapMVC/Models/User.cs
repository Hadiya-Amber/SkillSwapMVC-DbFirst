using System;
using System.Collections.Generic;

namespace SkillSwapMVC.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? Username { get; set; }

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public string? Bio { get; set; }

    public string? ProfilePicturePath { get; set; }

    public virtual ICollection<Offer> Offers { get; set; } = new List<Offer>();

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();
}
