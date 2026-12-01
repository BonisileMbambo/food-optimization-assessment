
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Ingredient {
  name: string;
  quantity: number;
}

export interface OptimizationResult {
  totalPeopleFed: number;
  recipeQuantities: { [recipe: string]: number };
  ingredientsUsed: { [ingredient: string]: number };
  remainingIngredients: { [ingredient: string]: number };
}

@Injectable({
  providedIn: 'root'
})
export class OptimizationService {

  private readonly apiUrl = 'http://localhost:5046/api/optimization';

  constructor(private http: HttpClient) {}

  optimize(ingredients: Ingredient[]): Observable<OptimizationResult> {
    return this.http.post<OptimizationResult>(
      `${this.apiUrl}/solve`,
      { ingredients }
    );
  }
}
