using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;
        private readonly IAuthenticationService _authenticationService;

        public OrdersController(IOrderService orderService, IAuthenticationService authenticationService)
        {
            _orderService = orderService;
            _authenticationService = authenticationService;
        }

        //Post : api/Orders
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDTO>> CreateOrder(OrderDTO orderDTO)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _orderService.CreateOrderAsync(orderDTO, email!);
            return Ok(result);
        }

        //Get : api/Orders
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDTO>>> GetAllOrders()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _orderService.GetAllOrdersAsync(email!);
            return Ok(result);
        }

        //Get : api/Orders/{id}
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderToReturnDTO>> GetOrderById(Guid id)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _orderService.GetOrderByIdAsync(id, email!);
            return HandleResult<OrderToReturnDTO>(result);
        }

        //Get : api/Orders/deliveryMethods
        [Authorize]
        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDTO>>> GetDeliveryMethods()
        {
            var result = await _orderService.GetDeliveryMethodsAsync();
            return Ok(result);
        }
    }
}
