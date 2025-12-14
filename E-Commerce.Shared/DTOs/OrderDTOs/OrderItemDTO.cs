namespace E_Commerce.Shared.DTOs.OrderDTOs
{
    //public record OrderItemDTO(string ProductName, string PictureUrl, decimal Price, int Quantity);

    public class OrderItemDTO
    {
        //public int ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}