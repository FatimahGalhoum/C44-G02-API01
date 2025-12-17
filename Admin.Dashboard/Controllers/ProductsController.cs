using Admin.Dashboard.Helpers;
using Admin.Dashboard.Models;
using Admin.Dashboard.Models.Products;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Specifications;
using E_Commerce.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Dashboard.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index()
        {
            var productsRepo = _unitOfWork.GetRepository<Product, int>();

            var productParams = new ProductQueryParams();
            var spec = new ProductWithTypeAndBrandSpecification(productParams, true);
            var products = await productsRepo.GetAllAsync(spec);

            var productModel = products.Select(product => new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                BrandId = product.BrandId,
                TypeId = product.TypeId,
                PictureUrl = product.PictureUrl,
                Price = product.Price,
                Brand = product.ProductBrand,
                Type = product.ProductType
            });

            return View(productModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Image is not null)
                    model.PictureUrl = PictureSettings.UploadFile(model.Image, "products");
                //else
                //add default Image

                var mappedProduct = new Product
                {
                    Name = model.Name,
                    Description = model.Description,
                    BrandId = model.BrandId,
                    TypeId = model.TypeId,
                    PictureUrl = model.PictureUrl!,
                    Price = model.Price
                };

                var productRepo = _unitOfWork.GetRepository<Product, int>();
                await productRepo.AddAsync(mappedProduct);
                await _unitOfWork.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(id);
            if (product is null)
            {
                ModelState.AddModelError("Id", "Product Not Found!");
                return RedirectToAction(nameof(Index));
            }

            ProductViewModel model = new ProductViewModel
            {
                Id = id,
                Name = product.Name,
                Description = product.Description,
                BrandId = product.BrandId,
                TypeId = product.TypeId,
                PictureUrl = product.PictureUrl!,
                Price = product.Price
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(model.Id);

                if (product is not null)
                {
                    if (model.Image is not null)
                    {
                        PictureSettings.DeleteFile("products", product.PictureUrl);
                        model.PictureUrl = PictureSettings.UploadFile(model.Image, "products");
                        product.PictureUrl = model.PictureUrl;
                    }
                    //else
                    //add default Image


                    product.Name = model.Name;
                    product.Description = model.Description;
                    product.BrandId = model.BrandId;
                    product.TypeId = model.TypeId;
                    product.Price = model.Price;
                }
                ;

                await _unitOfWork.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var productRepo = _unitOfWork.GetRepository<Product, int>();
            var product = await productRepo.GetByIdAsync(id);

            if (product is not null)
            {
                var imagePath = product.PictureUrl;

                productRepo.Remove(product);
                bool isDeleted = await _unitOfWork.SaveChangesAsync() > 0;

                if (isDeleted)
                    PictureSettings.DeleteFile("products", imagePath);
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}
