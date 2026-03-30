namespace snake;

public class Snake
{
    private List<Point> SnakeBody;
    public Direction currentDir = Direction.Right;
    
    public Snake(int startX, int startY, int length, char symbol)
    {
        SnakeBody = new List<Point>();
        for (int i = 0; i < length; i++)
        {
            Point p = new Point(startX - i, startY, symbol);
            SnakeBody.Add(p);
        }
    }

    public void Draw()
    {
        foreach (Point p in SnakeBody)
        {
            p.Draw();
        }
    }

    public bool Move(Food food)
    {
        Point head = SnakeBody.First();
        
        Point newHead = new Point(head.X, head.Y, head.Symbol);
        
        switch (currentDir)
        {
            case Direction.Right:
                newHead.X++;
                break;
            case Direction.Left:
                newHead.X--;
                break;
            case Direction.Up:
                newHead.Y--;
                break;
            case Direction.Down:
                newHead.Y++;
                break;
        }
        
        SnakeBody.Insert(0, newHead);

        if (food.IsEaten(newHead))
        {
            newHead.Draw();
            return true;
        }
        
        Point tail = SnakeBody.Last();
        
        tail.Clear();
        SnakeBody.Remove(tail);
        
        newHead.Draw();
        return false;
    }

    public bool IsHitSelf()
    {
        Point head = SnakeBody.First();
        for (int i = 1; i < SnakeBody.Count; i++)
        {
            if (SnakeBody[i].X == head.X && SnakeBody[i].Y == head.Y)
                return true;
        }
        return false;
    }

    public bool IsHitWall(int maxX, int maxY)
    {
        Point head = SnakeBody.First();
        return head.X < 0 || head.X >= maxX || head.Y < 0 || head.Y >= maxY;
    }
}