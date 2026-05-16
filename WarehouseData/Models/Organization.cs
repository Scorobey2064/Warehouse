using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseData.Common;

namespace WarehouseData.Models;

[Table("orgs")]
public class Organization : NotifyObject
{
    private int _id;
    private string _orgName = string.Empty;

    [Key]
    [Column("id")]
    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    [Required]
    [Column("orgname")]
    public string OrgName
    {
        get => _orgName;
        set => SetProperty(ref _orgName, value);
    }

    public ObservableCollection<Warehouse> Warehouses { get; } = new();

    public Organization()
    {
    }

    public Organization(int id, string orgName)
    {
        Id = id;
        OrgName = orgName;
    }

    public override string ToString() => OrgName;
}
