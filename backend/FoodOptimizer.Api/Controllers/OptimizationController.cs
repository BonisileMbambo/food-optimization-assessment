using System;
using FoodOptimizer.Api.Data;
using FoodOptimizer.Api.Models;
using FoodOptimizer.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace FoodOptimizer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OptimizationController : ControllerBase
{
    private readonly IOptimizationService _optimizationService;

    public OptimizationController(
        IOptimizationService optimizationService)
    {
        _optimizationService = optimizationService;
    }

    // GET: api/optimization/recipes
    [HttpGet("recipes")]
    public IActionResult GetRecipes()
    {
        var recipes = RecipeData.GetRecipes();

        return Ok(recipes);
    }

    // POST: api/optimization/solve
    [HttpPost("solve")]
    public IActionResult Optimize(
        [FromBody] OptimizationRequest request)
    {
        try
        {
            var result = _optimizationService.Optimize(request);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}
