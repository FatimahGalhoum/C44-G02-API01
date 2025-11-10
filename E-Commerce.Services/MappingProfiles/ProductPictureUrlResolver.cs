using AutoMapper;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    public class ProductPictureUrlResolver : IValueResolver<Product, ProductDTO, string>
    {
        private readonly IConfiguration _configuration;

        public ProductPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(Product source, ProductDTO destination, string destMember, ResolutionContext context)
        {
            //check if PictureUrl is null or empty
            if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;//it is better to return null to help front side

            //check if PictureUrl is already a complete URL
            if(source.PictureUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                return source.PictureUrl;

            //create the complete URL
            var BaseUrl = _configuration.GetSection("URLs")["BaseUrl"];
            if(string.IsNullOrEmpty(BaseUrl)) return string.Empty;

            return $"{BaseUrl}{source.PictureUrl}";
        }
    }
}
