using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Localization;
using SimplCommerce.Module.Catalog.Areas.Catalog.Controllers;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using Xunit;

namespace SimplCommerce.Module.Catalog.Tests.Controllers
{
    public class ProductTranslationApiControllerTests
    {
        private readonly Mock<IRepository<Product>> _productRepositoryMock;
        private readonly Mock<IRepository<LocalizedContentProperty>> _localizedContentPropertyRepositoryMock;
        private readonly ProductTranslationApiController _controller;

        public ProductTranslationApiControllerTests()
        {
            _productRepositoryMock = new Mock<IRepository<Product>>();
            _localizedContentPropertyRepositoryMock = new Mock<IRepository<LocalizedContentProperty>>();
            _controller = new ProductTranslationApiController(
                _productRepositoryMock.Object,
                _localizedContentPropertyRepositoryMock.Object);
        }

        [Fact]
        public async Task Get_WithExistingProduct_ReturnsOkResultWithAllFields()
        {
            // Arrange
            var productId = 1L;
            var culture = "fr-FR";
            var product = new Product
            {
                Id = productId,
                Name = "Default Product Name",
                MetaTitle = "Default Meta Title",
                MetaKeywords = "Default Meta Keywords",
                MetaDescription = "Default Meta Description"
            };

            var localizedProperties = new List<LocalizedContentProperty>
            {
                new() { EntityId = productId, EntityType = "Product", CultureId = culture, ProperyName = nameof(Product.Name), Value = "Nom du produit en français" },
                new() { EntityId = productId, EntityType = "Product", CultureId = culture, ProperyName = nameof(Product.ShortDescription), Value = "Description courte en français" },
                new() { EntityId = productId, EntityType = "Product", CultureId = culture, ProperyName = nameof(Product.Description), Value = "Description détaillée en français" },
                new() { EntityId = productId, EntityType = "Product", CultureId = culture, ProperyName = nameof(Product.Specification), Value = "Spécifications en français" },
                new() { EntityId = productId, EntityType = "Product", CultureId = culture, ProperyName = nameof(Product.MetaTitle), Value = "Meta Title en français" },
                new() { EntityId = productId, EntityType = "Product", CultureId = culture, ProperyName = nameof(Product.MetaKeywords), Value = "Meta Keywords en français" },
                new() { EntityId = productId, EntityType = "Product", CultureId = culture, ProperyName = nameof(Product.MetaDescription), Value = "Meta Description en français" }
            }.AsQueryable();

            _productRepositoryMock.Setup(r => r.Query()).Returns(new List<Product> { product }.AsQueryable());
            _localizedContentPropertyRepositoryMock.Setup(r => r.Query()).Returns(localizedProperties);

            // Act
            var result = await _controller.Get(productId, culture);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var model = Assert.IsType<ProductTranslationForm>(okResult.Value);

            Assert.Equal("Default Product Name", model.DefaultCultureName);
            Assert.Equal("Nom du produit en français", model.Name);
            Assert.Equal("Description courte en français", model.ShortDescription);
            Assert.Equal("Description détaillée en français", model.Description);
            Assert.Equal("Spécifications en français", model.Specification);
            Assert.Equal("Meta Title en français", model.MetaTitle);
            Assert.Equal("Meta Keywords en français", model.MetaKeywords);
            Assert.Equal("Meta Description en français", model.MetaDescription);
        }

        [Fact]
        public async Task Get_WithNonExistingProduct_ReturnsNotFound()
        {
            // Arrange
            var productId = 999L;
            var culture = "fr-FR";

            _productRepositoryMock.Setup(r => r.Query()).Returns(new List<Product>().AsQueryable());

            // Act
            var result = await _controller.Get(productId, culture);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Put_WithValidModel_SavesAllFieldsIncludingMetaFields()
        {
            // Arrange
            var productId = 1L;
            var culture = "fr-FR";
            var product = new Product { Id = productId, Name = "Default Product" };

            var localizedProperties = new List<LocalizedContentProperty>().AsQueryable();
            var addedProperties = new List<LocalizedContentProperty>();

            _productRepositoryMock.Setup(r => r.Query()).Returns(new List<Product> { product }.AsQueryable());
            _localizedContentPropertyRepositoryMock.Setup(r => r.Query()).Returns(localizedProperties);
            _localizedContentPropertyRepositoryMock.Setup(r => r.Add(It.IsAny<LocalizedContentProperty>()))
                .Callback<LocalizedContentProperty>(p => addedProperties.Add(p));
            _localizedContentPropertyRepositoryMock.Setup(r => r.SaveChangesAsync())
                .ReturnsAsync(1);

            var model = new ProductTranslationForm
            {
                Name = "Nom français",
                ShortDescription = "Courte description",
                Description = "Description détaillée",
                Specification = "Spécifications",
                MetaTitle = "Titre SEO français",
                MetaKeywords = "mots-clés, français",
                MetaDescription = "Description SEO en français"
            };

            // Act
            var result = await _controller.Put(productId, culture, model);

            // Assert
            Assert.IsType<AcceptedResult>(result);
            _localizedContentPropertyRepositoryMock.Verify(r => r.Add(It.IsAny<LocalizedContentProperty>()), Times.Exactly(7));

            Assert.Contains(addedProperties, p => p.ProperyName == nameof(Product.Name) && p.Value == "Nom français");
            Assert.Contains(addedProperties, p => p.ProperyName == nameof(Product.ShortDescription) && p.Value == "Courte description");
            Assert.Contains(addedProperties, p => p.ProperyName == nameof(Product.Description) && p.Value == "Description détaillée");
            Assert.Contains(addedProperties, p => p.ProperyName == nameof(Product.Specification) && p.Value == "Spécifications");
            Assert.Contains(addedProperties, p => p.ProperyName == nameof(Product.MetaTitle) && p.Value == "Titre SEO français");
            Assert.Contains(addedProperties, p => p.ProperyName == nameof(Product.MetaKeywords) && p.Value == "mots-clés, français");
            Assert.Contains(addedProperties, p => p.ProperyName == nameof(Product.MetaDescription) && p.Value == "Description SEO en français");
        }

        [Fact]
        public async Task Put_WithNonExistingProduct_ReturnsNotFound()
        {
            // Arrange
            var productId = 999L;
            var culture = "fr-FR";

            _productRepositoryMock.Setup(r => r.Query()).Returns(new List<Product>().AsQueryable());

            var model = new ProductTranslationForm { Name = "Test" };

            // Act
            var result = await _controller.Put(productId, culture, model);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
