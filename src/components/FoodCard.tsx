// src/components/FoodCard.tsx

import { useCart } from "../contexts/CartContext";
import { Dish } from "../types/Dish";

interface FoodCardProps {
  dish: Dish;
}

const FoodCard = ({ dish }: FoodCardProps) => {
  const { addToCart } = useCart();

  return (
    <div className="border rounded p-4 flex flex-col items-center shadow hover:shadow-lg transition">
      <img
        src={dish.imageUrl?.toString()}
        alt={dish.name}
        className="w-full h-40 object-cover rounded mb-4"
      />
      <h2 className="text-lg font-bold">{dish.name}</h2>
      <p className="text-gray-600 mb-2">€{dish.price.toFixed(2)}</p>
      <button
        disabled={!dish.isAvailable}
        onClick={() => addToCart(dish)}
        className={`px-4 py-2 rounded ${
          dish.isAvailable
            ? "bg-green-600 hover:bg-green-500 text-white"
            : "bg-gray-400 text-gray-700 cursor-not-allowed"
        }`}
      >
        {dish.isAvailable ? "Add to Cart" : "Not Available"}
      </button>
    </div>
  );
};

export default FoodCard;
