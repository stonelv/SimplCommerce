using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using Xunit;

namespace SimplCommerce.Module.Catalog.Tests.Serialization
{
    public class JsonSerializationTests
    {
        private readonly JsonSerializerSettings _camelCaseSettings;

        public JsonSerializationTests()
        {
            _camelCaseSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Formatting = Formatting.None
            };
        }

        [Fact]
        public void ProductTranslationForm_SerializesToCamelCase()
        {
            // Arrange
            var model = new ProductTranslationForm
            {
                DefaultCultureName = "Default Name",
                Name = "Translated Name",
                ShortDescription = "Short Desc",
                Description = "Long Description",
                Specification = "Specs",
                MetaTitle = "SEO Title",
                MetaKeywords = "keywords, seo",
                MetaDescription = "SEO Description"
            };

            // Act
            var json = JsonConvert.SerializeObject(model, _camelCaseSettings);

            // Assert - Verify that PascalCase properties are serialized as camelCase
            Assert.Contains("\"defaultCultureName\"", json);
            Assert.Contains("\"name\"", json);
            Assert.Contains("\"shortDescription\"", json);
            Assert.Contains("\"description\"", json);
            Assert.Contains("\"specification\"", json);
            Assert.Contains("\"metaTitle\"", json);
            Assert.Contains("\"metaKeywords\"", json);
            Assert.Contains("\"metaDescription\"", json);

            Assert.DoesNotContain("\"DefaultCultureName\"", json);
            Assert.DoesNotContain("\"Name\"", json);
            Assert.DoesNotContain("\"ShortDescription\"", json);
            Assert.DoesNotContain("\"Description\"", json);
            Assert.DoesNotContain("\"Specification\"", json);
            Assert.DoesNotContain("\"MetaTitle\"", json);
            Assert.DoesNotContain("\"MetaKeywords\"", json);
            Assert.DoesNotContain("\"MetaDescription\"", json);
        }

        [Fact]
        public void ProductTranslationForm_DeserializesFromCamelCase()
        {
            // Arrange - Simulating the JSON that would be sent from frontend (camelCase)
            var json = @"
            {
                ""defaultCultureName"": ""Default Name"",
                ""name"": ""Translated Name"",
                ""shortDescription"": ""Short Desc"",
                ""description"": ""Long Description"",
                ""specification"": ""Specs"",
                ""metaTitle"": ""SEO Title"",
                ""metaKeywords"": ""keywords, seo"",
                ""metaDescription"": ""SEO Description""
            }";

            // Act
            var model = JsonConvert.DeserializeObject<ProductTranslationForm>(json, _camelCaseSettings);

            // Assert
            Assert.Equal("Default Name", model.DefaultCultureName);
            Assert.Equal("Translated Name", model.Name);
            Assert.Equal("Short Desc", model.ShortDescription);
            Assert.Equal("Long Description", model.Description);
            Assert.Equal("Specs", model.Specification);
            Assert.Equal("SEO Title", model.MetaTitle);
            Assert.Equal("keywords, seo", model.MetaKeywords);
            Assert.Equal("SEO Description", model.MetaDescription);
        }

        [Fact]
        public void VerifyFieldNameMapping_MatchesFrontendBindings()
        {
            var model = new ProductTranslationForm
            {
                DefaultCultureName = "Test",
                Name = "Test",
                ShortDescription = "Test",
                Description = "Test",
                Specification = "Test",
                MetaTitle = "Test",
                MetaKeywords = "Test",
                MetaDescription = "Test"
            };

            var json = JsonConvert.SerializeObject(model, _camelCaseSettings);

            var frontendFieldMappings = new[]
            {
                new { Backend = nameof(ProductTranslationForm.DefaultCultureName), Frontend = "defaultCultureName" },
                new { Backend = nameof(ProductTranslationForm.Name), Frontend = "name" },
                new { Backend = nameof(ProductTranslationForm.ShortDescription), Frontend = "shortDescription" },
                new { Backend = nameof(ProductTranslationForm.Description), Frontend = "description" },
                new { Backend = nameof(ProductTranslationForm.Specification), Frontend = "specification" },
                new { Backend = nameof(ProductTranslationForm.MetaTitle), Frontend = "metaTitle" },
                new { Backend = nameof(ProductTranslationForm.MetaKeywords), Frontend = "metaKeywords" },
                new { Backend = nameof(ProductTranslationForm.MetaDescription), Frontend = "metaDescription" }
            };

            foreach (var mapping in frontendFieldMappings)
            {
                Assert.Contains($"\"{mapping.Frontend}\"", json);
            }
        }
    }
}
