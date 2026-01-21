using System.ComponentModel.DataAnnotations;

namespace IdentityDemo.Api.Data.Entities;

public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }
}
