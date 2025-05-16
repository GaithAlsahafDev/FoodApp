import { useState } from "react";
import { useCart } from "../contexts/CartContext";
import { useNavigate } from "react-router-dom";
import LoadingSpinner from "../components/LoadingSpinner";

const CartPage = () => {
  const {
    items,
    increaseQuantity,
    decreaseQuantity,
    removeFromCart,
    getTotalPrice,
  } = useCart();

  const [note, setNote] = useState("");
  const [orderType, setOrderType] = useState("");
  const [showError, setShowError] = useState(false);
  const [loading, setLoading] = useState(false);

  const navigate = useNavigate();

  const handleCheckout = async (e: React.MouseEvent) => {
    e.preventDefault();

    if (!orderType) {
      setShowError(true);
      return;
    }

    setShowError(false);
    setLoading(true);

    try {
      const requestBody = {
        dishes: items.map((item) => ({
          dishId: item.dishId,
          quantity: item.quantity,
        })),
        type: orderType.replace(" ", ""),
        note: note.trim(),
      };

      const response = await fetch("/api/orders/quote", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(requestBody),
      });

      if (!response.ok) {
        throw new Error("Failed to create quote.");
      }

      const quote = await response.json();
      navigate("/checkout", { state: { quote } });
    } catch (error) {
      console.error("Checkout error:", error);
      alert("Something went wrong while creating the quote.");
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="text-center">
          <LoadingSpinner />
          <p className="mt-4 text-gray-700 text-lg font-medium">Preparing your order...</p>
        </div>
      </div>
    );
  }

  if (items.length === 0) {
    return (
      <div className="text-center mt-10">
        <h2 className="text-2xl font-bold mb-4">Your Cart is Empty</h2>
        <a href="/" className="text-blue-600 hover:underline">
          Go back to Menu
        </a>
      </div>
    );
  }

  return (
    <div className="p-8">
      <h2 className="text-3xl font-bold mb-6">Your Cart</h2>

      <div className="space-y-6">
        {items.map((item) => (
          <div
            key={item.dishId}
            className="flex justify-between items-center border-b pb-4"
          >
            <div className="flex items-center space-x-4">
              <img
                src={item.imageUrl || "/images/placeholder.png"}
                alt={item.name}
                className="w-16 h-16 object-cover rounded"
              />
              <div>
                <h3 className="font-semibold">{item.name}</h3>
                <p className="text-sm text-gray-600">
                  €{item.price.toFixed(2)} each
                </p>
              </div>
            </div>

            <div className="flex items-center space-x-2">
              <button
                onClick={() => decreaseQuantity(item.dishId)}
                className="px-2 py-1 bg-gray-300 rounded hover:bg-gray-400"
              >
                -
              </button>
              <span>{item.quantity}</span>
              <button
                onClick={() => increaseQuantity(item.dishId)}
                className="px-2 py-1 bg-gray-300 rounded hover:bg-gray-400"
              >
                +
              </button>
            </div>

            <div className="font-semibold">
              €{(item.price * item.quantity).toFixed(2)}
            </div>

            <button
              onClick={() => removeFromCart(item.dishId)}
              className="text-red-600 hover:underline"
            >
              Remove
            </button>
          </div>
        ))}
      </div>

      <div className="mt-10 mb-2">
        <h3 className="text-xl font-semibold">Order Preferences</h3>
        <p className="text-sm text-gray-600">
          Please select your order type and optionally leave a note.
        </p>
      </div>

      <div className="mt-4">
        <label className="block font-semibold mb-2">
          Order Type <span className="text-red-500">*</span>
        </label>
        <select
          value={orderType}
          onChange={(e) => setOrderType(e.target.value)}
          className="w-full border rounded px-3 py-2"
        >
          <option value="">-- Select --</option>
          <option value="Eat Here">Eat Here</option>
          <option value="Takeaway">Takeaway</option>
        </select>
        {showError && (
          <p className="text-red-600 text-sm mt-1">
            Please select an order type.
          </p>
        )}
      </div>

      <div className="mt-4">
        <label className="block font-semibold mb-2">Note (optional)</label>
        <textarea
          value={note}
          onChange={(e) => setNote(e.target.value.slice(0, 250))}
          placeholder="Add any special instructions (max 250 characters)"
          className="w-full border rounded px-3 py-2 resize-none"
          rows={3}
        />
        <div className="text-sm text-gray-500 mt-1">
          {note.length}/250 characters
        </div>
      </div>

      <div className="text-right font-bold text-xl mt-8">
        Total: €{getTotalPrice().toFixed(2)}
      </div>

      <div className="text-right mt-4">
        <button
          onClick={handleCheckout}
          className="inline-block bg-blue-600 text-white px-6 py-2 rounded hover:bg-blue-500"
        >
          Proceed to Checkout
        </button>
      </div>
    </div>
  );
};

export default CartPage;
