using BIRL_Lib;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public class ISBNValidator : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        string Isbn = value as string;

        if(string.IsNullOrWhiteSpace(Isbn))
        {
            return ValidationResult.Success;
        }
        else if(ISBN.IsValid(Isbn, out string msg))
        {
            return ValidationResult.Success;
        }
        else
        {
            return new ValidationResult(msg);
        }
    }
}

public partial class Book
{
    public Book()
    {
        Booksauthorslinks = new HashSet<Booksauthorslink>();
        Booksgenrelinks = new HashSet<Booksgenrelink>();
        Bookslistslinks = new HashSet<Bookslistslink>();
    }

    public int Bookid { get; set; }

    [Required]
    public string Title { get; set; }
    public string Edition { get; set; }

    [Display(Name = "First Published")]
    public string Firstpublished { get; set; }
    public string Published { get; set; }
    public string Hardcover { get; set; }
    public string Paperback { get; set; }
    public string Kindle { get; set; }
    public string Nook { get; set; }
    public DateTime? Acquired { get; set; }
    public DateTime? Read { get; set; }

    [ISBNValidator]
    public string Isbn { get; set; }
    public string Comments { get; set; }
    public string Description { get; set; }
    public string ThumbnailUrl { get; set; }
    public string PreviewUrl { get; set; }
    public string Ownerid { get; set; }
    public DateTime? Createdate { get; set; }
    public DateTime? Moddate { get; set; }

    public virtual ICollection<Booksauthorslink> Booksauthorslinks { get; set; }
    public virtual ICollection<Booksgenrelink> Booksgenrelinks { get; set; }
    public virtual ICollection<Bookslistslink> Bookslistslinks { get; set; }
}
