using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseData.Common;

namespace WarehouseData.Models;

[Table("warehouses")]
public class Warehouse : NotifyObject
{
    private int _id;
    private string _name = string.Empty;
    private string _address = string.Empty;
    private int _organizationId;

    [Key]
    [Column("id")]
    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    [Required]
    [Column("whname")]
    public string WhName
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    [Column("whaddress")]
    public string WhAddress
    {
        get => _address;
        set => SetProperty(ref _address, value);
    }

    [Column("orgid")]
    public int OrganizationId
    {
        get => _organizationId;
        set => SetProperty(ref _organizationId, value);
    }

    public Organization? Organization { get; set; }

    public ObservableCollection<Product> Products { get; } = new();

    public Warehouse()
    {
    }

    public Warehouse(int id, string name, string address, int organizationId)
    {
        Id = id;
        WhName = name;
        WhAddress = address;
        OrganizationId = organizationId;
    }

    public override string ToString() => WhName;
}
