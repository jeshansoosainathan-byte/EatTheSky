// Include the namespaces (code libraries) you need below.
using System;
using System.Collections.Generic;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {

        enum AstralObject
        {
            STAR,
            METEOR,
            COMET


        }
        // Place your variables here:

        static int pixelSize = 8;
        static int skyObjects = 100;
        static int holes = 0;
        Vector2[] positions = new Vector2[skyObjects];
        AstralObject[] objects = new AstralObject[skyObjects];
        Vector2[] blackholes = new Vector2[skyObjects];



        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Sky Eater");

            for (int i = 0; i < skyObjects; i++)
            {
                int posx = Random.Integer(0, 800);
                int posy = Random.Integer(0, 600);

                Vector2 pos = new Vector2(posx, posy);


                positions[i] = pos;
                AstralObject obj;
                int item = Random.Integer(0, 100);

                if (item >= 70 && item < 90)
                {

                    Console.WriteLine("Meteor!");
                    obj = AstralObject.METEOR;
                }
                else if (item >= 90)
                {
                    Console.WriteLine("Comet!");
                    obj = AstralObject.COMET;

                }
                else
                {
                    obj = AstralObject.STAR;
                }

                objects[i] = obj;



            }








        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Text.Color = Color.Blue;
            Text.Size = 12;

            for (int i = 0; i < skyObjects; i++)
            {

                switch (objects[i])
                {

                    case AstralObject.METEOR:

                        Console.WriteLine("Make a meteor!");
                        drawRock(positions[i], false);
                        break;
                    case AstralObject.COMET:
                        drawRock(positions[i], true); break;
                    case AstralObject.STAR:
                        drawStar(positions[i]); break;
                }



            }

            for (int i = 0; i < blackholes.Length; i++)
            {

                drawSingularity(blackholes[i]);


            }

            if (Input.IsMouseButtonReleased(MouseInput.Left))
            {
                float x = Input.GetMouseX();
                float y = Input.GetMouseY();

                Vector2 blackhole = new Vector2(x, y);

                holes++;

                if (holes == blackholes.Length) return;
                else
                {
                    blackholes[holes] = blackhole;

                }

            }





        }


        public static void drawPixel(Vector2 pos, Color color)
        {

            Draw.FillColor = color;
            Draw.Rectangle(pos, new Vector2(pixelSize, pixelSize));



        }

        public void drawStar(Vector2 pos)
        {

            Color color = Color.White;

            drawPixel(pos, color);

            for (int i = -2; i < 3; i++)
            {

                if (Random.Integer(0, 100) > 75)
                {
                    color = Color.White;
                }
                else
                {
                    color = Color.Yellow;
                }


                drawPixel(new Vector2((pos.X - i * pixelSize), pos.Y), color);
                drawPixel(new Vector2((pos.X), pos.Y - (i * pixelSize)), color);

            }




        }


        public void drawRock(Vector2 pos, bool isMeteor)
        {


            Color color = isMeteor ? new Color("#795548") : new Color("A5F2F3");

            //Meat of the Meteor
            for (int x = 0; x < 7; x++)
            {

                for (int y = 0; y < 5; y++)
                {



                    drawPixel(new Vector2(pos.X + pixelSize * x, pos.Y + pixelSize * y), color);
                }


            }



            //Top part of the meteor

            Vector2 toplinestart = new Vector2(pos.X + pixelSize, pos.Y - pixelSize);

            for (int i = 0; i < 5; i++)
            {


                drawPixel(new Vector2(toplinestart.X + pixelSize * i, toplinestart.Y), color);

            }

            //Bottom Part

            Vector2 botlinestarts = new Vector2(pos.X + pixelSize, pos.Y + pixelSize * 5);
            for (int i = 0; i < 5; i++)
            {

                drawPixel(new Vector2(botlinestarts.X + pixelSize * i, botlinestarts.Y), color);

            }


        }



        public void drawSingularity(Vector2 pos)
        {


            Color color = Color.Black;

            //Meat of the Meteor
            for (int x = 0; x < 7; x++)
            {

                for (int y = 0; y < 5; y++)
                {



                    drawPixel(new Vector2(pos.X + pixelSize * x, pos.Y + pixelSize * y), color);
                }


            }



            //Top part of the meteor

            Vector2 toplinestart = new Vector2(pos.X + pixelSize, pos.Y - pixelSize);

            for (int i = 0; i < 5; i++)
            {


                drawPixel(new Vector2(toplinestart.X + pixelSize * i, toplinestart.Y), color);

            }

            //Bottom Part

            Vector2 botlinestarts = new Vector2(pos.X + pixelSize, pos.Y + pixelSize * 5);
            for (int i = 0; i < 5; i++)
            {

                drawPixel(new Vector2(botlinestarts.X + pixelSize * i, botlinestarts.Y), color);

            }


        }


    }



}
