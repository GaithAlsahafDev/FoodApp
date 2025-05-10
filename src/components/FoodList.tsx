// src/components/FoodList.tsx

import { useEffect, useState } from "react";
import FoodCard from "./FoodCard";
import { Dish } from "../types/Dish";

const FoodList = () => {
  const [dishes, setDishes] = useState<Dish[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchDishes = async () => {
      try {
        const response = await fetch("https://localhost:7148/api/dishes");

        if (!response.ok) {
          throw new Error(`HTTP error! Status: ${response.status}`);
        }

        const data = await response.json();
        setDishes(data);
      } catch (error) {
        console.error("❌ Failed to fetch dishes:", error);
      } finally {
        setLoading(false);
      }
    };

    fetchDishes();
  }, []);

  if (loading) {
    return <div className="text-center mt-8">Loading dishes...</div>;
  }

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-6 p-4">
      {dishes.map((dish) => (
        <FoodCard key={dish.id} dish={dish} />
      ))}
    </div>
  );
};

export default FoodList;
