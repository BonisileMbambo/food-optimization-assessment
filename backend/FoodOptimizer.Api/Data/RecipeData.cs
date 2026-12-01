using System;
using FoodOptimizer.Api.Models;
namespace FoodOptimizer.Api.Data;

public static class RecipeData
{
 public static List<Recipe> GetRecipes()
    {
        return new List<Recipe>
        {
            new()
            {
                Name = "Burger",
                PeopleFed = 1,
                Ingredients = new Dictionary<string, int>
                {
                    ["Meat"] = 1,
                    ["Lettuce"] = 1,
                    ["Tomato"] = 1,
                    ["Cheese"] = 1,
                    ["Dough"] = 1
                }
            },
            new()
            {
                Name = "Pie",
                PeopleFed = 1,
                Ingredients = new Dictionary<string, int>
                {
                    ["Dough"] = 2,
                    ["Meat"] = 2
                }
            },
            new()
            {
                Name = "Sandwich",
                PeopleFed = 1,
                Ingredients = new Dictionary<string, int>
                {
                    ["Dough"] = 1,
                    ["Cucumber"] = 1
                }
            },
            new()
            {
                Name = "Pasta",
                PeopleFed = 2,
                Ingredients = new Dictionary<string, int>
                {
                    ["Dough"] = 2,
                    ["Tomato"] = 1,
                    ["Cheese"] = 2,
                    ["Meat"] = 1
                }
            },
            new()
            {
                Name = "Salad",
                PeopleFed = 3,
                Ingredients = new Dictionary<string, int>
                {
                    ["Lettuce"] = 2,
                    ["Tomato"] = 2,
                    ["Cucumber"] = 1,
                    ["Cheese"] = 2,
                    ["Olives"] = 1
                }
            },
            new()
            {
                Name = "Pizza",
                PeopleFed = 4,
                Ingredients = new Dictionary<string, int>
                {
                    ["Dough"] = 3,
                    ["Tomato"] = 2,
                    ["Cheese"] = 3,
                    ["Olives"] = 1
                }
            }
        };
    }
}
