using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace MultyThreadGameP35.Models;

public class Game
{
    public Field Field { get; set; } = null!;
    public List<Shot> Shots = [];
    public List<Enemy> Enemies = [];
    public Player Player { get; set; } = null!;

    public async Task CollideAsync(CancellationToken cancellationToken = default)
    {
        try
        {

            while (true)
            {
                lock (Enemies)
                {
                    foreach (var e in Enemies)
                    {
                        lock (Shots)
                        {
                            foreach (var s in Shots)
                            {
                                if (s.Active && e.Active &&
                                    s.X >= e.X && s.X <= e.X + 4 &&
                                    s.Y == e.Y)
                                {
                                    // hit
                                    e.Active = false;
                                    e.Clear();

                                    s.Active = false;
                                    s.Clear();
                                }
                            }
                            Shots.RemoveAll(s => !s.Active);
                        }
                    }
                    Enemies.RemoveAll(e => !e.Active);
                }
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(100);
            }


        }
        catch (OperationCanceledException)
        {
            lock (Shots)
            {
                Shots.ForEach(s => { s.Active = false; s.Clear(); });
            }
            lock (Enemies)
            {
                Enemies.ForEach(e => { e.Active = false; e.Clear(); });
            }
        }
    }


    public void CreateEnemy()
    {
        lock (Enemies)
        {
            // limit number of enemies
            if (Enemies.Count >= 5)
                return;
        }

        var rand = new Random();
        var enemy = new Enemy
        {
            Field = Field,
            X = Field.StartX + 2 + rand.Next(0, Field.Width - (Field.StartX + 2)),
            Y = Field.StartY + 2 + rand.Next(0, (Field.Height / 2) - 2)
        };
       
        lock (Enemies)
        {
            Enemies.Add(enemy);
        }

        Task.Run(async () => await enemy.MoveAsync(rand.Next(100, 500), cts.Token));
    }

    private CancellationTokenSource cts = new CancellationTokenSource();

    public async Task PlayerMoveAsync()
    {
        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.Q:
                        cts.Cancel();
                        cts = new CancellationTokenSource();
                        CollideAsync(cts.Token);
                        break;
                    case ConsoleKey.E:
                        CreateEnemy();
                        break;
                    case ConsoleKey.LeftArrow:
                        Player.MoveLeft();
                        break;
                    case ConsoleKey.RightArrow:
                        Player.MoveRight();
                        break;
                    case ConsoleKey.Spacebar:
                        var shot = new Shot
                        {
                            Active = true,
                            Field = Field,
                            X = Player.X + 1,
                            Y = Player.Y - 1
                        };
                        lock (Shots)
                        {
                            Shots.Add(shot);
                        }

                        shot.MoveAsync(cancellationToken: cts.Token);

                        break;
                    case ConsoleKey.Escape:
                        return;
                }
            }

            await Task.Delay(50);
        }
    }

    public void Run()
    {
        Player.Draw();
        CreateEnemy();

        Task.WaitAll([
            Field.BlinkAsync(100),
            CollideAsync(cts.Token),
            PlayerMoveAsync()
            ]);
        ;




    }


}
