// src/pages/CartPage.tsx

import { Link } from "react-router-dom";
import { useCart } from "../contexts/CartContext";

const CartPage = () => {
  const {
    items,
    increaseQuantity,
    decreaseQuantity,
    removeFromCart,
    getTotalPrice,
  } = useCart();

  if (items.length === 0) {
    return (
      <div className="text-center mt-10">
        <h2 className="text-2xl font-bold mb-4">Your Cart is Empty</h2>
        <Link to="/" className="text-blue-600 hover:underline">
          Go back to Menu
        </Link>
      </div>
    );
  }

  return (
    <div className="p-8">
      <h2 className="text-3xl font-bold mb-6">Your Cart</h2>

      <div className="space-y-6">
        {items.map((item) => (
          <div
            key={item.dish.id}
            className="flex justify-between items-center border-b pb-4"
          >
            <div className="flex items-center space-x-4">
              <img
                src={item.dish.imageUrl?.toString()}
                alt={item.dish.name}
                className="w-16 h-16 object-cover rounded"
              />
              <div>
                <h3 className="font-semibold">{item.dish.name}</h3>
                <p className="text-sm text-gray-600">
                  €{item.dish.price.toFixed(2)} each
                </p>
              </div>
            </div>

            <div className="flex items-center space-x-2">
              <button
                onClick={() => decreaseQuantity(item.dish.id)}
                className="px-2 py-1 bg-gray-300 rounded hover:bg-gray-400"
              >
                -
              </button>
              <span>{item.quantity}</span>
              <button
                onClick={() => increaseQuantity(item.dish.id)}
                className="px-2 py-1 bg-gray-300 rounded hover:bg-gray-400"
              >
                +
              </button>
            </div>

            <div className="font-semibold">
              €{(item.dish.price * item.quantity).toFixed(2)}
            </div>

            <button
              onClick={() => removeFromCart(item.dish.id)}
              className="text-red-600 hover:underline"
            >
              Remove
            </button>
          </div>
        ))}
      </div>

      <div className="text-right font-bold text-xl mt-8">
        Total: €{getTotalPrice().toFixed(2)}
      </div>

      <div className="text-right mt-4">
        <Link
          to="/checkout"
          className="inline-block bg-green-600 text-white px-6 py-2 rounded hover:bg-green-500"
        >
          Proceed to Checkout
        </Link>
      </div>
    </div>
  );
};

export default CartPage;
