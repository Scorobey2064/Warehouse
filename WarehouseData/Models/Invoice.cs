using System.Collections.ObjectModel;
using WarehouseData.Common;

namespace WarehouseData.Models;

public class Invoice : NotifyObject
{
    private int _id;
    private string _number = string.Empty;
    private InvoiceType _type;
    private int _organizationId;
    private int _warehouseId;
    private DateTime _createdAt = DateTime.Now;
    private bool _isConfirmed;

    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Number
    {
        get => _number;
        set => SetProperty(ref _number, value);
    }

    public InvoiceType Type
    {
        get => _type;
        set => SetProperty(ref _type, value);
    }

    public int OrganizationId
    {
        get => _organizationId;
        set => SetProperty(ref _organizationId, value);
    }

    public int WarehouseId
    {
        get => _warehouseId;
        set => SetProperty(ref _warehouseId, value);
    }

    public DateTime CreatedAt
    {
        get => _createdAt;
        set => SetProperty(ref _createdAt, value);
    }

    public bool IsConfirmed
    {
        get => _isConfirmed;
        set => SetProperty(ref _isConfirmed, value);
    }

    public ObservableCollection<InvoiceItem> Items { get; } = new();
}
