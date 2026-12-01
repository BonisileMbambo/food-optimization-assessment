
import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  OptimizationService,
  OptimizationResult
} from './optimization.service';

interface Ingredient {
  name: string;
  quantity: number;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {

  protected readonly title = signal('Food Optimizer');

  ingredients: Ingredient[] = [
    { name: 'Cucumber', quantity: 2 },
    { name: 'Olives', quantity: 2 },
    { name: 'Lettuce', quantity: 3 },
    { name: 'Meat', quantity: 6 },
    { name: 'Tomato', quantity: 6 },
    { name: 'Cheese', quantity: 8 },
    { name: 'Dough', quantity: 10 }
  ];

  result: OptimizationResult | null = null;
  loading = false;
  errorMessage = '';

  constructor(
    private optimizationService: OptimizationService
  ) {}

  updateQuantity(index: number, value: number): void {
    const quantity = Number(value);

    this.ingredients[index].quantity =
      Number.isFinite(quantity) ? Math.max(0, quantity) : 0;

    this.result = null;
    this.errorMessage = '';
  }

  optimize(): void {
    this.loading = true;
    this.errorMessage = '';
    this.result = null;

    this.optimizationService
      .optimize(this.ingredients)
      .subscribe({
        next: (response) => {
          this.result = response;
          this.loading = false;
        },
        error: (error) => {
          console.error('Optimization failed:', error);

          this.errorMessage =
            error.error?.message ??
            'Unable to optimize recipes. Please check that the API is running.';

          this.loading = false;
        }
      });
  }

}
