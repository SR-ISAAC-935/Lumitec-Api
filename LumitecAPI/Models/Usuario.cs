using System;
using System.Collections.Generic;

namespace LumitecAPI.Models;

public partial class Usuario
{
    public int idUser { get; set; }

    public string Users { get; set; } = null!;

    public string? Passwords { get; set; }

    public int? idRole { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiryTime { get; set; }

    public virtual Role? idRoleNavigation { get; set; }
}
