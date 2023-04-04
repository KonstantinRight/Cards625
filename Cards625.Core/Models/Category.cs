using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Cards625.Core.Models;

[Index(nameof(Name), IsUnique = true)]
public class Category
{
    public int CategoryId { get; set; }
    public string Name { get; set; }
}