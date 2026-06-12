FROM python:3.11-slim

WORKDIR /app

# Копируем requirements файл
COPY requirements.txt .

# Устанавливаем зависимости
RUN pip install --no-cache-dir -r requirements.txt

# Копируем исходный код
COPY . .

# Создаем .env файл если его нет
RUN if [ ! -f .env ]; then echo "GEMINI_API_KEY=your_gemini_api_key_here" > .env; fi

# Открываем порт 8000
EXPOSE 8000

# Запускаем приложение
CMD ["uvicorn", "main:app", "--host", "0.0.0.0", "--port", "8000"]
