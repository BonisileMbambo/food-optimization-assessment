using System;

namespace FoodOptimizer.Api.Models;

public class OptimizationResult
{
 public int TotalPeopleFed { get; set; }

    public Dictionary<string, int> RecipeQuantities { get; set; } = new();

    public Dictionary<string, int> IngredientsUsed { get; set; } = new();

    public Dictionary<string, int> RemainingIngredients { get; set; } = new();
}
