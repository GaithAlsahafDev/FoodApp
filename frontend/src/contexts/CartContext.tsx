import { createContext, useContext, useState, ReactNode } from "react";
import { Dish } from "../types/Dish";

export interface CartItem {
  dishId: number;
  name: string;
  price: number;
  quantity: number;
  imageUrl: string | null;

}


interface CartContextType {
  items: CartItem[];
  addToCart: (dish: Dish) => void;
  increaseQuantity: (dishId: number) => void;
  decreaseQuantity: (dishId: number) => void;
  removeFromCart: (dishId: number) => void;
  getTotalPrice: () => number;
  getTotalQuantity: () => number;
}

const CartContext = createContext<CartContextType | undefined>(undefined);

export const useCart = () => {
  const context = useContext(CartContext);
  if (!context) throw new Error("useCart must be used within CartProvider");
  return context;
};

export const CartProvider = ({ children }: { children: ReactNode }) => {
  const [items, setItems] = useState<CartItem[]>([]);

  const addToCart = (dish: Dish) => {
    const existing = items.find((item) => item.dishId === dish.id);
    if (existing) {
      setItems((prev) =>
        prev.map((item) =>
          item.dishId === dish.id
            ? { ...item, quantity: item.quantity + 1 }
            : item
        )
      );
    } else {
      setItems((prev) => [
        ...prev,
        {
          dishId: dish.id,
          name: dish.name,
          price: dish.price,
          quantity: 1,
          imageUrl: dish.imageUrl,
        },
      ]);
    }
  };

  const increaseQuantity = (dishId: number) => {
    setItems((prev) =>
      prev.map((item) =>
        item.dishId === dishId
          ? { ...item, quantity: item.quantity + 1 }
          : item
      )
    );
  };

  const decreaseQuantity = (dishId: number) => {
    setItems((prev) =>
      prev
        .map((item) =>
          item.dishId === dishId
            ? { ...item, quantity: item.quantity - 1 }
            : item
        )
        .filter((item) => item.quantity > 0)
    );
  };

  const removeFromCart = (dishId: number) => {
    setItems((prev) => prev.filter((item) => item.dishId !== dishId));
  };

  const getTotalPrice = () =>
    items.reduce((sum, item) => sum + item.price * item.quantity, 0);

  const getTotalQuantity = () =>
    items.reduce((sum, item) => sum + item.quantity, 0);

  return (
    <CartContext.Provider
      value={{
        items,
        addToCart,
        increaseQuantity,
        decreaseQuantity,
        removeFromCart,
        getTotalPrice,
        getTotalQuantity,
      }}
    >
      {children}
    </CartContext.Provider>
  );
};
