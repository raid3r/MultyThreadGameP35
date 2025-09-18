using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultyThreadGameP35.Models;

public class Field
{
    public int StartX { get; set; }
    public int StartY { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    
    private ConsoleColor color = ConsoleColor.Green;

    public async Task BlinkAsync(int speed)
    {
        var random = new Random();
        while (true)
        {
            color = (ConsoleColor)random.Next(1, 15);
            Draw();
            await Task.Delay(speed);
        }
    }

    //public void Blink()
    //{
    //    var random = new Random();
    //    while (true) {
    //        color = (ConsoleColor)random.Next(1, 15);
    //        Draw();
    //        Thread.Sleep(500);
    //    }
    //}


    public void Draw()
    {
        lock (Console.Out)
        {
            Console.ForegroundColor = color;
            for (int x = StartX; x < StartX + Width; x++)
            {
                for (int y = StartY; y < StartY + Height; y++)
                {
                    Console.SetCursorPosition(x, y);
                    if (x == StartX && y == StartY)
                        Console.Write("╔");
                    else if (x == StartX + Width - 1 && y == StartY)
                        Console.Write("╗");
                    else if (x == StartX && y == StartY + Height - 1)
                        Console.Write("║");
                    else if (x == StartX + Width - 1 && y == StartY + Height - 1)
                        Console.Write("║");
                    else if (y == StartY)
                        Console.Write("═");
                    else if (x == StartX || x == StartX + Width - 1)
                        Console.Write("║");
                }
            }
        }
    }
}
