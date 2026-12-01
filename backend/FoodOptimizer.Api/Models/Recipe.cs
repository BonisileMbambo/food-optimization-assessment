using System;

namespace FoodOptimizer.Api.Models;

public class Recipe
{
  public string Name { get; set; } = string.Empty;

    public Dictionary<string, int> Ingredients { get; set; } = new();

    public int PeopleFed { get; set; }
}
