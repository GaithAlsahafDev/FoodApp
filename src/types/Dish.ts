// src/types/Dish.ts

export interface Dish {
  id: number;
  name: string;
  description: string;
  category: string;
  price: number;
  imageUrl: string | null;
  isAvailable: boolean;
  ingredients: string[];
}

  