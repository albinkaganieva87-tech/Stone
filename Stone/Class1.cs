using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

// Разрешаем неоднозначность типов для Raylib
using Color = Raylib_cs.Color;
using Rectangle = Raylib_cs.Rectangle;

namespace Stone
{
    public static class CartFunctions
    {
        public enum BackgroundTypes
        {
            beach, sea, forest
        }
        public enum Skin
        {
            standart, coconut, sharp_stone
        }
        private static float GetSurfaceY()
        {
            return Raylib.GetScreenHeight() * 0.75f;
        }

        public static void PaintBackground(BackgroundTypes type)
        {
            int w = Raylib.GetScreenWidth();
            int h = Raylib.GetScreenHeight();
            float surfaceY = GetSurfaceY();

            switch (type)
            {
                case BackgroundTypes.beach:
                    // Пляж: сначала красим песок (базовый фон)
                    Raylib.ClearBackground(new Color(240, 220, 130, 255));

                    // Небо и солнце
                    Raylib.DrawRectangle(0, 0, w, (int)(h * 0.4f), Color.SkyBlue);
                    Raylib.DrawCircle(w - 100, 80, 40, Color.Yellow);

                    // Море и линия прибоя
                    Raylib.DrawRectangle(0, (int)(h * 0.4f), w, (int)(surfaceY - h * 0.4f), Color.Blue);
                    Raylib.DrawRectangle(0, (int)(surfaceY - 15), w, 15, Color.LightGray);

                    // Детали на песке
                    Raylib.DrawCircle(150, (int)surfaceY + 40, 6, Color.Gold);
                    Raylib.DrawCircle(w - 200, (int)surfaceY + 60, 4, Color.Gold);
                    Raylib.DrawText("BEACH", 20, 20, 20, Color.DarkBlue);
                    break;

                case BackgroundTypes.sea:
                    Raylib.ClearBackground(Color.DarkBlue);
                    Raylib.DrawRectangle(0, 0, w, (int)surfaceY, Color.Blue);

                    Raylib.DrawCircle(80, h / 3, 8, new Color(255, 255, 255, 60));
                    Raylib.DrawCircle(90, h / 3 - 30, 4, new Color(255, 255, 255, 60));
                    Raylib.DrawCircle(w - 150, h / 2, 6, new Color(255, 255, 255, 40));

                    Raylib.DrawRectangle(0, (int)surfaceY, w, (int)(h - surfaceY), new Color(184, 134, 11, 255));

                    // Благодаря 'using Rectangle = Raylib_cs.Rectangle' здесь нет ошибки
                    Raylib.DrawRectangleLinesEx(new Rectangle(100, surfaceY - 80, 15, 80), 3, Color.Green);
                    Raylib.DrawRectangleLinesEx(new Rectangle(w - 120, surfaceY - 110, 20, 110), 4, Color.DarkGreen);
                    Raylib.DrawText("SEA BOTTOM", 20, 20, 20, Color.SkyBlue);
                    break;

                case BackgroundTypes.forest:
                    Raylib.ClearBackground(Color.Beige);

                    Raylib.DrawRectangle(0, 0, w, (int)surfaceY, Color.DarkGreen);
                    for (int i = 50; i < w; i += 150)
                    {
                        Raylib.DrawRectangle(i, (int)(surfaceY - 120), 20, 120, Color.Brown);
                        Raylib.DrawCircle(i + 10, (int)(surfaceY - 120), 40, Color.Lime);
                    }

                    Raylib.DrawRectangle(0, (int)surfaceY, w, (int)(h - surfaceY), Color.Green);

                    Vector2 p1 = new Vector2(w * 0.35f, surfaceY);
                    Vector2 p2 = new Vector2(w * 0.2f, h);
                    Vector2 p3 = new Vector2(w * 0.8f, h);
                    Vector2 p4 = new Vector2(w * 0.65f, surfaceY);

                    Raylib.DrawTriangle(p1, p2, p3, Color.DarkGray);
                    Raylib.DrawTriangle(p1, p3, p4, Color.DarkGray);

                    Raylib.DrawText("FOREST PATH", 20, 20, 20, Color.White);
                    break;

                default:
                    Console.WriteLine("Error 8-(\nBackground error.");
                    break;
            }
        }

        public static void PaintStone(Skin skinType)
        {
            int w = Raylib.GetScreenWidth();
            float surfaceY = GetSurfaceY();

            Vector2 basePosition = new Vector2(w / 2.0f, surfaceY);

            Raylib.DrawEllipse((int)basePosition.X, (int)basePosition.Y, 55, 12, new Color(0, 0, 0, 100));

            switch (skinType)
            {
                case Skin.standart:
                    Vector2 centerStd = new Vector2(basePosition.X, basePosition.Y - 35);
                    Raylib.DrawEllipse((int)centerStd.X, (int)centerStd.Y, 50, 40, Color.Gray);
                    Raylib.DrawEllipseLines((int)centerStd.X, (int)centerStd.Y, 50, 40, Color.DarkGray);
                    Raylib.DrawCircle((int)centerStd.X - 15, (int)centerStd.Y - 15, 6, new Color(255, 255, 255, 80));
                    break;

                case Skin.coconut:
                    Vector2 centerCoco = new Vector2(basePosition.X, basePosition.Y - 45);
                    Raylib.DrawCircleV(centerCoco, 45, Color.Brown);

                    Raylib.DrawLineV(new Vector2(centerCoco.X - 20, centerCoco.Y - 20), new Vector2(centerCoco.X - 30, centerCoco.Y + 10), Color.Brown);
                    Raylib.DrawLineV(new Vector2(centerCoco.X + 20, centerCoco.Y - 20), new Vector2(centerCoco.X + 30, centerCoco.Y + 10), Color.Brown);

                    Raylib.DrawCircle((int)centerCoco.X - 12, (int)centerCoco.Y - 15, 5, Color.Black);
                    Raylib.DrawCircle((int)centerCoco.X + 12, (int)centerCoco.Y - 15, 5, Color.Black);
                    Raylib.DrawCircle((int)centerCoco.X, (int)centerCoco.Y + 5, 6, Color.Black);
                    break;

                case Skin.sharp_stone:
                    Vector2 top = new Vector2(basePosition.X, basePosition.Y - 80);
                    Vector2 left = new Vector2(basePosition.X - 45, basePosition.Y);
                    Vector2 right = new Vector2(basePosition.X + 45, basePosition.Y);
                    Vector2 innerEdge = new Vector2(basePosition.X - 5, basePosition.Y - 10);

                    Raylib.DrawTriangle(top, left, innerEdge, Color.DarkGray);
                    Raylib.DrawTriangle(top, innerEdge, right, Color.Gray);

                    Raylib.DrawTriangleLines(top, left, right, Color.Black);
                    Raylib.DrawLineV(top, innerEdge, Color.Black);
                    break;

                default:
                    Console.WriteLine("Error 8-(\nSkin error.");
                    break;
            }
        }
    }
}
