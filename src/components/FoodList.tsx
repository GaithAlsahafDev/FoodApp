import { useEffect, useState } from "react";
import FoodCard from "./FoodCard";
import { Dish } from "../types/Dish";
import LoadingSpinner from "./LoadingSpinner";

type GroupedDishes = {
  category: string;
  dishes: Dish[];
};

const getCategoryEmoji = (category: string): string => {
  switch (category.toLowerCase()) {
    case "pizza":
      return "🍕";
    case "burgers":
      return "🍔";
    case "salads":
      return "🥗";
    case "pasta":
      return "🍝";
    case "sides":
      return "🍟";
    case "drinks":
      return "🧃";
    default:
      return "🍽️";
  }
};

const FoodList = () => {
  const [groupedDishes, setGroupedDishes] = useState<GroupedDishes[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchDishes = async () => {
      try {
        const response = await fetch("/api/dishes");

        if (!response.ok) {
          throw new Error(`HTTP error! Status: ${response.status}`);
        }

        const data: Dish[] = await response.json();

        const groups: Record<string, Dish[]> = {};
        data.forEach((dish) => {
          if (!groups[dish.category]) {
            groups[dish.category] = [];
          }
          groups[dish.category].push(dish);
        });

        const groupedArray: GroupedDishes[] = Object.entries(groups).map(
          ([category, dishes]) => ({ category, dishes })
        );

        setGroupedDishes(groupedArray);
      } catch (error) {
        console.error("Failed to fetch dishes:", error);
      } finally {
        setLoading(false);
      }
    };

    fetchDishes();
  }, []);

  if (loading) {
    return <LoadingSpinner />;
  }

  return (
    <div className="p-6 space-y-14">
      {groupedDishes.map((group) => (
        <div
          key={group.category}
          className="border border-gray-200 rounded-3xl shadow-md p-6 backdrop-blur-sm bg-opacity-0"
        >
          <h2 className="text-4xl font-extrabold text-gray-800 mb-8 border-b-2 border-blue-200 pb-3 flex items-center gap-3">
            <span className="text-5xl">{getCategoryEmoji(group.category)}</span>
            {group.category}
          </h2>

          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-8">
            {group.dishes.map((dish) => (
              <FoodCard key={dish.id} dish={dish} />
            ))}
          </div>
        </div>
      ))}
    </div>
  );
};

export default FoodList;
