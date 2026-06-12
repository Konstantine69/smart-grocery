import React, { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { useToast } from '../context/ToastContext';
import CartItem from './CartItem';
import RecipeDisplay from './RecipeDisplay';
import './Cart.css';

const Cart = () => {
  const [cartItems, setCartItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [recipe, setRecipe] = useState(null);
  const [recipeLoading, setRecipeLoading] = useState(false);
  const [lastCartHash, setLastCartHash] = useState('');
  const { user } = useAuth();
  const { showSuccess, showError, showWarning } = useToast();

  useEffect(() => {
    if (user) {
      fetchCartItems();
    }
  }, [user]);

  // Загружаем сохраненный рецепт при инициализации и после загрузки корзины
  useEffect(() => {
    if (!loading && cartItems.length > 0) {
      const savedData = loadRecipeFromStorage();
      if (savedData) {
        setRecipe(savedData.recipe);
        setLastCartHash(savedData.cartHash);
      }
    }
  }, [loading, cartItems]);

  const fetchCartItems = async () => {
    try {
      setLoading(true);
      const token = localStorage.getItem('token');
      const response = await fetch(`http://localhost:5023/api/users/${user.id}/cart`, {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
      });
      if (!response.ok) {
        throw new Error('Failed to fetch cart items');
      }
      const data = await response.json();
      setCartItems(data);
    } catch (err) {
      setError('Failed to load cart items');
      console.error('Error fetching cart:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleQuantityChange = async (cartItemId, newQuantity) => {
    try {
      const token = localStorage.getItem('token');
      const response = await fetch(`http://localhost:5023/api/cart/${cartItemId}`, {
        method: 'PUT',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ quantity: newQuantity }),
      });

      if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || errorData || 'Failed to update quantity');
      }

      // Update local state
      setCartItems(items =>
        items.map(item =>
          item.id === cartItemId ? { ...item, quantity: newQuantity } : item
        )
      );
      showSuccess('Quantity updated successfully');
    } catch (err) {
      console.error('Error updating quantity:', err);
      let errorMessage = 'Failed to update quantity';
      
      // Показываем детальную ошибку от API если она есть
      if (err.message) {
        errorMessage = err.message;
      }
      
      showError(errorMessage);
    }
  };

  const handleRemoveItem = async (cartItemId) => {
    try {
      const token = localStorage.getItem('token');
      // Находим товар в корзине чтобы получить productId
      const cartItem = cartItems.find(item => item.id === cartItemId);
      if (!cartItem) {
        throw new Error('Cart item not found');
      }

      const response = await fetch(`http://localhost:5023/api/cart/remove-item?userId=${user.id}&productId=${cartItem.productId}`, {
        method: 'DELETE',
        headers: {
          'Authorization': `Bearer ${token}`,
        },
      });

      if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || errorData || 'Failed to remove item');
      }

      // Remove from local state
      setCartItems(items => items.filter(item => item.id !== cartItemId));
      showSuccess('Item removed from cart');
    } catch (err) {
      console.error('Error removing item:', err);
      let errorMessage = 'Failed to remove item';
      
      // Показываем детальную ошибку от API если она есть
      if (err.message) {
        errorMessage = err.message;
      }
      
      showError(errorMessage);
    }
  };

  const handleClearCart = async () => {
    if (!window.confirm('Are you sure you want to clear your entire cart?')) {
      return;
    }

    try {
      const token = localStorage.getItem('token');
      const response = await fetch(`http://localhost:5023/api/cart/clear/${user.id}`, {
        method: 'DELETE',
        headers: {
          'Authorization': `Bearer ${token}`,
        },
      });

      if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || errorData || 'Failed to clear cart');
      }

      setCartItems([]);
      showSuccess('Cart cleared successfully');
    } catch (err) {
      console.error('Error clearing cart:', err);
      let errorMessage = 'Failed to clear cart';
      
      // Показываем детальную ошибку от API если она есть
      if (err.message) {
        errorMessage = err.message;
      }
      
      showError(errorMessage);
    }
  };

  const handleGenerateRecipe = async () => {
    if (cartItems.length === 0) {
      showWarning('Your cart is empty. Add some products first!');
      return;
    }

    // Проверяем изменилась ли корзина с последней генерации
    const currentCartHash = JSON.stringify(cartItems.map(item => `${item.productId}-${item.quantity}`));
    
    if (recipe && !recipeLoading && currentCartHash === lastCartHash) {
      showWarning('Recipe already generated for current cart. Close recipe to generate a new one.');
      return;
    }

    try {
      setRecipeLoading(true);
      const token = localStorage.getItem('token');
      const response = await fetch(`http://localhost:5023/api/recipe/generate/${user.id}`, {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
      });

      if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || errorData || 'Failed to generate recipe');
      }

      const data = await response.json();
      setRecipe(data.recipe);
      setLastCartHash(currentCartHash);
      saveRecipeToStorage(data.recipe, currentCartHash);
      showSuccess('Recipe generated successfully!');
    } catch (err) {
      console.error('Error generating recipe:', err);
      let errorMessage = 'Failed to generate recipe';
      
      // Показываем детальную ошибку от API если она есть
      if (err.message) {
        errorMessage = err.message;
      }
      
      showError(errorMessage);
    } finally {
      setRecipeLoading(false);
    }
  };

  const handleCloseRecipe = () => {
    setRecipe(null);
    localStorage.removeItem('savedRecipe');
    localStorage.removeItem('lastCartHash');
    setLastCartHash('');
  };

  // Функции для работы с localStorage
  const saveRecipeToStorage = (recipeData, cartHash) => {
    localStorage.setItem('savedRecipe', JSON.stringify(recipeData));
    localStorage.setItem('lastCartHash', cartHash);
  };

  const loadRecipeFromStorage = () => {
    try {
      const savedRecipe = localStorage.getItem('savedRecipe');
      const savedHash = localStorage.getItem('lastCartHash');
      
      if (savedRecipe) {
        return {
          recipe: JSON.parse(savedRecipe),
          cartHash: savedHash || ''
        };
      }
    } catch (error) {
      console.error('Error loading recipe from localStorage:', error);
    }
    return null;
  };

  const calculateTotal = () => {
    return cartItems.reduce((total, item) => total + (item.price * item.quantity), 0).toFixed(2);
  };

  if (loading) {
    return <div className="cart-loading">Loading your cart...</div>;
  }

  if (error) {
    return <div className="cart-error">{error}</div>;
  }

  if (cartItems.length === 0) {
    return (
      <div className="cart-empty">
        <h2>Your cart is empty</h2>
        <p>Start shopping to add items to your cart!</p>
      </div>
    );
  }

  return (
    <div className="cart-container">
      <div className="cart-header">
        <h2>Shopping Cart</h2>
        <button onClick={handleClearCart} className="clear-cart-btn">
          Clear Cart
        </button>
      </div>

      <div className="cart-items">
        {cartItems.map(item => (
          <CartItem
            key={item.id}
            item={item}
            onQuantityChange={handleQuantityChange}
            onRemove={handleRemoveItem}
          />
        ))}
      </div>

      <div className="cart-summary">
        <div className="cart-total">
          <span>Total: ${calculateTotal()}</span>
        </div>
        <div className="cart-actions">
          <button onClick={handleGenerateRecipe} className="generate-recipe-btn">
            🍳 Generate Recipe
          </button>
          <button className="checkout-btn">
            Proceed to Checkout
          </button>
        </div>
      </div>

      <RecipeDisplay 
        recipe={recipe} 
        isLoading={recipeLoading}
        onClose={handleCloseRecipe}
        onClear={handleCloseRecipe}
      />
    </div>
  );
};

export default Cart;
