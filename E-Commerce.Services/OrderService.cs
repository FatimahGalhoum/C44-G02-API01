using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.BasketModule;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.BasketDTOs;
using E_Commerce.Shared.DTOs.OrderDTOs;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace E_Commerce.Services
{
    public class OrderService : IOrderService
    {
        private readonly IMapper _mapper;
        private readonly IBasketService _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IMapper mapper, IBasketService basketRepository, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<OrderToReturnDTO>> CreateOrderAsync(OrderDTO orderDTO, string email)
        {
            //Maps the provided shipping address to the order address entity.
            var orderAddress = _mapper.Map<OrderAddress>(orderDTO.ShipToAddress);
            //Retrieves the basket and validates its existence.
            var basket = await _basketRepository.GetBasketAsync(orderDTO.BasketId);
            if(basket is null) return Error.NotFound("Basket.NotFound", $"The specified basket {orderDTO.BasketId} was not found.");

            if (basket.PaymentIntentId is null)
                return Error.Validation("PaymentIntent.NotFound");
            
            //Creates a list of order items by fetching product details from the database and validating each product.
            List<OrderItem> orderItems = new List<OrderItem>();
            foreach (var item in basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
                if (product is null) return Error.NotFound("Product.NotFound", $"The product with id {item.Id} was not found.");
                orderItems.Add(CreateOrderItem(item, product));
            }
            //Retrieves the selected delivery method and validates its existence.
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(orderDTO.DeliveryMethodId);
            if(deliveryMethod is null) return Error.NotFound("DeliveryMethod.NotFound", $"The delivery method with id {orderDTO.DeliveryMethodId} was not found.");
            
            //Calculates the subtotal of the order based on the items and their quantities.
            var subtotal = orderItems.Sum(item => item.Price * item.Quantity);

            var orderSpec = new OrderWithPaymentIntentSpecifications(basket.PaymentIntentId);
            var orderExistsWithThisPaymentIntent = await _unitOfWork
                .GetRepository<Order, Guid>()
                .GetByIdAsync(orderSpec);

            if(orderExistsWithThisPaymentIntent is not null)
                _unitOfWork.GetRepository<Order,Guid>().Remove(orderExistsWithThisPaymentIntent);

            //Creates a new Order with all relevant details.
            var order = new Order()
            {
                Address = orderAddress,
                UserEmail = email,
                Items = orderItems,
                PaymentIntentId = basket.PaymentIntentId,
                DeliveryMethod = deliveryMethod,
                Subtotal = subtotal
            };
            //Returns a DTO containing the full order details to the client, including Id[OrderId], UserEmail, items[ProductName, PictureUrl, Price, Quantity], address, delivery method[ShortName], order status, OrderDate, subtotal, and total price
            await _unitOfWork.GetRepository<Order, Guid>().AddAsync(order);
            int result = await _unitOfWork.SaveChangesAsync();
            if(result == 0) return Error.Failure("OrderCreationFailed", "Failed to create order.");

            return _mapper.Map<OrderToReturnDTO>(order);
        }

        private static OrderItem CreateOrderItem(BasketItem item, Product product)
        {
            //return new OrderItem()
            //{
            //    Price = product.Price,
            //    Quantity = item.Quantity,
            //    Product = new ProductItemOrdered() { PictureUrl = product.PictureUrl , ProductId = product.Id, ProductName = product.Name},
            //};
            return new OrderItem()
            {
                Product = new ProductItemOrdered()
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    PictureUrl = product.PictureUrl,
                },
                Price = product.Price,
                Quantity = item.Quantity,
            };
            
        }


        public async Task<Result<IEnumerable<OrderToReturnDTO>>> GetAllOrdersAsync(string email)
        {
            var specification = new OrderSpecifications(email);
            var orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(specification);

            if (orders is null || !orders.Any())
                return Error.NotFound("Orders.NotFound", $"The Orders with email {email} were not found.");

            var mapped = _mapper.Map<IEnumerable<OrderToReturnDTO>>(orders);

            return Result<IEnumerable<OrderToReturnDTO>>.Ok(mapped);
        }

        public async Task<Result<OrderToReturnDTO>> GetOrderByIdAsync(Guid orderId, string email)
        {
            var specification = new OrderSpecifications(orderId, email);
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(specification);
            if (order is null)
                return Error.NotFound("Order.NotFound", $"The order with id {orderId} was not found.");

            return _mapper.Map<OrderToReturnDTO>(order);
        }

        public async Task<Result<IEnumerable<DeliveryMethodDTO>>> GetDeliveryMethodsAsync()
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
            if (deliveryMethods is null || !deliveryMethods.Any())
                return Error.NotFound("DeliveryMethods.NotFound", "No delivery methods were found.");
            var mapped = _mapper.Map<IEnumerable<DeliveryMethodDTO>>(deliveryMethods);
            return Result<IEnumerable<DeliveryMethodDTO>>.Ok(mapped);
        }
    }
}
