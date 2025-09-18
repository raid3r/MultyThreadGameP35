using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultyThreadGameP35.Models;

public class Player
{
    public Field Field { get; set; } = null!;
    public int X { get; set; }
    public int Y { get; set; }

    public void Draw()
    {
        lock (Console.Out)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(X, Y);
            Console.Write("-^-");
        }
    }

    public void Clear()
    {
        lock (Console.Out)
        {
            Console.SetCursorPosition(X, Y);
            Console.Write("   ");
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
        if (X < Field.StartX + Field.Width - 4)
        {
            Clear();
            X++;
            Draw();
        }
    }

}
