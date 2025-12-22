using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications
{
    public class ProductWithTypeAndBrandSpecification : BaseSpecifications<Product, int>
    {

        //Get Product By Id
        public ProductWithTypeAndBrandSpecification(int id) : base(P => P.Id == id)
        {
            AddIncludes(P => P.ProductType);
            AddIncludes(P => P.ProductBrand);
        }


        //Get All Products
        //Filter: brandId and typeId
        public ProductWithTypeAndBrandSpecification(ProductQueryParams queryParams, bool DashBoard = false)
            : base(ProductSpecificationsHelper.GetProductCriteria(queryParams))
        {
            AddIncludes(P => P.ProductType);
            AddIncludes(P => P.ProductBrand);

            switch (queryParams.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(P => P.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(P => P.Price);
                    break;
                default:
                    AddOrderBy(P => P.Id);
                    break;
            }

            if(!DashBoard)
            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);

        }
    }
}
