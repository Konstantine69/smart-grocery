import { useState, useEffect } from 'react'
import axios from 'axios'
import './App.css'

function App() {
  // 1. Создаем "состояние" для хранения продуктов. Изначально это пустой массив [].
  const [products, setProducts] = useState([])

  // 2. useEffect срабатывает ОДИН РАЗ при загрузке страницы
  useEffect(() => {
    fetchProducts()
  }, [])

  // 3. Функция, которая идет в твой .NET API за продуктами
  const fetchProducts = async () => {
    try {
      // ВАЖНО: Замени порт 7231 на тот, который написан в твоем Swagger'е!
      const response = await axios.get('https://localhost:7231/api/Products')
      setProducts(response.data) // Записываем полученные продукты в наше состояние
    } catch (error) {
      console.error("Ошибка при загрузке продуктов:", error)
    }
  }

  // 4. Отрисовка страницы (HTML-подобный код JSX)
  return (
    <div className="app-container">
      <h1>Smart Grocery Store</h1>
      
      <div className="products-grid">
        {/* Пробегаемся по массиву продуктов и рисуем карточку для каждого */}
        {products.map((product) => (
           <div key={product.id} className="product-card">
              <h3>{product.name}</h3>
              <p>{product.description}</p>
              <p className="price">${product.price}</p>
              <button>Add to Cart</button>
           </div>
        ))}
      </div>
    </div>
  )
}

export default App