import { useLocation } from "react-router-dom";
import { useState } from "react";
import LoadingSpinner from "../components/LoadingSpinner";

const CheckoutPage = () => {
  const location = useLocation();
  const quote = location.state?.quote;
  const [isLoading, setIsLoading] = useState(false);

  const handlePayment = async () => {
    try {
      setIsLoading(true);

      const response = await fetch(`/api/orders/payment/${quote.quoteId}`, {
        method: "POST",
      });

      if (!response.ok) {
        throw new Error("Failed to create payment.");
      }

      const data = await response.json();
      const paymentId = data.url.split("/").pop();
      localStorage.setItem("pendingPaymentId", paymentId);

      window.location.href = data.paymentId;
    } catch (error) {
      console.error("Payment error:", error);
      alert("Something went wrong while starting the payment.");
    } finally {
      setIsLoading(false);
    }
  };

  if (!quote) {
    return (
      <div className="p-8">
        <h2 className="text-2xl font-bold mb-4">No Quote Found</h2>
        <p>Please go back and create a quote before proceeding to checkout.</p>
      </div>
    );
  }

  return (
    <div className="p-8">
      <h2 className="text-2xl font-bold mb-6">Order Summary</h2>

      <ul className="space-y-4 mb-6">
        {quote.dishes.map((dish: any) => (
          <li
            key={dish.dishId}
            className="flex items-center justify-between gap-4 border-b pb-2"
          >
            <div className="flex items-center gap-4">
              <img
                src={dish.dishFotoUrl || "/images/placeholder.png"}
                alt={dish.dishName}
                className="w-16 h-16 object-cover rounded"
              />
              <div>
                <p className="font-semibold">{dish.dishName}</p>
                <p className="text-sm text-gray-600">
                  Quantity: {dish.quantity}
                </p>
              </div>
            </div>
            <p className="font-semibold whitespace-nowrap">
              €{(dish.unitPrice * dish.quantity).toFixed(2)}
            </p>
          </li>
        ))}
      </ul>

      <div className="mb-4">
        <p className="font-semibold text-lg">
          Total: €{quote.totalPrice.toFixed(2)}
        </p>
        <p className="text-sm text-gray-600 mt-1">Order type: {quote.type}</p>
        <p className="text-sm text-gray-600 mt-1">
          Note:{" "}
          {quote.note && quote.note.trim() !== ""
            ? quote.note
            : "No additional notes provided"}
        </p>
      </div>

      <div className="mt-6 text-right">
        <button
          onClick={handlePayment}
          className="bg-blue-600 text-white px-6 py-2 rounded hover:bg-blue-700 disabled:opacity-60"
          disabled={isLoading}
        >
          Pay Now
        </button>
      </div>

      {isLoading && <LoadingSpinner />}
    </div>
  );
};

export default CheckoutPage;
