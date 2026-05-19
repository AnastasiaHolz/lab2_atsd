using System;

namespace HashTableLab2
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Level 1");
            Level1();

            Console.WriteLine("\nLevel 2");
            Level2();

            Console.WriteLine("\nLevel 3");
            Level3();
        }


        static void Level1()
        {
            HashTable table = new HashTable(11);

            table.InsertNoCollision(
                new Rectangle(0,0,3,2)); 

            table.InsertNoCollision(
                new Rectangle(0,0,4,3));

            table.InsertNoCollision(
                new Rectangle(0,0,5,4));

            table.InsertNoCollision(
                new Rectangle(0,0,6,2));

            table.Print();
        }


        static void Level2()
        {
            HashTable table = new HashTable(7);

            table.InsertDoubleHash(
                new Rectangle(0,0,3,2));

            table.InsertDoubleHash(
                new Rectangle(0,0,5,5)); 

            table.InsertDoubleHash(
                new Rectangle(0,0,4,3)); 

            table.InsertDoubleHash(
                new Rectangle(0,0,6,4));

            table.Print();
        }


        static void Level3()
        {
            HashTable table = new HashTable(7);

            table.InsertDoubleHash(new Rectangle(0,0,2,2)); 
            table.InsertDoubleHash(new Rectangle(0,0,3,4)); 
            table.InsertDoubleHash(new Rectangle(0,0,5,2));
            table.InsertDoubleHash(new Rectangle(0,0,7,3));

            Console.WriteLine("Before deletion:");
            table.Print();

            double limitArea = 11;

            table.DeleteByArea(limitArea);

            Console.WriteLine("\nAfter deletion (area < 11):");
            table.Print();
        }
    }


    class Rectangle
    {
        public int x1,y1,x2,y2;

        public Rectangle(int x1, int y1, int x2, int y2)
        {
            this.x1=x1;
            this.y1=y1;
            this.x2=x2;
            this.y2=y2;
        }

        public int Width()
        {
            return Math.Abs(x2-x1);
        }

        public int Height()
        {
            return Math.Abs(y2-y1);
        }

        public int Area()
        {
            return Width()*Height();
        }

        public int Perimeter()
        {
            return 2*(Width()+Height());
        }

        public void Print()
        {
            Console.Write(
              $"Rect(({x1},{y1}),({x2},{y2})) " +
              $"S={Area()} P={Perimeter()}"
            );
        }
    }


    class HashTable
    {
        private Rectangle[] table;

        public HashTable(int size)
        {
            table = new Rectangle[size];
        }


        private int Hash1(int key)
        {
            return key % table.Length;
        }


        private int Hash2(int key)
        {
            return 1 + (key % (table.Length-1));
        }


        public void InsertNoCollision(Rectangle r)
        {
            int key = r.Perimeter();

            int index = Hash1(key);

            if(table[index]==null)
                table[index]=r;
            else
                Console.WriteLine("Collision!");
        }


        public void InsertDoubleHash(Rectangle r)
        {
            int key = r.Perimeter();

            int h1 = Hash1(key);
            int h2 = Hash2(key);

            for(int i=0; i<table.Length; i++)
            {
                int index =
                    (h1 + i*h2) % table.Length;

                if(table[index]==null)
                {
                    table[index]=r;
                    return;
                }
            }

            Console.WriteLine("Table is full.");
        }


        public void DeleteByArea(double limit)
        {
            for(int i=0;i<table.Length;i++)
            {
                if(table[i]!=null &&
                   table[i].Area() < limit)
                {
                    table[i]=null;
                }
            }
        }


        public void Print()
        {
            for(int i=0;i<table.Length;i++)
            {
                Console.Write($"[{i}] ");

                if(table[i]==null)
                {
                    Console.WriteLine("empty");
                }
                else
                {
                    table[i].Print();
                    Console.WriteLine();
                }
            }
        }
    }
}