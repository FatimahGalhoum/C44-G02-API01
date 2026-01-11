using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.BasketDTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = E_Commerce.Domain.Entities.ProductModule.Product;

namespace E_Commerce.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public PaymentService(IBasketRepository basketRepository, IUnitOfWork unitOfWork, IConfiguration configuration, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _mapper = mapper;
        }
        public async Task<Result<BasketDTO>> CreateOrUpdatePaymentIntentAsync(string basketId)
        {
            var skey = _configuration["Stripe:SKey"];
            if (skey is null)
                return Error.Failure("Failed to obtain secret key value");
            StripeConfiguration.ApiKey = skey;

            //1. Retrieve Basket
            var basket = await _basketRepository.GetBasketAsync(basketId);

            if(basket is null)
                return Error.NotFound("Basket.NotFound", "Basket Not Found!");

            //2. Validate Delivery Method Inside Basket
            if (basket.DeliveryMethodId is null)
                return Error.Validation("Delivery Method is not Selected in the basket");

            //3. Retrieve the Delivery Method Details from The Database
            var method = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(basket.DeliveryMethodId.Value);

            if (method is null)
                return Error.NotFound("Delivery Method Not Found");

            basket.ShippingPrice = method.Price;

            foreach(var item in basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
                if (product is null)
                    return Error.NotFound("ProductItem.NotFound");
                item.Price = product.Price;
                item.ProductName = product.Name;
                item.PictureUrl = product.PictureUrl;
            }
            //1 dollar => 100 cent
            long amount = (long)(basket.Items.Sum(X => X.Quantity * X.Price) * 100);

            //4. Create or Update payment intent with stripe Api

            //basket PaymentIntentId is null => Create
            var stripeService = new PaymentIntentService();
            if(basket.PaymentIntentId is null)
            {
                #region Integration with external Service
                //Integration with any external service
                //Download Stripe Nuget Package
                //Collection of classes as DLL
                //Main Class to interact with Stripe API [Create from it object]
                //Use Service inside the main object [Call Function] 
                #endregion

                var options = new PaymentIntentCreateOptions
                {
                    Amount = amount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"]
                };

                var paymentIntent = await stripeService.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;

            }
            //basket PaymentIntentId is not null => update
            else
            {
                var options = new PaymentIntentUpdateOptions
                {
                    Amount = amount,
                };
                await stripeService.UpdateAsync(basket.PaymentIntentId, options);
            }

            await _basketRepository.CreateOrUpdateBasketAsync(basket);

            return _mapper.Map<BasketDTO>(basket);
        }

        public async Task UpdateOrderPaymentStatusAsync(string request, string stripeSignature)
        {
            var endPointSecret = _configuration["Stripe:EndpointSecret"];
            var stripeEvent = EventUtility.ConstructEvent(request, stripeSignature, endPointSecret);


            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            var spec = new OrderWithPaymentIntentSpecifications(paymentIntent!.Id);
            var order = await _unitOfWork.GetRepository<Order, Guid>()
                .GetByIdAsync(spec);
            // Handle the event
            if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
            {
                order.OrderStatus = OrderStatus.PaymentReceived;
                _unitOfWork.GetRepository<Order, Guid>().Update(order);
                await _unitOfWork.SaveChangesAsync();

            }
            else if (stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed)
            {
                order.OrderStatus = OrderStatus.PaymentFailed;
                _unitOfWork.GetRepository<Order, Guid>().Update(order);
                await _unitOfWork.SaveChangesAsync();
            }
            // ... handle other event types
            else
            {
                Console.WriteLine("Unhandled event type: {0}", stripeEvent.Type);
            }
        }
    }
}
