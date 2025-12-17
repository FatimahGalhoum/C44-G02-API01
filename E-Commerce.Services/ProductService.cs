using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<BrandDTO>>(brands);
        }

        public async Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams)
        {
            //Get All Products with brand and type
            var repo = _unitOfWork.GetRepository<Product, int>();
            var specification = new ProductWithTypeAndBrandSpecification(queryParams);
            var products = await repo.GetAllAsync(specification);

            var DataToReturn = _mapper.Map<IEnumerable<ProductDTO>>(products);
            var ReturnedDataCount = DataToReturn.Count();

            var countSpecification = new ProductCountSpecifications(queryParams);
            var CountOfAllData = await repo.CountAsync(countSpecification);
            return new PaginatedResult<ProductDTO>(queryParams.PageIndex, ReturnedDataCount, CountOfAllData, DataToReturn);
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<TypeDTO>>(types);
        }

        public async Task<Result<ProductDTO>> GetProductByIdAsync(int id)
        {
            //Get By Id with type and brand
            var specification =  new ProductWithTypeAndBrandSpecification(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(specification);
            if (product is null)
                return Error.NotFound("Product.NotFound", $"Product with {id} is not found");
            return _mapper.Map<ProductDTO>(source: product);
            //Implicit conversion  to Result<ProductDTO>.Fail - Result<ProductDTO>.Ok
        }
    }
}
