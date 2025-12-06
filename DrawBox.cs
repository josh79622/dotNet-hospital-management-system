using System;

/* this class is used for making the header of each page */
public class DrawBox
{
    private int positionX, positionY, width, length;
    private char[,] grids;
    public DrawBox(int x, int y, int w, int l)
    {
        positionX = x; positionY = y; width = w; length = l;
        grids = new char[x + w, y + l];
        initializeBox();
    }

    // this method is to make an empty box
    private void initializeBox()
    {
        //Console.WriteLine("", 
        for (int y = 0; y < grids.GetLength(1); y++) 
        {
            for (int x = 0; x < grids.GetLength(0); x++)
            {
                if (x == positionX) // the start point of the box
                {
                    if (y == positionY)
                    {
                        grids[x, y] = '╔';
                    }
                    else if (y == positionY + length - 1)
                    {
                        grids[x, y] = '╚';
                    }
                    else if (y > positionY)
                    {
                        grids[x, y] = '║';
                    }
                }
                else if (x == positionX + width - 1)
                {
                    if (y == positionY)
                    {
                        grids[x, y] = '╗';
                    }
                    else if (y == positionY + length - 1)
                    {
                        grids[x, y] = '╝';
                    }
                    else if (y > positionY)
                    {
                        grids[x, y] = '║';
                    }
                }
                else if (x > positionX)
                {
                    if (y == positionY)
                    {
                        grids[x, y] = '═';
                    }
                    else if (y == positionY + length - 1)
                    {
                        grids[x, y] = '═';
                    }
                    else if (y > positionY)
                    {
                        grids[x, y] = ' ';
                    }
                }
                else if (x < positionX)
                {
                    grids[x, y] = ' ';
                }
            }
        }

    }

    // after maknig an empty box, this method can put words inside
    public void insertWords(string words, int x, int y)
    {
        for (int i = 0; i < words.Length; i++)
        {
            try
            {
                grids[i + x, y] = words[i];
            } catch (IndexOutOfRangeException e)
            {
                // ...
            } 
        }
    }

    // this method can make a horizontal line in the box
    public void addALine(int y)
    {
        for (int i = 1; i + positionX < grids.GetLength(0) - 1; i++)
        {
            grids[i + positionX, y] = '-';
        }
    }

    // This method can render them out.
    public void print()
    {
        for (int y = 0; y < grids.GetLength(1); y++)
        {
            for (int x = 0; x < grids.GetLength(0); x++)
            {
                Console.Write(grids[x, y]);
            }
            Console.Write('\n');
        }
    }
}
