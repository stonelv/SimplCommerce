using System;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;

namespace SimplCommerce.Module.ProductRecentlyViewed.Areas.ProductRecentlyViewed.ViewModels
{
    public class RecentlyViewedProductVm
    {
        public long Id { get; set; }
        
        public long ProductId { get; set; }
        
        public ProductThumbnail Product { get; set; }
        
        public DateTimeOffset LatestViewedOn { get; set; }
    }
}
