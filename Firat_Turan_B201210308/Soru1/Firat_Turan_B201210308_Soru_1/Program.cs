using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSİ
**					2020-2021 BAHAR DÖNEMİ
**	
**				ÖDEV NUMARASI..........:1(Soru1)
**				ÖĞRENCİ ADI............:Fırat TURAN
**				ÖĞRENCİ NUMARASI.......:B201210308
**              DERSİN ALINDIĞI GRUP...:1. Öğretim B Grubu
****************************************************************************/


namespace Firat_Turan_B201210308_Soru_1
{
    public class ChessBoard//ChessBoard adında bir class oluşturduk.
    {
        string[,] board = new string[8, 8];// 8'e 8 lik matris oluşturduk.       

        public string[,] Board
        {
            get
            {
                return board;
            }
            set
            {
                board = value;
            }
        }

        public ChessBoard()//Oluşturduğumuz matrisin içini "*" karakteri ile doldurduk
        {
            for(int i=0;i<8;i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    board[i,j] = "*";
                }
            }
        }
        public void ShowBaseBoard()//Oluşturduğumuz matrisin listelemek için metot oluşturduk.
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Console.Write(board[i, j] + "  ");
                }
                Console.WriteLine();
            }
        }    
    }

    public class Castle//Castle adında bir class oluşturduk
    {
        private int x;
        private int y;
        private string name;

        public Castle()//Class oluşturulduğunda içine random deper atadık.
        {
            Random rnd = new Random();
            x = rnd.Next(0, 8);
            y = rnd.Next(0, 8);
            name = "K";
        }
        public void CastleRandom()//Random sayı üreten metot oluşturduk.
        {
            Random rnd = new Random();
            x = rnd.Next(0, 8);
            y = rnd.Next(0, 8);
        }
        public int X
        {
            get
            {
                return this.x;
            }
        }

        public int Y
        {
            get
            {
                return this.y;
            }
        }
        public string Name
        {
            get
            {
                return name;
            }
        }
    }

    class Program
    {
        private static int[] castleLocationX = new int[8];//Tüm kalelerin X kordinatını tutacağımız bir dizi oluşturduk.
        private static int[] castleLocationY = new int[8];//Tüm kalelerin Y kordinatını tutacağımız bir dizi oluşturduk.
        static void Main(string[] args)
        {
            
            int castleCount = 0;//Kale sayısını tutan bir değişken oluşturduk.
            ChessBoard chessBoard = new ChessBoard();//ChessBoard nesnesi oluşturduk.

            Castle castle1 = new Castle();//Castle nesnesi oluşturduk.
            chessBoard.Board[castle1.X, castle1.Y] = castle1.Name;//Oluşturduğumuz Castle nesnesinin kordinatları ile oluşturmuş olduğumuz matrisin içine castle1.Name("K") atadık.
            castleLocationX[0] = castle1.X;//Oluşturduğumuz Castle nesnesinin X kordinatını kaydettik
            castleLocationY[0] = castle1.Y;//Oluşturduğumuz Castle nesnesinin Y kordinatını kaydettik


            chessBoard.ShowBaseBoard();//ChesBoard görüntüsünü yazdırdık.
            Console.WriteLine("1.Kale yerleştirildi.Devam etmek için bir tuşa basınız");
            Console.ReadKey();

            Castle castle2 = new Castle();
            castleCount++;//castleCount değerimizi arttırdık.
            SameLocationControl(castle2, chessBoard, castleCount);//2. olarak oluşturduğumuz Castle ile önceki Castle nesnesinin ChestBoard üzerinde üst üste gelmesini engellemek için yazmış olduğumuz metodu çağırdık.
            chessBoard.Board[castle2.X, castle2.Y] = castle2.Name;
            castleLocationX[1] = castle2.X;
            castleLocationY[1] = castle2.Y;
            chessBoard.ShowBaseBoard();
            CastleControl(castle2, chessBoard, castleCount); //2.olarak oluşturduğumuz Castle ile önceki Castle nesnesinin birbirlerini yeme durumu kontrol ettiğimiz metodumuzu çağırdık.

            Console.WriteLine("2.Kale yerleştirildi.Devam etmek için bir tuşa basınız");
            Console.ReadKey();

            Castle castle3 = new Castle();
            castleCount++;
            SameLocationControl(castle3, chessBoard, castleCount);
            chessBoard.Board[castle3.X, castle3.Y] = castle3.Name;
            castleLocationX[2] = castle3.X;
            castleLocationY[2] = castle3.Y;
            chessBoard.ShowBaseBoard();
            CastleControl(castle3, chessBoard,castleCount);

            Console.WriteLine("3.Kale yerleştirildi.Devam etmek için bir tuşa basınız");
            Console.ReadKey();

            Castle castle4 = new Castle();
            castleCount++;
            SameLocationControl(castle4, chessBoard, castleCount);
            chessBoard.Board[castle4.X, castle4.Y] = castle4.Name;
            castleLocationX[3] = castle4.X;
            castleLocationY[3] = castle4.Y;
            chessBoard.ShowBaseBoard();
            CastleControl(castle4, chessBoard,castleCount);

            Console.WriteLine("4.Kale yerleştirildi.Devam etmek için bir tuşa basınız");
            Console.ReadKey();

            Castle castle5 = new Castle();
            castleCount++;
            SameLocationControl(castle5, chessBoard, castleCount);
            chessBoard.Board[castle5.X, castle5.Y] = castle5.Name;
            castleLocationX[4] = castle5.X;
            castleLocationY[4] = castle5.Y;
            chessBoard.ShowBaseBoard();
            CastleControl(castle5, chessBoard,castleCount);

            Console.WriteLine("5.Kale yerleştirildi.Devam etmek için bir tuşa basınız");
            Console.ReadKey();

            Castle castle6 = new Castle();
            castleCount++;
            SameLocationControl(castle6, chessBoard, castleCount);
            chessBoard.Board[castle6.X, castle6.Y] = castle6.Name;
            castleLocationX[5] = castle6.X;
            castleLocationY[5] = castle6.Y;
            chessBoard.ShowBaseBoard();
            CastleControl(castle6, chessBoard,castleCount);

            Console.WriteLine("6.Kale yerleştirildi.Devam etmek için bir tuşa basınız");
            Console.ReadKey();

            Castle castle7 = new Castle();
            castleCount++;
            SameLocationControl(castle7, chessBoard, castleCount);
            chessBoard.Board[castle7.X, castle7.Y] = castle7.Name;
            castleLocationX[6] = castle7.X;
            castleLocationY[6] = castle7.Y;
            chessBoard.ShowBaseBoard();
            CastleControl(castle7, chessBoard,castleCount);

            Console.WriteLine("7.Kale yerleştirildi.Devam etmek için bir tuşa basınız");
            Console.ReadKey();

            Castle castle8 = new Castle();
            castleCount++;
            SameLocationControl(castle8, chessBoard, castleCount);
            chessBoard.Board[castle8.X, castle8.Y] = castle8.Name;
            castleLocationX[7] = castle8.X;
            castleLocationY[7] = castle8.Y;
            chessBoard.ShowBaseBoard();
            CastleControl(castle8, chessBoard,castleCount);

            Console.WriteLine("8.Kale yerleştirildi.Tüm kaleler yerleştirildi");
            Console.ReadKey();
            
        }
        private static void CastleControl(Castle castle, ChessBoard chessBoard, int castleCount)
        {
            bool trueLocation = false;
            bool changeLocation = false;

            while (trueLocation == false)//While kullanmamızın sebebi kalelerin birbirlerini yeme durumunu sürekli kontrol etmek.
            {
                for (int i = 0; i < castleCount; i++)//Oluşturduğumuz Castle sayısının 1 eksiği kadar dönen bir for döngüsü oluşturduk.
                {
                    if (castleLocationX[i] == castle.X)//Önceki Castle nesnelerinin X kordinatları tutuğumuz değişken ile yeni oluşturduğumuz Castle nesnesinin X kordinatı karşılaştırdık
                    {                      
                        Console.WriteLine("Kaleler birbirini yiyor.Tekrar denemek için bir tuşa basın.");
                        Console.ReadKey();

                        chessBoard.Board[castle.X, castle.Y] = "*";//"K" olarak koyduğumuz yeri "*" olarak değiştirdik.
                        castle.CastleRandom();//Tekrardan rasgele bir kordinat belirleyen metodumuzu çağırdık.
                        SameLocationControl(castle, chessBoard, castleCount);
                        chessBoard.Board[castle.X, castle.Y] = castle.Name;
                        castleLocationX[castleCount] = castle.X;
                        castleLocationY[castleCount] = castle.Y;
                        changeLocation = true;//Lokasyonda değişiklik yaptığımızı bir bool değişkende tuttuk.
                        i = 0;//Tekrardan kontrol edebilmesi için i yi 0 ladık.
                        chessBoard.ShowBaseBoard();
                    }
                    else
                    {
                        for (int j = 0; j < castleCount; j++)//Yukarıdaki ile aynı şekilde Y kordinatı kontrolü sağladık.
                        {
                            if (castleLocationY[j] == castle.Y)
                            {
                                Console.WriteLine("Kaleler birbirini yiyor.Tekrar denemek için bir tuşa basın.");
                                Console.ReadKey();

                                chessBoard.Board[castle.X, castle.Y] = "*";
                                castle.CastleRandom();
                                SameLocationControl(castle, chessBoard, castleCount);
                                chessBoard.Board[castle.X, castle.Y] = castle.Name;
                                castleLocationX[castleCount] = castle.X;
                                castleLocationY[castleCount] = castle.Y;
                                changeLocation = true;
                                j = 0;
                                chessBoard.ShowBaseBoard();
                            }
                        }
                    }
                }

                if (changeLocation == true)//Eğer kordinant değiştiyse tekrardan kontrol etmesi için while döngüsünde kalmasını sağladık.
                {
                    trueLocation = false;
                    changeLocation = false;
                } else if (trueLocation == false)//Hiçbir İf'in içine girmediyse herangi bir problem olmadığı için while döngüsünden çıkmasını sağladık.
                {
                    trueLocation = true;
                }
            }
        }
        private static void SameLocationControl(Castle castle, ChessBoard chessBoard, int castleCount)//Castle nesnelerinin üst üste gelmesi kontrolünü sağladık.
        {
            bool sameLocation = false;

            while (sameLocation == false)//While döngüsü ile sürekli üst üste gelme kontrolünü sağladık
            {
                if (chessBoard.Board[castle.X, castle.Y] == "K")//Matrisin içinde rastgele oluşturmuş olduğumuz kordinatlarda başka bir Castle nesnesi olup olmadığı kontrolü sağladık
                {                            
                    castle.CastleRandom();
                    castleLocationX[castleCount] = castle.X;
                    castleLocationY[castleCount] = castle.Y;
                }
                else
                {
                    sameLocation = true;//Kontroller sağlandığında döngüden çıkmasını sağladık.
                    chessBoard.Board[castle.X, castle.Y] = castle.Name;
                }
            }
        }

    }


}

