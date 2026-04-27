using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Events;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.ProductRecentlyViewed.Models;

namespace SimplCommerce.Module.ProductRecentlyViewed.Events
{
    public class EntityViewedHandler : INotificationHandler<EntityViewed>
    {
        private const string ProductEntityTypeId = "Product";
        private const int MaxRecentlyViewedCount = 20;
        private readonly IRepository<RecentlyViewedProduct> _recentlyViewedProductRepository;
        private readonly IWorkContext _workContext;

        public EntityViewedHandler(IRepository<RecentlyViewedProduct> recentlyViewedProductRepository, IWorkContext workcontext)
        {
            _recentlyViewedProductRepository = recentlyViewedProductRepository;
            _workContext = workcontext;
        }

        public async Task Handle(EntityViewed notification, CancellationToken cancellationToken)
        {
            if (notification.EntityTypeId == ProductEntityTypeId)
            {
                var user = await _workContext.GetCurrentUser();
                var recentlyViewedProduct = _recentlyViewedProductRepository.Query().FirstOrDefault(x =>
                    x.ProductId == notification.EntityId
                    && x.UserId == user.Id);

                if(recentlyViewedProduct == null)
                {
                    recentlyViewedProduct = new RecentlyViewedProduct
                    {
                        UserId = user.Id,
                        ProductId = notification.EntityId,
                        LatestViewedOn = DateTimeOffset.Now
                    };

                    _recentlyViewedProductRepository.Add(recentlyViewedProduct);
                    
                    EnforceMaxRecentlyViewedLimit(user.Id);
                }
                else
                {
                    recentlyViewedProduct.LatestViewedOn = DateTimeOffset.Now;
                }
                
                _recentlyViewedProductRepository.SaveChanges();
            }
        }
        
        private void EnforceMaxRecentlyViewedLimit(long userId)
        {
            var count = _recentlyViewedProductRepository.Query()
                .Count(x => x.UserId == userId);

            if (count > MaxRecentlyViewedCount)
            {
                var itemsToRemove = _recentlyViewedProductRepository.Query()
                    .Where(x => x.UserId == userId)
                    .OrderByDescending(x => x.LatestViewedOn)
                    .Skip(MaxRecentlyViewedCount)
                    .ToList();

                foreach (var item in itemsToRemove)
                {
                    _recentlyViewedProductRepository.Remove(item);
                }
            }
        }
    }
}
