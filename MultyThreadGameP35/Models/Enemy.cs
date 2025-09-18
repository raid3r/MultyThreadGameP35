using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultyThreadGameP35.Models;

public class Enemy
{
    public bool Active { get; set; } = true;
    public Field Field { get; set; } = null!;
    public int X { get; set; }
    public int Y { get; set; }

    private static readonly string EnemyShape = @"<[*]>";

    public void Draw()
    {
        lock (Console.Out)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(X, Y);
            Console.Write(EnemyShape);
        }
    }

    public void Clear()
    {
        lock (Console.Out)
        {
            Console.SetCursorPosition(X, Y);
            Console.Write(new string(' ', EnemyShape.Length));
        }
    }

    public void MoveLeft()
    {
        if (X > Field.StartX + 1)
        {
            Clear();
            X--;
            Draw();
        }
    }

    public void MoveRight()
    {
        if (X < Field.StartX + Field.Width - 6)
        {
            Clear();
            X++;
            Draw();
        }
    }

    public void MoveDown()
    {
        if (Y < Field.StartY + Field.Height - 2)
        {
            Clear();
            Y++;
            Draw();
        }
    }

    private int direction = 1; // 1 - right, -1 - left

    public async Task MoveAsync(int speed = 200, CancellationToken cancellationToken = default)
    {
        try
        {
            while (Active)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (direction == 1)
                    MoveRight();
                else
                    MoveLeft();

                if (X == Field.StartX + Field.Width - 6)
                {
                    direction = -1;
                    MoveDown();
                }
                else if (X == Field.StartX + 1)
                {
                    direction = 1;
                    MoveDown();
                }
                await Task.Delay(speed, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Handle cancellation if needed
            Active = false;
            Clear();
        }
    }
}
