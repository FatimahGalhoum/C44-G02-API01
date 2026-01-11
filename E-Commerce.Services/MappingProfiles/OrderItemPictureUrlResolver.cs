using AutoMapper;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    internal class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemDTO, string>
    {
        private readonly IConfiguration _configuration;

        public OrderItemPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(OrderItem source, OrderItemDTO destination, string destMember, ResolutionContext context)
        {
            if(string.IsNullOrWhiteSpace(source.Product.PictureUrl)) return string.Empty;

            if(source.Product.PictureUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                return source.Product.PictureUrl;
            }

            var baseUrl = _configuration.GetSection("URLs")["BaseUrl"];
            if(string.IsNullOrWhiteSpace(baseUrl)) return string.Empty;

            return $"{baseUrl}{source.Product.PictureUrl}";
        }
    }
}
