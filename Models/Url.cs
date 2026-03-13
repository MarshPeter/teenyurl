using System.ComponentModel.DataAnnotations;

namespace Models;

public class Url
{
    [Key]
    public required Guid Id {get; set;}
    [Required]
    [MaxLength(100)]
    public required string OriginalUrl {get; set;}
    [Required]
    [MaxLength(20)]
    public required string shortHash {get; set;}
    [Required]
    public required DateTime LastUsed {get; set;}
}
