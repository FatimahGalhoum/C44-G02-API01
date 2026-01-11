using E_Commerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DTOs.OrderDTOs
{
    //public record OrderToReturnDTO(
    //    Guid Id,
    //    string UserEmail,
    //    DateTimeOffset OrderDate,
    //    AddressDTO Address,
    //    string OrderStatus,
    //    string DeliveryMethod,
    //    ICollection<OrderItemDTO> Items,
    //    decimal SubTotal,
    //    decimal Total);


    public record OrderToReturnDTO
    {
        public Guid Id { get; init; }
        public string UserEmail { get; init; } = default!;
        public ICollection<OrderItemDTO> Items { get; init; } = new List<OrderItemDTO>();
        public AddressDTO Address { get; init; } = default!;
        public string DeliveryMethod { get; init; } = default!;
        public string PaymentIntentId { get; init; }
        public string OrderStatus { get; init; } = default!;
        public DateTimeOffset OrderDate { get; init; }
        public decimal SubTotal { get; init; }
        public decimal Total { get; init; }
    }
}
