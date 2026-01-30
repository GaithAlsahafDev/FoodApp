import { Link } from "react-router-dom";
import { useCart } from "../contexts/CartContext";

interface CartDropdownProps {
  onClose: () => void;
}

const CartDropdown = ({ onClose }: CartDropdownProps) => {
  const { items, getTotalPrice } = useCart();

  return (
    <div className="bg-white text-black shadow-lg rounded p-4 w-64">
      <h3 className="font-bold mb-2">Your Cart</h3>

      <ul className="space-y-2 max-h-60 overflow-y-auto">
        {items.map((item) => (
          <li key={item.dishId} className="flex justify-between">
            <div>
              <p className="font-semibold">{item.name}</p>
              <p className="text-sm">Qty: {item.quantity}</p>
            </div>
            <div className="font-semibold">
              €{(item.price * item.quantity).toFixed(2)}
            </div>
          </li>
        ))}
      </ul>

      <div className="border-t mt-2 pt-2 font-bold flex justify-between">
        <span>Total:</span>
        <span>€{getTotalPrice().toFixed(2)}</span>
      </div>

      <div className="mt-4">
        <Link
          to="/cart"
          onClick={onClose}
          className="block w-full bg-gray-900 text-white text-center py-2 rounded hover:bg-gray-800"
        >
          View Cart
        </Link>
      </div>
    </div>
  );
};

export default CartDropdown;
