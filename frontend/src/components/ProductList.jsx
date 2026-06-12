import React, { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { useToast } from '../context/ToastContext';
import './ProductList.css';

const ProductList = ({ products }) => {
  const { user } = useAuth();
  const { showSuccess, showError, showWarning } = useToast();
  const [loading, setLoading] = useState({});

  // Функция для преобразования unit чисел в названия
  const getUnitName = (unitValue) => {
    const units = {
      0: 'Kg',
      1: 'G',
      2: 'L',
      3: 'Ml',
      4: 'Pcs'
    };
    return units[unitValue] || 'Pcs';
  };

  const handleAddToCart = async (productId, stockQuantity) => {
    if (!user) {
      showWarning('Please login to add items to cart');
      return;
    }

    if (stockQuantity <= 0) {
      showError('This product is out of stock');
      return;
    }

    setLoading(prev => ({ ...prev, [productId]: true }));

    try {
      const token = localStorage.getItem('token');
      const response = await fetch('http://localhost:5023/api/cart', {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          userId: user.id,
          productId: productId,
          quantity: 1
        }),
      });

      if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || errorData || 'Failed to add to cart');
      }

      showSuccess('Product added to cart!');
    } catch (error) {
      console.error('Error adding to cart:', error);
      let errorMessage = 'Failed to add product to cart';
      
      // Показываем детальную ошибку от API если она есть
      if (error.message) {
        errorMessage = error.message;
      }
      
      showError(errorMessage);
    } finally {
      setLoading(prev => ({ ...prev, [productId]: false }));
    }
  };

  if (products.length === 0) {
    return (
      <div className="product-list-empty">
        <h2>No products available</h2>
        <p>Check back later for new products!</p>
      </div>
    );
  }

  return (
    <div className="product-list">
      <div className="product-list-header">
        <h1>Smart Grocery Store</h1>
        <p>Fresh products delivered to your door</p>
      </div>

      <div className="products-grid">
        {products.map((product) => (
          <div key={product.id} className="product-card">
            <div className="product-image">
              {product.imageUrl ? (
                <img src={product.imageUrl} alt={product.name} />
              ) : (
                <div className="placeholder-image">🛒</div>
              )}
            </div>
            
            <div className="product-info">
              <h3 className="product-name">{product.name}</h3>
              <p className="product-description">{product.description}</p>
              <div className="product-meta">
                <span className="product-unit">{getUnitName(product.unit)}</span>
                <span className="product-stock">
                  {product.stockQuantity > 0 ? `${product.stockQuantity} in stock` : 'Out of stock'}
                </span>
              </div>
            </div>

            <div className="product-footer">
              <div className="product-price">
                ${product.price.toFixed(2)}
              </div>
              <button
                onClick={() => handleAddToCart(product.id, product.stockQuantity)}
                disabled={loading[product.id] || product.stockQuantity === 0}
                className="add-to-cart-btn"
              >
                {loading[product.id] ? 'Adding...' : 
                 product.stockQuantity === 0 ? 'Out of Stock' : 'Add to Cart'}
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};

export default ProductList;
