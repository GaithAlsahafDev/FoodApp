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

      {dish.ingredients && dish.ingredients.length > 0 && (
        <div className="flex flex-wrap justify-center gap-2 mb-3">
          {dish.ingredients.map((ingredient, index) => (
            <span
              key={index}
              className="bg-gray-200 text-gray-800 text-xs font-medium px-2 py-1 rounded-full"
            >
              {ingredient}
            </span>
          ))}
        </div>
      )}

      <button
        disabled={!dish.isAvailable}
        onClick={() => addToCart(dish)}
        className={`px-4 py-2 rounded ${
          dish.isAvailable
            ? "bg-blue-600 hover:bg-blue-500 text-white"
            : "bg-gray-400 text-gray-700 cursor-not-allowed"
        }`}
      >
        {dish.isAvailable ? "Add to Cart" : "Not Available"}
      </button>
    </div>
  );
};

export default FoodCard;
