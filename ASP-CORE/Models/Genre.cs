using System.ComponentModel.DataAnnotations;

namespace _87241020372_BuiThanhNgan.Models;

public class Genre
{
    [Key]
    public int ID { get; set; }

    [Display(Name = "Tên thể loại")]
    [Required]
    [StringLength(200)]
    public string Name { get; set; }

    public virtual IList<Movie> Movies { get; set; }
}
