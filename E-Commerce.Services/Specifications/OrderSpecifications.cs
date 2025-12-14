using E_Commerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications
{
    internal class OrderSpecifications : BaseSpecifications<Order, Guid>
    {
        public OrderSpecifications(Guid id) : base(o => o.Id == id)
        {
            AddIncludes(x => x.DeliveryMethod);
            AddIncludes(x => x.Items);
            AddOrderBy(x => x.OrderDate);

        }

        public OrderSpecifications(string userEmail) : base(o => o.UserEmail == userEmail)
        {
            AddIncludes(x => x.DeliveryMethod);
            AddIncludes(x => x.Items);
            AddOrderBy(x => x.OrderDate);
        }

        public OrderSpecifications(Guid id, string userEmail) : base(o => o.Id == id && o.UserEmail == userEmail)
        {
            AddIncludes(x => x.DeliveryMethod);
            AddIncludes(x => x.Items);
            AddOrderBy(x => x.OrderDate);
        }
    }
}
