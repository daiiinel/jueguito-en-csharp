using System;

Random random = new Random();
Console.CursorVisible = false;

//consola
int height = Console.WindowHeight - 1;
int width = Console.WindowWidth - 5;

//juego
int score = 0;
DateTime startTime;
DateTime powerUpEnd=DateTime.MinValue;
bool powerUpActive = false;

bool salida = false;

//posiciones
int playerX = 0, playerY = 0;
int foodX = 0, foodY = 0;
//estados¿           normal - rapido - enfermo
string[] states = { "('-')", "(^u^)", "(XnX)" };
string[] foods = { "@@@@@", "$$$$$", "#####" };

//inicializaciones¿¿
string player = states[0];
int food = 0;

try
{
    int option = ShowMenu();

    if (option == 1)
    {
        InitializeGame();

        while (!salida)
        {
            if (TerminalResized())
            {
                Console.Clear();
                Console.Write("Consola redimensionada, finalizando el programa...");
                salida = true;
            }
            else
            {
                if (PlayerIsFaster())
                    Mover(1, false);
                else
                    Mover(otherKeysExit: false);

                if (GotFood())//suma puntos
                {
                    score += 10;
                    ChangePlayer();
                    ShowFood();
                }
            }
            if (powerUpActive && DateTime.Now > powerUpEnd)
            {
                player = states[0];
                powerUpActive = false;
            }
            DrawHUD();//vista del tiempo en todo moment
        }
    }
}
catch(Exception ex)
{
    Console.Clear();
    Console.WriteLine("Algo salió mal...");
    Console.WriteLine(ex.Message);
}
finally
{
    Console.CursorVisible = true;
    Console.ResetColor();
}

///-----funciones-----
//verifica si la consola es redimensionada 
bool TerminalResized()
{
    return height != Console.WindowHeight - 1 || width != Console.WindowWidth - 5;
}
//mostramos comida random en lugares randoms¿
void ShowFood()
{
    food = random.Next(0, foods.Length);

    foodX = random.Next(0, width - player.Length);
    foodY = random.Next(0, height - 1);

    Console.SetCursorPosition(foodX, foodY);
    Console.Write(foods[food]);
}
//si hace match con la comida
bool GotFood()
{
    return playerY == foodY && playerX == foodX;
}
bool PlayerIsFaster()
{
    return player.Equals(states[1]);
}
void ChangePlayer()
{
    player = states[food % states.Length];
    powerUpActive = true;
    powerUpEnd = DateTime.Now.AddSeconds(5);

    Console.SetCursorPosition(playerX, playerY);
    Console.Write(player);
}
void DrawHUD()
{
    TimeSpan elapsed = DateTime.Now - startTime;
    Console.SetCursorPosition(0, height);
    Console.Write($"Score: {score} | Time: {elapsed.Seconds}s   ");
}
void Mover(int speed = 1, bool otherKeysExit = false)
{
    int lastX = playerX;
    int lastY = playerY;

    switch (Console.ReadKey(true).Key)
    {
        case ConsoleKey.UpArrow: playerY--; break;
        case ConsoleKey.DownArrow: playerY++; break;
        case ConsoleKey.LeftArrow: playerX -= speed; break;
        case ConsoleKey.RightArrow: playerX += speed; break;
        case ConsoleKey.Escape: salida = true; break;
        default: salida = otherKeysExit; break;
    }

    //limpiamos la pos anterior
    try
    {
        Console.SetCursorPosition(lastX, lastY);
        for (int i = 0; i < player.Length; i++)
            Console.Write(" ");

        //mantiene  al jugador dentro de la consola
        playerX = (playerX < 0) ? 0 : (playerX >= width ? width : playerX);
        playerY = (playerY < 0) ? 0 : (playerY >= height ? height : playerY);

        Console.SetCursorPosition(playerX, playerY);
        Console.Write(player);
    }
    catch(ArgumentOutOfRangeException)
    {
        salida = true;
    }
}
void InitializeGame()
{
    startTime = DateTime.Now;
    Console.Clear();
    ShowFood();
    try
    {
        Console.SetCursorPosition(0, 0);
        Console.Write(player);
    }
    catch(ArgumentOutOfRangeException)
    {
        salida = true;
    }
}

int ShowMenu()
{
    Console.CursorVisible = false;
    string[] options = { "Jugar", "Salir" };
    int selected = 0;

    while (true)
    {
        Console.Clear();
        Console.WriteLine("--------Jueguito ah---------\n");
        Console.WriteLine("Seleccione una opcion¿..");
        for (int i = 0; i < options.Length; i++)
        {
            if (i == selected)
                Console.ForegroundColor = ConsoleColor.Green;
            else
                Console.ForegroundColor = ConsoleColor.Gray;

            Console.WriteLine(options[i]);
        }

        Console.ResetColor();
        ConsoleKey key = Console.ReadKey(true).Key;

        switch (key)
        {
            case ConsoleKey.UpArrow: 
                selected = (selected == 0) ? options.Length - 1 : selected - 1; break;
            case ConsoleKey.DownArrow: 
                selected = (selected == options.Length - 1) ? 0 : selected + 1; break;
            case ConsoleKey.Enter:
                return selected + 1;
            case ConsoleKey.Escape:
                return 2;
        }
    }
}