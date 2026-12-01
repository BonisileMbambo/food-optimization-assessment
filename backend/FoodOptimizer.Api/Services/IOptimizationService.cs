using System;
using FoodOptimizer.Api.Models;
namespace FoodOptimizer.Api.Services;

public interface IOptimizationService
{
 OptimizationResult Optimize(OptimizationRequest request);
}
