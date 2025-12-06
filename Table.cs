using System;
using System.Diagnostics;

public class Table
{
	private string[] columns;
    private List<string[]> datas;

    private List<string> tableHeader;
    private List<List<string>> tableRows;
    private string noDataMessage = "";

    public Table(string[] columns)
	{
		this.columns = columns;
	}

    public void SetData(List<string[]> datas)
    {
        this.datas = datas;
    }

    public void SetData(List<string[]> datas, string noDataMessage)
    {
        this.datas = datas;
        this.noDataMessage = noDataMessage;
    }

    public void MakeATable()
	{ // to set the header into the table
        tableHeader = MakeARow(columns);
        tableRows = new List<List<string>>();
        foreach (string[] data in datas)
        {
            tableRows.Add(MakeARow(data));
        }
        
	}

    private void MakeALine()
    {
        Console.WriteLine(new string(' ', Console.WindowWidth));
    }

	public List<string> MakeARow (string[] data)
	{ // this method is to transfor data to a string
        string[] rowData = new string[data.Length];
        Array.Copy(data, rowData, data.Length);
        List<string> lines = new List<string>();
        int currentWidth = Console.WindowWidth;
        Debug.WriteLine("currentWidth: " + currentWidth);
        int columnWidth = (currentWidth / rowData.Length) - 2;
        int emptyColumnNum = 0;
        do
        {
            string line = "";
            emptyColumnNum = 0;
            for (int i = 0; i < rowData.Length; i++)
            {
                if (rowData[i].Length == 0)
                {
                    line += new string(' ', columnWidth+1);
                    emptyColumnNum++;
                    line += "|";
                }
                else if (rowData[i].Length <= columnWidth)
                {
                    int endIndex = rowData[i].Length;
                    string restSpace = new string(' ', columnWidth - endIndex);
                    line += " " + (rowData[i].Substring(0, endIndex) + restSpace);
                    rowData[i] = "";
                    line += "|";
                    emptyColumnNum++;
                }
                else if (rowData[i].Length > columnWidth)
                {
                    if (rowData[i][columnWidth - 1] == ' ' || rowData[i][columnWidth] == ' ' ||
                        rowData[i][columnWidth - 1] == '-' || rowData[i][columnWidth] == '-')
                    {
                        line += " " + rowData[i].Substring(0, columnWidth);
                        rowData[i] = rowData[i].Substring(columnWidth);
                    }
                    else
                    {
                        line += " " + (rowData[i].Substring(0, columnWidth - 1) + "-");
                        rowData[i] = rowData[i].Substring(columnWidth - 1);
                    }
                    line += "|";
                }
            }
            Debug.WriteLine("First:" + rowData[0]);
            Debug.WriteLine("emptyColumnNum:" + emptyColumnNum);
            Debug.WriteLine("lines.Count:" + lines.Count);
            lines.Add(line);
        } while (emptyColumnNum < rowData.Length);
        return lines;
    }

	public void renderTable ()
	{
        if (tableRows.Count == 0)
        { // it means no data
            Console.ForegroundColor = ConsoleColor.DarkRed;
            noDataMessage = noDataMessage == "" ? "There is no data." : noDataMessage;
            Console.WriteLine();
            Console.WriteLine(noDataMessage);
            Console.ForegroundColor = ConsoleColor.White;
        } 
        else
        {
            // render table header at the first
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            foreach (string line in tableHeader)
            {
                Console.WriteLine(line.Substring(0, line.Length - 1) + " ");
            }
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            
            // render all the rows
            Console.ForegroundColor = ConsoleColor.Black;
            for (int i = 0; i < tableRows.Count; i++)
            {
                List<string> tableRow = tableRows[i];
                if (i.IsEven())
                {
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Gray;
                }
                foreach (string line in tableRow)
                {
                    Console.WriteLine(line.Substring(0, line.Length - 1) + " ");
                }
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
        }
    }
}
