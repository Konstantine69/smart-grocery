import React from 'react';
import './CartItem.css';

const CartItem = ({ item, onQuantityChange, onRemove }) => {
  const handleQuantityChange = (newQuantity) => {
    if (newQuantity > 0 && newQuantity <= 99) {
      onQuantityChange(item.id, newQuantity);
    }
  };

  const totalPrice = (item.price * item.quantity).toFixed(2);

  return (
    <div className="cart-item">
      <div className="cart-item-image">
        {item.imageUrl ? (
          <img src={item.imageUrl} alt={item.productName} />
        ) : (
          <div className="placeholder-image">🛒</div>
        )}
      </div>
      
      <div className="cart-item-details">
        <h3 className="cart-item-name">{item.productName}</h3>
        <p className="cart-item-price">${item.price.toFixed(2)} per unit</p>
      </div>

      <div className="cart-item-quantity">
        <div className="quantity-controls">
          <button 
            onClick={() => handleQuantityChange(item.quantity - 1)}
            disabled={item.quantity <= 1}
            className="quantity-btn"
          >
            -
          </button>
          <span className="quantity-value">{item.quantity}</span>
          <button 
            onClick={() => handleQuantityChange(item.quantity + 1)}
            disabled={item.quantity >= 99}
            className="quantity-btn"
          >
            +
          </button>
        </div>
      </div>

      <div className="cart-item-total">
        <p className="total-price">${totalPrice}</p>
      </div>

      <div className="cart-item-actions">
        <button 
          onClick={() => onRemove(item.id)}
          className="remove-btn"
          title="Remove from cart"
        >
          🗑️
        </button>
      </div>
    </div>
  );
};

export default CartItem;
