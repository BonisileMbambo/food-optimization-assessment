using System;

using FoodOptimizer.Api.Data;
using FoodOptimizer.Api.Models;
namespace FoodOptimizer.Api.Services;

public class OptimizationService : IOptimizationService
{

    public OptimizationResult Optimize(OptimizationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Ingredients.Any(i => i.Quantity < 0))
        {
            throw new ArgumentException(
                "Ingredient quantities cannot be negative.");
        }

        if (request.Ingredients
            .GroupBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .Any(g => string.IsNullOrWhiteSpace(g.Key) || g.Count() > 1))
        {
            throw new ArgumentException(
                "Ingredient names must be non-empty and unique.");
        }

        var recipes = RecipeData.GetRecipes();

        var available = request.Ingredients.ToDictionary(
            i => i.Name,
            i => i.Quantity,
            StringComparer.OrdinalIgnoreCase);

        var ingredientNames = request.Ingredients
            .Select(i => i.Name)
            .ToList();

        var bestPeopleFed = 0;
        var bestCombination = new int[recipes.Count];

        var currentCombination = new int[recipes.Count];

        Search(0, 0);

        var ingredientsUsed = ingredientNames.ToDictionary(
            name => name,
            _ => 0,
            StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < recipes.Count; i++)
        {
            foreach (var ingredient in recipes[i].Ingredients)
            {
                if (ingredientsUsed.ContainsKey(ingredient.Key))
                {
                    ingredientsUsed[ingredient.Key] +=
                        ingredient.Value * bestCombination[i];
                }
            }
        }

        var remainingIngredients = ingredientNames.ToDictionary(
            name => name,
            name => available[name] - ingredientsUsed[name],
            StringComparer.OrdinalIgnoreCase);

        var recipeQuantities = recipes
            .Select((recipe, index) => new
            {
                recipe.Name,
                Quantity = bestCombination[index]
            })
            .ToDictionary(
                x => x.Name,
                x => x.Quantity);

        return new OptimizationResult
        {
            TotalPeopleFed = bestPeopleFed,
            RecipeQuantities = recipeQuantities,
            IngredientsUsed = ingredientsUsed,
            RemainingIngredients = remainingIngredients
        };

        // Explore every valid combination of recipes.
        void Search(int recipeIndex, int peopleFed)
        {
            // All recipes have been considered.
            if (recipeIndex == recipes.Count)
            {
                if (peopleFed > bestPeopleFed)
                {
                    bestPeopleFed = peopleFed;
                    Array.Copy(
                        currentCombination,
                        bestCombination,
                        recipes.Count);
                }

                return;
            }

            var recipe = recipes[recipeIndex];

            // Find the maximum quantity we can prepare.
            int maxQuantity = int.MaxValue;

            foreach (var ingredient in recipe.Ingredients)
            {
                int remaining = available.TryGetValue(
                    ingredient.Key,
                    out var quantity)
                    ? quantity
                    : 0;

                int possible = remaining / ingredient.Value;

                maxQuantity = Math.Min(maxQuantity, possible);
            }

            // Try larger quantities first.
            for (int quantity = maxQuantity;
                 quantity >= 0;
                 quantity--)
            {
                // Consume ingredients.
                foreach (var ingredient in recipe.Ingredients)
                {
                    available[ingredient.Key] =
                        available.GetValueOrDefault(ingredient.Key) -
                        (ingredient.Value * quantity);
                }

                currentCombination[recipeIndex] = quantity;

                Search(
                    recipeIndex + 1,
                    peopleFed + (quantity * recipe.PeopleFed));

                // Restore ingredients for the next combination.
                foreach (var ingredient in recipe.Ingredients)
                {
                    available[ingredient.Key] =
                        available.GetValueOrDefault(ingredient.Key) +
                        (ingredient.Value * quantity);
                }
            }

            currentCombination[recipeIndex] = 0;
        }
    }
}
