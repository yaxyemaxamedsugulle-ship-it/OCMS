namespace OCMS2.Models
{
    public enum ShipmentStatus
    {
        Pending = 0,
        PickedUp = 4,
        InTransit = 1,
        ArrivedAtWarehouse = 5,
        OutForDelivery = 6,
        Delivered = 2,
        Cancelled = 3
    }
}