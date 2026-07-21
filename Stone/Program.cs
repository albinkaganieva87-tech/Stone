using Raylib_cs;
using Stone;
using System.Drawing;
using System.Runtime.InteropServices;
namespace Stone
{
    internal class Program
    {
        [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode)]
        private static extern int ShowMsgBox(IntPtr hWnd, string text, string caption, uint type);
        static void Main(string[] args)
        {
            Console.WriteLine(@"
  ████████|   █████████|   ████████|  █████|  ████████| 
 ███|         |_███|___/  ███|    ███| █████|  ███|_____| 
  ████████|     ███|      ███|    ███| ███|_|  ███████|   
  _______███|   ███|      ███|    ███| ███|    ███|_____| 
  █████████/    ███|       ████████/   ███|    ████████| 
  ________/     ___/        _______/   ___/     _______/  
   ████████|  █████|  █████|    ██████|   ████████|  ████████|   ████████| 
  ███|_____|  █████|  █████|   ███|__███|  ███|_____|  ███|    ███|  ███|___███|
   ████████|  ███|███|███|    █████████|  ███|        ███|    ███|  ████████/ 
  _______███| ███|_███_███|   ███|__███|  ███|_____   ███|    ███|  ███|__███| 
  █████████/  ███/ ___/███|   ███|  ███|   ████████|  █████████/   ███|  ███|
  ________/   ___/     ___/   ___/  ___/    _______/   ________/   ___/  ___/
                                                                             
        _       _             _       _            
       /_\     | |_    ___   | |_    (_) __ __     
      / _ \    | '_ \ / _ \  | '_ \  | | \ \ /     
     /_/ \_\   |_.__/ \___/  |_.__/  |_| /_\_\     
                                                   
              _                  _                 
             (_)  _ _    __     (_)  _ _    __     

             | | | ' \  / _|    | | | ' \  / _|    
             |_| |_||_| \__|    |_| |_||_| \__|    
                                                   
WELCOME!!!!!!!!!!!!!!!!!!!!!!!
");
            CartFunctions.Skin skin = new CartFunctions.Skin();
            CartFunctions.BackgroundTypes background = new CartFunctions.BackgroundTypes();
        c:
            try
            {
            b:
                Console.WriteLine("выберите тип скина: 1 - острый камень, 2 - обычный камень, 3 - кокос");
                int a = int.Parse(Console.ReadLine());
                switch (a)
                {
                    case 1:
                        Console.WriteLine("выбран скин камня: острый");
                        skin = CartFunctions.Skin.sharp_stone;
                        break;
                    case 2:
                        Console.WriteLine("выбран скин камня: стандарт");
                        skin = CartFunctions.Skin.standart;
                        break;
                    case 3:
                        Console.WriteLine("выбран скин камня: кокос");
                        skin = CartFunctions.Skin.standart;
                        break;
                    default:
                        Console.WriteLine("скин не найден.");
                        goto b;
                }
            d:
                Console.WriteLine("выберите тип локции: 1 - море, 2 - лес, 3 - пляж");
                int b = int.Parse(Console.ReadLine());
                switch (b)
                {
                    case 1:
                        Console.WriteLine("выбрана скин локация: море");
                        background = CartFunctions.BackgroundTypes.sea;
                        break;
                    case 2:
                        Console.WriteLine("выбрана локация: лес");
                        background = CartFunctions.BackgroundTypes.forest;
                        break;
                    case 3:
                        Console.WriteLine("выбрана локация: пляж");
                        background = CartFunctions.BackgroundTypes.beach;
                        break;
                    default:
                        Console.WriteLine("локация не найдена.");
                        goto d;
                }
                Console.WriteLine("Запуск графического окна...");


                Raylib.InitWindow(800, 600, "Stone Simulator by Abobix inc.");
                Raylib.SetTargetFPS(60);

                ShowMsgBox(IntPtr.Zero, "Достижение получено: 'Первый шаг к величию'!\nВы успешно запустили симулятор камня.", "Abobix inc. Achievements", 0x00000040);

                DateTime startTime = DateTime.Now;
                bool fiveMinAchievementUnlocked = false;
                bool tenMinAcchivenentUnclocked = false;
                bool oneHourAcjivementUnclocked = false;
                bool oneDayAchivementUnclocked = false;
                bool oneWeekAchivementUnclocked = false;
                while (!Raylib.WindowShouldClose())
                {
                    TimeSpan timePassed = DateTime.Now - startTime;

                    if (timePassed.TotalMinutes >= 5 && !fiveMinAchievementUnlocked)
                    {
                        fiveMinAchievementUnlocked = true;

                        ShowMsgBox(IntPtr.Zero, "Достижение получено: 'терпение'!\nВы созерцали камень целых 5 минут.", "Abobix inc. Achievements", 0x00000040);
                    }
                    if (timePassed.TotalMinutes >= 10 && !tenMinAcchivenentUnclocked)
                    {
                        tenMinAcchivenentUnclocked = true;

                        ShowMsgBox(IntPtr.Zero, "Достижение получено: 'сльное терпение'!\nВы созерцали камень целых 10 минут.", "Abobix inc. Achievements", 0x00000040);

                    }
                    if (timePassed.TotalHours >= 1 && !oneHourAcjivementUnclocked)
                    {
                        oneHourAcjivementUnclocked = true;

                        ShowMsgBox(IntPtr.Zero, "Достижение получено: 'невероятно сльное терпение'!\nпоразительное упорство! когда то вы, наверное, пройдете эту игру. наверное |-)", "Abobix inc. Achievements", 0x00000040);

                    }
                    if (timePassed.TotalDays >= 1 && !oneDayAchivementUnclocked)
                    {
                        oneDayAchivementUnclocked = true;

                        ShowMsgBox(IntPtr.Zero, "Достижение получено: 'откуда у тебя столько времени? '!\nдень. день ты не сдаешься и идешь дальше", "Abobix inc. Achievements", 0x00000040);

                    }
                    if (timePassed.TotalDays >= 7 && !oneWeekAchivementUnclocked)
                    {
                        oneWeekAchivementUnclocked = true;

                        ShowMsgBox(IntPtr.Zero, "Достижение получено: 'ты купил сервера?'!\nФБР следит за собой. \"хэй. а он становится ближе к победе\"", "Abobix inc. Achievements", 0x00000040);

                    }
                    if (timePassed.TotalDays >= 31 && !oneWeekAchivementUnclocked)
                    {
                        oneWeekAchivementUnclocked = true;

                        ShowMsgBox(IntPtr.Zero, "Достижение получено: '🤯🤯🤯🤯'!\nКАК!?!?!?!??!?!?!?!? ТЫ ПРОШЕЛ ИГРУ", "Abobix inc. Achievements", 0x00000040);
                        Raylib.WindowShouldClose();
                    }
                    Raylib.BeginDrawing();

                    CartFunctions.PaintBackground(background);
                    CartFunctions.PaintStone(skin);

                    string timerText = $"Time: {timePassed.Minutes:D2}:{timePassed.Seconds:D2}";
                    Raylib.DrawText(timerText, Raylib.GetScreenWidth() - 150, 20, 20, Raylib_cs.Color.Black);

                    Raylib.EndDrawing();
                }
                Console.WriteLine("попробуй еще, если хочешь");
                goto c;
            }
            catch (Exception e) { Console.WriteLine("Ooops. error 8-(\n{e.Message}"); goto c; }

        }
    }
}
