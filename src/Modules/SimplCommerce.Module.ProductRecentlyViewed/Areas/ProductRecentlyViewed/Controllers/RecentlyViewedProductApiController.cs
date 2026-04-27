using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.ProductRecentlyViewed.Areas.ProductRecentlyViewed.ViewModels;
using SimplCommerce.Module.ProductRecentlyViewed.Models;

namespace SimplCommerce.Module.ProductRecentlyViewed.Areas.ProductRecentlyViewed.Controllers
{
    [Area("ProductRecentlyViewed")]
    [Authorize]
    [Route("api/recently-viewed-products")]
    public class RecentlyViewedProductApiController : Controller
    {
        private readonly IRepository<RecentlyViewedProduct> _recentlyViewedProductRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IMediaService _mediaService;
        private readonly IProductPricingService _productPricingService;
        private readonly IContentLocalizationService _contentLocalizationService;
        private readonly IWorkContext _workContext;
        private const int MaxRecentlyViewedCount = 20;

        public RecentlyViewedProductApiController(
            IRepository<RecentlyViewedProduct> recentlyViewedProductRepository,
            IRepository<Product> productRepository,
            IMediaService mediaService,
            IProductPricingService productPricingService,
            IContentLocalizationService contentLocalizationService,
            IWorkContext workContext)
        {
            _recentlyViewedProductRepository = recentlyViewedProductRepository;
            _productRepository = productRepository;
            _mediaService = mediaService;
            _productPricingService = productPricingService;
            _contentLocalizationService = contentLocalizationService;
            _workContext = workContext;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var user = await _workContext.GetCurrentUser();
            
            var recentlyViewedProducts = await _recentlyViewedProductRepository.Query()
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.LatestViewedOn)
                .Take(MaxRecentlyViewedCount)
                .ToListAsync();

            var productIds = recentlyViewedProducts.Select(x => x.ProductId).ToList();
            
            var products = await _productRepository.Query()
                .Include(x => x.ThumbnailImage)
                .Where(x => productIds.Contains(x.Id))
                .ToListAsync();

            var result = recentlyViewedProducts.Select(rvp =>
            {
                var product = products.FirstOrDefault(p => p.Id == rvp.ProductId);
                if (product == null) return null;

                var productThumbnail = ProductThumbnail.FromProduct(product);
                productThumbnail.Name = _contentLocalizationService.GetLocalizedProperty(
                    nameof(Product), product.Id, nameof(product.Name), product.Name);
                productThumbnail.ThumbnailUrl = _mediaService.GetThumbnailUrl(product.ThumbnailImage);
                productThumbnail.CalculatedProductPrice = _productPricingService.CalculateProductPrice(product);

                return new RecentlyViewedProductVm
                {
                    Id = rvp.Id,
                    ProductId = rvp.ProductId,
                    Product = productThumbnail,
                    LatestViewedOn = rvp.LatestViewedOn
                };
            })
            .Where(x => x != null)
            .ToList();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Record([FromBody] long productId)
        {
            var user = await _workContext.GetCurrentUser();
            
            var product = await _productRepository.Query()
                .FirstOrDefaultAsync(x => x.Id == productId && !x.IsDeleted);
            
            if (product == null)
            {
                return NotFound(new { error = "Product not found" });
            }

            var recentlyViewedProduct = await _recentlyViewedProductRepository.Query()
                .FirstOrDefaultAsync(x => x.ProductId == productId && x.UserId == user.Id);

            if (recentlyViewedProduct == null)
            {
                recentlyViewedProduct = new RecentlyViewedProduct
                {
                    UserId = user.Id,
                    ProductId = productId,
                    LatestViewedOn = System.DateTimeOffset.Now
                };

                _recentlyViewedProductRepository.Add(recentlyViewedProduct);
                
                EnforceMaxRecentlyViewedLimit(user.Id);
            }
            else
            {
                recentlyViewedProduct.LatestViewedOn = System.DateTimeOffset.Now;
            }

            await _recentlyViewedProductRepository.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Clear()
        {
            var user = await _workContext.GetCurrentUser();
            
            var recentlyViewedProducts = await _recentlyViewedProductRepository.Query()
                .Where(x => x.UserId == user.Id)
                .ToListAsync();

            foreach (var item in recentlyViewedProducts)
            {
                _recentlyViewedProductRepository.Remove(item);
            }

            await _recentlyViewedProductRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var user = await _workContext.GetCurrentUser();
            
            var recentlyViewedProduct = await _recentlyViewedProductRepository.Query()
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

            if (recentlyViewedProduct == null)
            {
                return NotFound(new { error = "Recently viewed product not found" });
            }

            _recentlyViewedProductRepository.Remove(recentlyViewedProduct);
            await _recentlyViewedProductRepository.SaveChangesAsync();

            return NoContent();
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
