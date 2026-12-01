
using FoodOptimizer.Api.Models;
using FoodOptimizer.Api.Services;

namespace FoodOptimizer.Tests;

public class OptimizationTests
{
    private readonly OptimizationService _service = new();

    [Fact]
    public void Optimize_WithAssessmentIngredients_ShouldFeed12People()
    {
        // Arrange
        var request = new OptimizationRequest
        {
            Ingredients = new List<Ingredient>
            {
                new() { Name = "Cucumber", Quantity = 2 },
                new() { Name = "Olives", Quantity = 2 },
                new() { Name = "Lettuce", Quantity = 3 },
                new() { Name = "Meat", Quantity = 6 },
                new() { Name = "Tomato", Quantity = 6 },
                new() { Name = "Cheese", Quantity = 8 },
                new() { Name = "Dough", Quantity = 10 }
            }
        };

        // Act
        var result = _service.Optimize(request);

        // Assert
        Assert.Equal(12, result.TotalPeopleFed);

        Assert.Equal(2, result.RecipeQuantities["Burger"]);
        Assert.Equal(0, result.RecipeQuantities["Pie"]);
        Assert.Equal(2, result.RecipeQuantities["Sandwich"]);
        Assert.Equal(0, result.RecipeQuantities["Pasta"]);
        Assert.Equal(0, result.RecipeQuantities["Salad"]);
        Assert.Equal(2, result.RecipeQuantities["Pizza"]);

        Assert.Equal(8, result.IngredientsUsed["Cheese"]);
        Assert.Equal(10, result.IngredientsUsed["Dough"]);
    }

    [Fact]
    public void Optimize_WithZeroIngredients_ShouldFeedZeroPeople()
    {
        // Arrange
        var request = new OptimizationRequest
        {
            Ingredients = new List<Ingredient>
            {
                new() { Name = "Cucumber", Quantity = 0 },
                new() { Name = "Meat", Quantity = 0 },
                new() { Name = "Dough", Quantity = 0 }
            }
        };

        // Act
        var result = _service.Optimize(request);

        // Assert
        Assert.Equal(0, result.TotalPeopleFed);

        Assert.All(
            result.RecipeQuantities.Values,
            quantity => Assert.Equal(0, quantity));
    }

    [Fact]
    public void Optimize_WithNegativeQuantity_ShouldThrowException()
    {
        // Arrange
        var request = new OptimizationRequest
        {
            Ingredients = new List<Ingredient>
            {
                new() { Name = "Meat", Quantity = -1 }
            }
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => _service.Optimize(request));
    }

    [Fact]
    public void Optimize_WithDuplicateIngredientNames_ShouldThrowException()
    {
        // Arrange
        var request = new OptimizationRequest
        {
            Ingredients = new List<Ingredient>
            {
                new() { Name = "Meat", Quantity = 3 },
                new() { Name = "meat", Quantity = 2 }
            }
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => _service.Optimize(request));
    }

    [Fact]
    public void Optimize_WithEmptyInventory_ShouldFeedZeroPeople()
    {
        // Arrange
        var request = new OptimizationRequest();

        // Act
        var result = _service.Optimize(request);

        // Assert
        Assert.Equal(0, result.TotalPeopleFed);
        Assert.Empty(result.IngredientsUsed);
        Assert.Empty(result.RemainingIngredients);
    }

[Fact]
public void Optimize_WithLowercaseIngredientNames_ShouldFeedFourPeople()
{
    var request = new OptimizationRequest
    {
        Ingredients = new List<Ingredient>
        {
            new() { Name = "dough", Quantity = 3 },
            new() { Name = "tomato", Quantity = 2 },
            new() { Name = "cheese", Quantity = 3 },
            new() { Name = "olives", Quantity = 1 }
        }
    };

    var result = _service.Optimize(request);

    Assert.Equal(4, result.TotalPeopleFed);
    Assert.Equal(1, result.RecipeQuantities["Pizza"]);
}

[Fact]
public void Optimize_WithOnlyDough_ShouldFeedZeroPeople()
{
    var request = new OptimizationRequest
    {
        Ingredients = new List<Ingredient>
        {
            new() { Name = "Dough", Quantity = 10 }
        }
    };

    var result = _service.Optimize(request);

    Assert.Equal(0, result.TotalPeopleFed);
    Assert.Equal(10, result.RemainingIngredients["Dough"]);
}

[Fact]
public void Optimize_ShouldNeverUseMoreIngredientsThanAvailable()
{
    var request = new OptimizationRequest
    {
        Ingredients = new List<Ingredient>
        {
            new() { Name = "Cucumber", Quantity = 2 },
            new() { Name = "Olives", Quantity = 2 },
            new() { Name = "Lettuce", Quantity = 3 },
            new() { Name = "Meat", Quantity = 6 },
            new() { Name = "Tomato", Quantity = 6 },
            new() { Name = "Cheese", Quantity = 8 },
            new() { Name = "Dough", Quantity = 10 }
        }
    };

    var result = _service.Optimize(request);

    foreach (var ingredient in request.Ingredients)
    {
        Assert.True(
            result.IngredientsUsed[ingredient.Name] <= ingredient.Quantity);

        Assert.Equal(
            ingredient.Quantity,
            result.IngredientsUsed[ingredient.Name] +
            result.RemainingIngredients[ingredient.Name]);
    }
}

[Fact]
public void Optimize_WithBlankIngredientName_ShouldThrowException()
{
    var request = new OptimizationRequest
    {
        Ingredients = new List<Ingredient>
        {
            new() { Name = " ", Quantity = 2 }
        }
    };

    Assert.Throws<ArgumentException>(
        () => _service.Optimize(request));
}

}
