using System;
using System.Threading;

namespace snake
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.CursorVisible = false;

            Snake snake = new Snake(10, 10, 5, '*');
            snake.Draw();

            Food food = new Food(20, 15, '@');
            food.Draw();

            int score = 0;
            DrawScore(score);

            while (true)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    switch (key.Key)
                    {
                        case ConsoleKey.UpArrow:
                        case ConsoleKey.W:
                            if (snake.currentDir != Direction.Down)
                                snake.currentDir = Direction.Up;
                            break;
                        case ConsoleKey.DownArrow:
                        case ConsoleKey.S:
                            if (snake.currentDir != Direction.Up)
                                snake.currentDir = Direction.Down;
                            break;
                        case ConsoleKey.LeftArrow:
                        case ConsoleKey.A:
                            if (snake.currentDir != Direction.Right)
                                snake.currentDir = Direction.Left;
                            break;
                        case ConsoleKey.RightArrow:
                        case ConsoleKey.D:
                            if (snake.currentDir != Direction.Left)
                                snake.currentDir = Direction.Right;
                            break;
                    }
                }

                if (snake.Move(food))
                {
                    score++;
                    DrawScore(score);
                    food.Respawn(Console.WindowWidth, Console.WindowHeight);
                    food.Draw();
                }

                if (snake.IsHitWall(Console.WindowWidth, Console.WindowHeight) || snake.IsHitSelf())
                {
                    Console.Clear();
                    Console.SetCursorPosition(Console.WindowWidth / 2 - 5, Console.WindowHeight / 2);
                    Console.Write($"GAME OVER! Score: {score}");
                    break;
                }
                
                Thread.Sleep(100);
            }
            Console.ReadKey();
        }

        static void DrawScore(int score)
        {
            Console.SetCursorPosition(0, 0);
            Console.Write($"Score: {score}");dw
        }
    }
}
