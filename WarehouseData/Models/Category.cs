using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseData.Common;

namespace WarehouseData.Models;

[Table("categories")]
public class Category : NotifyObject
{
    private int _id;
    private string _name = string.Empty;

    [Key]
    [Column("id")]
    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    [Required]
    [Column("name")]
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public Category()
    {
    }

    public Category(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString() => Name;
}
