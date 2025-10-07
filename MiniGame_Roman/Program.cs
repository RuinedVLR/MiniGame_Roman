using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MiniGame_Roman
{
    internal class Program
    {
        static bool gameOver = false;
        static int x = 0;
        static int y = 0;
        static bool[,] visited = new bool[21, 16];
        static bool[,] pickUp = new bool[21, 16];
        static Random rand = new Random();
        static int score = 0;

        
        static void Main(string[] args)
        {
            Console.SetCursorPosition(0, 0);
            Console.BackgroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");
            Console.WriteLine("                     ");

            

            SpawnCollectible();
            SpawnCollectible();
            SpawnCollectible();


            while (!gameOver)
            {
                Console.SetCursorPosition(0, 17);
                Console.WriteLine($"Score: {score}");


                PlayerDraw(x,y);
                PlayerUpdate();
                if (gameOver)
                {
                    Console.Clear();
                    Console.WriteLine("You lose!");
                    Console.ReadKey(true);
                    break;
                }
                else if (visited[x, y])
                {
                    Console.Clear();
                    Console.WriteLine("You lose!");
                    Console.ReadKey(true);
                    break;
                }
                if (pickUp[x, y])
                {
                    SpawnCollectible();
                }


            }
        }

        static void PlayerDraw(int x, int y)
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.SetCursorPosition(x, y);
            Console.Write("0");
            if (y > 14 || y < 0 || x > 19 || x < 0)
            {
                gameOver = true;
            }
        }

        static void PlayerUpdate()
        {
            
            ConsoleKeyInfo input = Console.ReadKey(true);
            if (input.Key == ConsoleKey.W)
            {
                y -= 1;
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.SetCursorPosition(x, y + 1);
                Console.Write(" ");
                Console.SetCursorPosition(x, y);
                Console.BackgroundColor = ConsoleColor.Black;
                visited[x, y + 1] = true;
                
            }
            else if (input.Key == ConsoleKey.A)
            {
                x -= 1;
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.SetCursorPosition(x + 1, y);
                Console.Write(" ");
                Console.SetCursorPosition(x, y);
                Console.BackgroundColor = ConsoleColor.Black;
                visited[x + 1, y] = true;
            }
            else if (input.Key == ConsoleKey.D)
            {
                x += 1;
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.SetCursorPosition(x - 1, y);
                Console.Write(" ");
                Console.SetCursorPosition(x, y);
                Console.BackgroundColor = ConsoleColor.Black;
                visited[x - 1, y] = true;
            }
            else if (input.Key == ConsoleKey.S)
            {
                y += 1;
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.SetCursorPosition(x, y - 1);
                Console.Write(" ");
                Console.SetCursorPosition(x, y);
                Console.BackgroundColor = ConsoleColor.Black;
                visited[x, y - 1] = true;
            }
            else if (input.Key == ConsoleKey.Escape)
            {
                Environment.Exit(0);
            }
        }

        static void SpawnCollectible()
        {
            
            int collectibleX = rand.Next(0, 19);
            int collectibleY = rand.Next(0, 14);

            Console.BackgroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(collectibleX, collectibleY);
            Console.Write(" ");
            Console.BackgroundColor = ConsoleColor.Black;

            visited[collectibleX, collectibleY] = false;
            pickUp[collectibleX, collectibleY] = true;

            score++;
        }

    }
}
