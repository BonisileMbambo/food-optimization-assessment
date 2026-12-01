using System;

namespace FoodOptimizer.Api.Models;

public class OptimizationRequest
{
  public List<Ingredient> Ingredients { get; set; } = new();
}
