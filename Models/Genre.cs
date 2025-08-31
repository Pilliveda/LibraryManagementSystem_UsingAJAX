
using System.Collections.Generic;
namespace LibraryManagementSystem.Models;
// Models/Genre.cs
public class Genre
{
    public int GenreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Book>? Books { get; set; }
}