using System;

namespace snake;

public class Food
{
    private Point FoodPoint;
    private char Symbol;

    public Food(int startX, int startY, char symbol)
    {
        Symbol = symbol;
        Generate(startX, startY);
    }

    private void Generate(int x, int y)
    {
        FoodPoint = new Point(x, y, Symbol);
    }

    public void Draw()
    {
        FoodPoint.Draw();
    }

    public void Clear()
    {
        FoodPoint.Clear();
    }

    public void Respawn(int maxX, int maxY)
    {
        Random random = new Random();
        int x = random.Next(2, maxX - 2);
        int y = random.Next(2, maxY - 2);
        Generate(x, y);
    }

    public bool IsEaten(Point snakeHead)
    {
        return FoodPoint.X == snakeHead.X && FoodPoint.Y == snakeHead.Y;
    }
}
