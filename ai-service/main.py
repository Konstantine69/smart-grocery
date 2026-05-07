from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
from openai import OpenAI # Используем клиент OpenAI для OpenRouter
import os
import json
from dotenv import load_dotenv

load_dotenv()

api_key = os.getenv("GEMINI_API_KEY") 

# Настраиваем клиент на сервер OpenRouter
client = OpenAI(
  base_url="https://openrouter.ai/api/v1",
  api_key=api_key,
)

app = FastAPI(title="Smart Grocery AI Service")

class RecipeRequest(BaseModel):
    ingredients: list[str]

class RecipeResponse(BaseModel):
    title: str
    ingredients: str
    instructions: str

@app.post("/generate-recipe", response_model=RecipeResponse)
async def generate_recipe(request: RecipeRequest):
    if not request.ingredients:
        raise HTTPException(status_code=400, detail="Ingredients list is empty")

    ingredients_str = ", ".join(request.ingredients)

    prompt = f"""
    You are a professional world-class chef. A customer has the following ingredients in their cart: {ingredients_str}.
    Create one delicious recipe that can be made primarily from these ingredients. 
    You may assume basic pantry staples like salt, pepper, and oil are available.

    MANDATORY REQUIREMENT: 
    Your response must be STRICTLY in English.
    Return the response ONLY as a clean JSON object, without any markdown formatting or extra text.
    The JSON structure must be:
    {{
        "title": "Dish name",
        "ingredients": "List of ingredients with measurements",
        "instructions": "Step-by-step cooking instructions"
    }}
    """

    try:
        # мост OpenRouter
        completion = client.chat.completions.create( 
          model="google/gemini-2.5-flash-lite",
          max_tokens=1000,
          messages=[
            {"role": "user", "content": prompt}
          ]
        )
        
        response_text = completion.choices[0].message.content
        clean_text = response_text.replace('```json', '').replace('```', '').strip()
        
        recipe_data = json.loads(clean_text)
        return RecipeResponse(**recipe_data)

    except Exception as e:
        print(f"Error: {e}")
        raise HTTPException(status_code=500, detail="AI service error")
