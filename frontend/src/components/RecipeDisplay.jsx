import React from 'react';
import './RecipeDisplay.css';

const RecipeDisplay = ({ recipe, isLoading, onClose, onClear }) => {
  if (!recipe && !isLoading) return null;

  const handleCopyRecipe = () => {
    const recipeText = `🍳 ${recipe.title}\n\n📝 Ingredients:\n${recipe.ingredients}\n\n👨‍🍳 Instructions:\n${recipe.instructions}`;
    navigator.clipboard.writeText(recipeText);
    alert('Recipe copied to clipboard!');
  };

  if (isLoading) {
    return (
      <div className="recipe-display loading">
        <div className="recipe-header">
          <h3>🍳 Generating Recipe...</h3>
          <button className="close-btn" onClick={onClose}>×</button>
        </div>
        <div className="recipe-content">
          <div className="loading-spinner"></div>
          <p>AI is creating a delicious recipe based on your cart items...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="recipe-display">
      <div className="recipe-header">
        <h3>🍳 {recipe.title}</h3>
        <div className="recipe-actions">
          <button className="copy-btn" onClick={handleCopyRecipe} title="Copy recipe">
            📋 Copy
          </button>
          <button className="clear-btn" onClick={onClear} title="Clear recipe">
            🗑️ Clear
          </button>
          <button className="close-btn" onClick={onClose} title="Close recipe">
            ×
          </button>
        </div>
      </div>
      
      <div className="recipe-content">
        <div className="recipe-section">
          <h4>📝 Ingredients</h4>
          <div className="recipe-text">
            {recipe.ingredients.split('\n').map((line, index) => (
              <div key={index} className="recipe-line">{line}</div>
            ))}
          </div>
        </div>
        
        <div className="recipe-section">
          <h4>👨‍🍳 Instructions</h4>
          <div className="recipe-text">
            {recipe.instructions.split('\n').map((line, index) => (
              <div key={index} className="recipe-line">{line}</div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
};

export default RecipeDisplay;
