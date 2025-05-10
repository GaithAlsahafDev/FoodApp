// src/pages/CheckoutPage.tsx

import { useState } from "react";
import { useCart } from "../contexts/CartContext";
import { useNavigate } from "react-router-dom";

const CheckoutPage = () => {
  const { items } = useCart();
  const navigate = useNavigate();

  const [type, setType] = useState<"EatHere" | "Takeaway" | "">("");
  const [note, setNote] = useState("");

  const handleSubmit = async () => {
    if (!type) {
      alert("Please select order type (EatHere or Takeaway)");
      return;
    }

    const requestBody = {
      dishes: items.map((item) => ({
        dishId: item.dishId,
        quantity: item.quantity,
      })),
      type,
      note: note || undefined,
    };

    try {
      const response = await fetch("https://localhost:7009/api/orders/quote", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(requestBody),
      });

      if (!response.ok) throw new Error("Failed to send order.");

      alert("Order submitted successfully!");
      navigate("/");
    } catch (error) {
      console.error("Error submitting order:", error);
      alert("There was a problem with your order.");
    }
  };

  return (
    <div className="p-6 max-w-2xl mx-auto">
      <h1 className="text-2xl font-bold mb-4">Checkout</h1>

      <div className="mb-6">
        <h2 className="text-lg font-semibold mb-2">Your Dishes</h2>
        <ul className="list-disc pl-5 space-y-1">
          {items.map((item) => (
            <li key={item.dishId}>
              {item.name} × {item.quantity} (€{item.price.toFixed(2)} each)
            </li>
          ))}
        </ul>
      </div>

      <div className="mb-4">
        <label className="block font-semibold mb-1">Order Type</label>
        <select
          className="w-full border rounded p-2"
          value={type}
          onChange={(e) => setType(e.target.value as "EatHere" | "Takeaway")}
        >
          <option value="">-- Select --</option>
          <option value="EatHere">Eat Here</option>
          <option value="Takeaway">Takeaway</option>
        </select>
      </div>

      <div className="mb-4">
        <label className="block font-semibold mb-1">Note (Optional)</label>
        <textarea
          className="w-full border rounded p-2"
          rows={3}
          placeholder="Any notes for the kitchen?"
          value={note}
          onChange={(e) => setNote(e.target.value)}
        ></textarea>
      </div>

      <button
        onClick={handleSubmit}
        className="bg-green-600 text-white px-4 py-2 rounded hover:bg-green-700"
      >
        Submit Order
      </button>
    </div>
  );
};

export default CheckoutPage;
