using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace JWTDemo.Data;

[Index("Email", Name = "UQ__Users__A9D10534BB107DF1", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;
}
