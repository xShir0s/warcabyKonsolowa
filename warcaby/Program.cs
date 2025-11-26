using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace warcaby
{
    internal class Program
    {
        static char[,] plansza = new char[11, 11];
        public int punktyB = 12;
        public int punktyC = 12;
        public string gra()
        {
            
            while (punktyB > 0 && punktyC > 0)
            {
                if (punktyB != 0)
                {
                    zdobadzRuchB();
                    wypiszPlansze();
                    Console.WriteLine(punktyC);
                }
                else Console.WriteLine("Wygrał czarny!");
                if (punktyC != 0)
                {
                    zdobadzRuchC();
                    wypiszPlansze();
                    Console.WriteLine(punktyB);
                }
                else Console.WriteLine("Wygrał biały!");
               
            }
            


                return "";
        }

        public void zdobadzRuchC()
        {
            var wykonajRuch = false;
            // czarne
            Console.WriteLine("Tura: **CZARNY** (Pionek: C)");
            Console.WriteLine("Podaj wspolrzedne pionka, ktorym chcesz sie poruszyc (np. 5,0): ");
            var ruch = Console.ReadLine();
            var czesci = ruch.Split(',');
            var czesciInt = new int[2];
            czesciInt[0] = Int32.Parse(czesci[1]);
            czesciInt[1] = Int32.Parse(czesci[0]);
            Console.WriteLine(plansza[czesciInt[0], czesciInt[1]]);
            Console.WriteLine("Podaj wspolrzedne pola na, ktore chcesz sie poruszyc (np. 5,0): ");
            var miejsce = Console.ReadLine();
            var miejsceCzesci = miejsce.Split(',');
            var miejsceCzesciInt = new int[2];
            int xNowy = miejsceCzesciInt[0] = Int32.Parse(miejsceCzesci[0]);
            int yNowy = miejsceCzesciInt[1] = Int32.Parse(miejsceCzesci[1]);
            int xStary = czesciInt[1];
            int yStary = czesciInt[0];
            // bicie Czarnych
            // Console.WriteLine($" x nowy : {xNowy} ,  y nowy: {yNowy}");
            //Console.WriteLine($" x stary : {xStary} ,  y stary : {yStary}");
            if (plansza[yNowy, xNowy] == '.')
            {

                wykonajRuch = true;
            }

            if ((xNowy - xStary == 2 && yNowy - yStary == 2) || (xNowy - xStary == -2 && yNowy - yStary == 2) || (yStary - yNowy == 2 && xStary - xNowy == -2) || (yStary - yNowy == 2 && xStary - xNowy == 2))
            {
                wykonajRuch = true;
            }
            if (xNowy == xStary || yNowy == yStary || xNowy == xStary && yNowy == yStary)
            {
                wykonajRuch = false;
            }
            if (xNowy == yNowy)
            {
                wykonajRuch = false;
            }



            if (wykonajRuch)
            {
                if (xNowy - xStary == 2 && yNowy - yStary == 2)
                {
                    // Console.WriteLine("Bicie w prawo dol");
                    if (plansza[yNowy - 1, xNowy - 1] == 'C' && plansza[yNowy,xNowy] == '.' )
                    {
                        Console.WriteLine("Nie możesz zbić swojego pionka!");
                        zdobadzRuchC();

                    }
                    else if (plansza[yNowy - 1, xNowy - 1] == 'W')
                    {
                        plansza[yNowy - 1, xNowy - 1] = '.';
                        punktyB--;
                    
                    }

                }
                else if (xNowy - xStary == -2 && yNowy - yStary == 2)
                {
                    if (plansza[yNowy - 1, xNowy + 1] == 'C' && plansza[yNowy, xNowy] == '.')
                    {
                        Console.WriteLine("Nie możesz zbić swojego pionka!");
                        zdobadzRuchC();


                        //Console.WriteLine("bicie w lewo dol");
                    }else if (plansza[yNowy - 1, xNowy + 1] == 'W')
                    {
                        plansza[yNowy - 1, xNowy + 1] = '.'; punktyB--;
                    }
                    



                }
                else if (yStary - yNowy == 2 && xStary - xNowy == -2)
                {
                    //Console.WriteLine("bicie w prawo gora");
                    if (plansza[yNowy + 1, xNowy - 1] == 'C' && plansza[yNowy, xNowy] == '.')
                    {
                        Console.WriteLine("Nie możesz zbić swojego pionka!");
                        zdobadzRuchC();




                    }else if (plansza[yNowy + 1, xNowy - 1] == 'W')
                    {
                        plansza[yNowy + 1, xNowy - 1] = '.';
                        punktyB--;
                    }
                    
                }
                else if (yStary - yNowy == 2 && xStary - xNowy == 2)
                {
                    //Console.WriteLine("bicie w lewo gora");
                    if (plansza[yNowy + 1, xNowy + 1] == 'C' && plansza[yNowy, xNowy] == '.')
                    {

                        Console.WriteLine("Nie możesz zbić swojego pionka!");
                        zdobadzRuchC();

                    }

                    else if (plansza[yNowy + 1, xNowy + 1] == 'W')
                    {

                        plansza[yNowy + 1, xNowy + 1] = '.';
                        punktyB--;
                    }
                    
                }

            }
            else
            {
                Console.WriteLine("Nieprawidłowy ruch, spróbuj ponownie.");
                zdobadzRuchC();
                return;
            }


            plansza[miejsceCzesciInt[1], miejsceCzesciInt[0]] = 'C';
            plansza[czesciInt[0], czesciInt[1]] = '.';
        }

        public void zdobadzRuchB()
        {
            var wykonajRuch = false;
            // biale
       
            Console.WriteLine("Tura: **BIAŁYCH** (Pionek: W)");

            Console.WriteLine("Podaj wspolrzedne pionka, ktorym chcesz sie poruszyc (np. 5,0): ");
            var ruch = Console.ReadLine();
            var czesci = ruch.Split(',');
            var czesciInt = new int[2];
            czesciInt[0] = Int32.Parse(czesci[1]);
            czesciInt[1] = Int32.Parse(czesci[0]);
            Console.WriteLine(plansza[czesciInt[0], czesciInt[1]]);
            Console.WriteLine("Podaj wspolrzedne pola na, ktore chcesz sie poruszyc (np. 5,0): ");
            var miejsce = Console.ReadLine();
            var miejsceCzesci = miejsce.Split(',');
            var miejsceCzesciInt = new int[2];
            miejsceCzesciInt[0] = Int32.Parse(miejsceCzesci[0]);
            miejsceCzesciInt[1] = Int32.Parse(miejsceCzesci[1]);
            int xNowy = miejsceCzesciInt[0] = Int32.Parse(miejsceCzesci[0]);
            int yNowy = miejsceCzesciInt[1] = Int32.Parse(miejsceCzesci[1]);
            int xStary = czesciInt[1];
            int yStary = czesciInt[0];

            // bicie bialych

            // Console.WriteLine($" x nowy : {xNowy} ,  y nowy: {yNowy}");
            //Console.WriteLine($" x stary : {xStary} ,  y stary : {yStary}");

            if (plansza[yNowy, xNowy] == '.')
            {

                wykonajRuch = true;
            }

            if ((xNowy - xStary == 2 && yNowy - yStary == 2) || (xNowy - xStary == -2 && yNowy - yStary == 2) || (yStary - yNowy == 2 && xStary - xNowy == -2) || (yStary - yNowy == 2 && xStary - xNowy == 2))
            {
                wykonajRuch = true;
            }
            if (xNowy == xStary || yNowy == yStary || xNowy == xStary && yNowy == yStary)
            {
                wykonajRuch = false;
            }
            if(xNowy == yNowy )
            {
                wykonajRuch = false;
            }
           

            



                if (wykonajRuch)
            {
                if (xNowy - xStary == 2 && yNowy - yStary == 2)
                {
                    // Console.WriteLine("Bicie w prawo dol");
                    if (plansza[yNowy - 1, xNowy - 1] == 'W' && plansza[yNowy, xNowy] == '.')
                    {
                        Console.WriteLine("Nie możesz zbić swojego pionka!");
                        zdobadzRuchB();
                    }


                    else if (plansza[yNowy - 1, xNowy - 1] == 'C')
                    {
                        plansza[yNowy - 1, xNowy - 1] = '.';
                        punktyC--;
                    }
                    

                }
                else if (xNowy - xStary == -2 && yNowy - yStary == 2)
                {
                    if (plansza[yNowy - 1, xNowy + 1] == 'W' && plansza[yNowy, xNowy] == '.')
                    {
                        Console.WriteLine("Nie możesz zbić swojego pionka!");
                        zdobadzRuchB();


                        //Console.WriteLine("bicie w lewo dol");
                    }else if (plansza[yNowy - 1, xNowy + 1] == 'C')
                    {
                        plansza[yNowy - 1, xNowy + 1] = '.'; punktyC--;
                    }
                    



                }
                else if (yStary - yNowy == 2 && xStary - xNowy == -2)
                {
                    //Console.WriteLine("bicie w prawo gora");
                    if (plansza[yNowy + 1, xNowy - 1] == 'W' && plansza[yNowy, xNowy] == '.')
                    {
                        Console.WriteLine("Nie możesz zbić swojego pionka!");
                        zdobadzRuchB();




                    }else if (plansza[yNowy + 1, xNowy - 1] == 'C')
                    {
                        plansza[yNowy + 1, xNowy - 1] = '.';
                        punktyC--;
                    }
                    
                }
                else if (yStary - yNowy == 2 && xStary - xNowy == 2)
                {
                    //Console.WriteLine("bicie w lewo gora");
                    if (plansza[yNowy + 1, xNowy + 1] == 'W' && plansza[yNowy, xNowy] == '.')
                    {

                        Console.WriteLine("Nie możesz zbić swojego pionka!");
                        zdobadzRuchB();


                    }
                    else if (plansza[yNowy + 1, xNowy + 1] == 'C' && plansza[yNowy, xNowy] == '.')
                    {

                        plansza[yNowy + 1, xNowy + 1] = '.';
                        punktyC--;
                    }
                    
                }

            }
            else
            {
                Console.WriteLine("Nieprawidłowy ruch, spróbuj ponownie.");
                zdobadzRuchB();
                return;
            }



            plansza[miejsceCzesciInt[1], miejsceCzesciInt[0]] = 'W';
            plansza[czesciInt[0], czesciInt[1]] = '.';
        }
        public void wypiszPlansze()
        {
            Console.WriteLine("| 1 2 3 4 5 6 7 8 |");


            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 11; j++)
                {
                    Console.Write(plansza[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        public void utworz_plansze()
        {
            // tworzenie planszy
            // gora
            plansza[0, 0] = '-';
            plansza[0, 1] = '-';
            plansza[0, 2] = '-';
            plansza[0, 3] = '-';
            plansza[0, 4] = '-';
            plansza[0, 5] = '-';
            plansza[0, 6] = '-';
            plansza[0, 7] = '-';
            plansza[0, 8] = '-';
            plansza[0, 9] = '-';
            plansza[0, 10] = '-';

            // dol
            plansza[9, 0] = '-';
            plansza[9, 1] = '-';
            plansza[9, 2] = '-';
            plansza[9, 3] = '-';
            plansza[9, 4] = '-';
            plansza[9, 5] = '-';
            plansza[9, 6] = '-';
            plansza[9, 7] = '-';
            plansza[9, 8] = '-';
            plansza[9, 9] = '-';
            plansza[9, 10] = '-';
            // bok
            plansza[1, 0] = '|';
            plansza[2, 0] = '|';
            plansza[3, 0] = '|';
            plansza[4, 0] = '|';
            plansza[5, 0] = '|';
            plansza[6, 0] = '|';
            plansza[7, 0] = '|';
            plansza[8, 0] = '|';

            // bok
            plansza[1, 9] = '|';
            plansza[2, 9] = '|';
            plansza[3, 9] = '|';
            plansza[4, 9] = '|';
            plansza[5, 9] = '|';
            plansza[6, 9] = '|';
            plansza[7, 9] = '|';
            plansza[8, 9] = '|';

            plansza[1, 10] = '1';
            plansza[2, 10] = '2';
            plansza[3, 10] = '3';
            plansza[4, 10] = '4';
            plansza[5, 10] = '5';
            plansza[6, 10] = '6';
            plansza[7, 10] = '7';
            plansza[8, 10] = '8';

            // 1 linia 
            /* plansza[1, 1] = '.';
             plansza[1, 2] = 'C';
             plansza[1, 3] = '.';
             plansza[1, 4] = 'C';
             plansza[1, 5] = '.';
             plansza[1, 6] = 'C';
             plansza[1, 7] = '.';
             plansza[1, 8] = 'C';*/
            plansza[1, 1] = '.';
            plansza[1, 2] = 'C';
            plansza[1, 3] = '.';
            plansza[1, 4] = 'C';
            plansza[1, 5] = '.';
            plansza[1, 6] = 'C';
            plansza[1, 7] = '.';
            plansza[1, 8] = 'C';

            // 2 linia
            /*plansza[2, 1] = 'C';
            plansza[2, 2] = '.';
            plansza[2, 3] = 'C';
            plansza[2, 4] = '.';
            plansza[2, 5] = 'C';
            plansza[2, 6] = '.';
            plansza[2, 7] = 'C';
            plansza[2, 8] = '.';*/
            plansza[2, 1] = 'C';
            plansza[2, 2] = '.';
            plansza[2, 3] = 'C';
            plansza[2, 4] = '.';
            plansza[2, 5] = 'C';
            plansza[2, 6] = '.';
            plansza[2, 7] = 'C';
            plansza[2, 8] = '.';

            // 3 linia
            plansza[3, 1] = '.';
            plansza[3, 2] = 'C';
            plansza[3, 3] = '.';
            plansza[3, 4] = 'C';
            plansza[3, 5] = '.';
            plansza[3, 6] = 'C';
            plansza[3, 7] = '.';
            plansza[3, 8] = 'C';
            // 4 linia
            plansza[4, 1] = '.';
            plansza[4, 2] = '.';
            plansza[4, 3] = '.';
            plansza[4, 4] = '.';
            plansza[4, 5] = '.';
            plansza[4, 6] = '.';
            plansza[4, 7] = '.';
            plansza[4, 8] = '.';
            // 5 linia
            plansza[5, 1] = '.';
            plansza[5, 2] = '.';
            plansza[5, 3] = '.';
            plansza[5, 4] = '.';
            plansza[5, 5] = '.';
            plansza[5, 6] = '.';
            plansza[5, 7] = '.';
            plansza[5, 8] = '.';
            // 6 linia
            plansza[6, 1] = 'W';
            plansza[6, 2] = '.';
            plansza[6, 3] = 'W';
            plansza[6, 4] = '.';
            plansza[6, 5] = 'W';
            plansza[6, 6] = '.';
            plansza[6, 7] = 'W';
            plansza[6, 8] = '.';
            // 7 linia
            plansza[7, 1] = '.';
            plansza[7, 2] = 'W';
            plansza[7, 3] = '.';
            plansza[7, 4] = 'W';
            plansza[7, 5] = '.';
            plansza[7, 6] = 'W';
            plansza[7, 7] = '.';
            plansza[7, 8] = 'W';
            // 8 linia
            plansza[8, 1] = 'W';
            plansza[8, 2] = '.';
            plansza[8, 3] = 'W';
            plansza[8, 4] = '.';
            plansza[8, 5] = 'W';
            plansza[8, 6] = '.';
            plansza[8, 7] = 'W';
            plansza[8, 8] = '.';
        }



        static void Main(string[] args)
        {
        

            Program p = new Program();
            Console.WriteLine("Witaj w grze w warcaby!");
            p.utworz_plansze();
            p.wypiszPlansze();
            p.gra();

        }
    }
}
