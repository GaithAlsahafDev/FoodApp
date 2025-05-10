// src/data/dummyDishes.ts

import { Dish } from "../types/Dish";


export const dummyDishes: Dish[] = [
  {
    id: 1,
    name: "Margherita",
    description: "Classic cheese and tomato pizza.",
    category: "Pizza",
    price: 8.99,
    imageUrl: "../assets/Margherita.png",
    isAvailable: true,
    ingredients: ["Tomato Sauce", "Mozzarella"]
  },
  {
    id: 2,
    name: "Veggie Delight",
    description: "Loaded with fresh veggies.",
    category: "Pizza",
    price: 9.49,
    imageUrl: "https://via.placeholder.com/150",
    isAvailable: true,
    ingredients: ["Tomato Sauce", "Mozzarella", "Vegetables"]
  },
  {
    id: 3,
    name: "BBQ Chicken",
    description: "Chicken pieces with BBQ sauce.",
    category: "Pizza",
    price: 10.99,
    imageUrl: "https://via.placeholder.com/150",
    isAvailable: true,
    ingredients: ["BBQ Sauce", "Chicken", "Mozzarella"]
  }
];
