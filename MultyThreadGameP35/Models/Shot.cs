using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace MultyThreadGameP35.Models;

public class Shot
{
    public bool Active { get; set; } = true;
    public Field Field { get; set; } = null!;
    public int X { get; set; }
    public int Y { get; set; }

    public void Draw()
    {
        lock (Console.Out)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(X, Y);
            Console.Write("|");
        }
    }

    public void Clear()
    {
        lock (Console.Out)
        {
            Console.SetCursorPosition(X, Y);
            Console.Write(" ");
        }
    }

    public void MoveUp()
    {
        if (Y > Field.StartY + 1)
        {
            Clear();
            Y--;
            Draw();
        }
        if (Y == Field.StartY + 1)
        {
            Active = false;
        }
    }


    public async Task MoveAsync(int speed = 100, CancellationToken cancellationToken = default)
    {
        try
        {
            while (Active)
            {
                cancellationToken.ThrowIfCancellationRequested();
                MoveUp();
                await Task.Delay(speed, cancellationToken);
            }

        }
        catch (OperationCanceledException)
        {
            Active = false;
        }
        finally
        {
            Clear();
        }
    }
}
