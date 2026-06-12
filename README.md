# Smart Grocery Backend System

Complete e-commerce backend with AI-powered recipe generation based on cart items.

## 🚀 Quick Start

### Prerequisites
- Docker Desktop installed and running
- .NET 8.0 SDK
- Node.js 18+
- Python 3.11+ (for AI service)
- Gemini API key (for recipe generation)

### Setup

1. **Clone and navigate to project**
   ```bash
   cd smart-grocery-backend
   ```

2. **Configure AI Service**
   - Edit `ai-service/.env` file:
     ```
     GEMINI_API_KEY=your_gemini_api_key_here
     ```

3. **Start all services**
   
   **Recommended: Unified Batch Script**
   ```cmd
   start-reliable.bat
   ```
   
   This will start:
   - PostgreSQL & pgAdmin (Docker)
   - AI Service (locally on port 8000)
   - .NET API (port 5023)
   - React Frontend (port 5174)

4. **Access the application**
   - Frontend: http://localhost:5174
   - API: http://localhost:5023
   - AI Service: http://localhost:8000
   - pgAdmin: http://localhost:5050 (admin@admin.com / root)

### Stop All Services
```cmd
stop-all.bat
```

## 📋 Services Overview

### 🐳 Docker Services
- **PostgreSQL**: Main database (port 5432)
- **pgAdmin**: Database management UI (port 5050)
- **AI Service**: Python FastAPI for recipe generation (port 8000)

### 💻 Local Services
- **.NET API**: RESTful API backend (port 5023)
- **React Frontend**: Web application (port 5174)

## 🍳 Recipe Generation Feature

1. Add products to your cart
2. Click "🍳 Generate Recipe" button
3. AI creates a recipe based on your cart items
4. Recipe is saved to database and displayed

## 🔧 Manual Startup (If scripts don't work)

1. **Start Docker services**
   ```bash
   docker-compose up -d --build
   ```

2. **Start .NET API**
   ```bash
   cd SmartGrocery.API/SmartGrocery.API
   dotnet run
   ```

3. **Start Frontend**
   ```bash
   cd frontend
   npm run dev
   ```

## 🗂️ Project Structure

```
smart-grocery-backend/
├── SmartGrocery.API/          # .NET Web API
├── frontend/                  # React application
├── ai-service/               # Python FastAPI AI service
├── docker-compose.yml        # Docker configuration
├── start-all.ps1            # PowerShell startup script
├── start-all.bat            # Batch startup script
└── stop-all.bat             # Stop all services script
```

## 🐛 Troubleshooting

### Docker Issues
- Make sure Docker Desktop is running
- Check if ports 5432, 5050, 8000 are available

### API Issues
- Check if .NET 8.0 SDK is installed
- Verify connection string in appsettings.json

### Frontend Issues
- Run `npm install` in frontend directory
- Check if Node.js 18+ is installed

### AI Service Issues
- Verify Gemini API key in `ai-service/.env`
- Check Python dependencies with `pip install -r requirements.txt`

## 📝 Features

- ✅ User authentication & authorization
- ✅ Product catalog with categories
- ✅ Shopping cart management
- ✅ Stock validation and notifications
- ✅ AI-powered recipe generation
- ✅ Toast notifications system
- ✅ Responsive design
- ✅ Error handling and validation
