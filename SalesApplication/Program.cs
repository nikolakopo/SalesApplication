using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;

namespace SalesApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string filepath = @"..\..\..\Files\Sales.txt";
            string[] lines = File.ReadAllLines(filepath);

            DataTable dtSales = new DataTable("Sales");
            DataColumn dtColumn = new DataColumn();
            dtColumn.ColumnName = "DateOfSale";
            dtColumn.DataType = typeof(DateTime);
            dtSales.Columns.Add(dtColumn);
            dtColumn = new DataColumn();
            dtColumn.ColumnName = "SaleAmount";
            dtColumn.DataType = typeof(decimal);
            dtSales.Columns.Add(dtColumn);

            foreach (string line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    string[] data = line.Split("##");

                    dtSales.Rows.Add(Convert.ToDateTime(data[0]), Convert.ToDecimal(data[1], CultureInfo.InvariantCulture));
                }
            }


            Console.WriteLine("Press A to get the average of earnings for a range of years.");
            Console.WriteLine("Press B to get the standard deviation of earnings within a specific year.");
            Console.WriteLine("Press C to get the standard deviation of earnings for a range of years.");
            Console.WriteLine("Press E to exit the application.");

            string userInput = Console.ReadLine();

            while (userInput.ToUpper() != "A" && userInput.ToUpper() != "B" && userInput.ToUpper() != "C" && userInput.ToUpper() != "E")
            {
                Console.WriteLine("Press A to get the average of earnings for a range of years.");
                Console.WriteLine("Press B to get the standard deviation of earnings within a specific year.");
                Console.WriteLine("Press C to get the standard deviation of earnings for a range of years.");
                Console.WriteLine("Press E to exit the application");
                userInput = Console.ReadLine();
            }

            while (userInput.ToUpper() == "A" || userInput.ToUpper() == "B" || userInput.ToUpper() == "C")
            {
                if (userInput.ToUpper() == "A")
                {
                    Console.WriteLine("Give a start year.");
                    string startYear = Console.ReadLine();
                    int startYearInt;
                    while (!int.TryParse(startYear, out startYearInt))
                    {
                        Console.WriteLine("Give a valid start year.");
                        startYear = Console.ReadLine();
                    }

                    Console.WriteLine("Give an end year.");
                    string endYear = Console.ReadLine();
                    int endYearInt;
                    while (!int.TryParse(endYear, out endYearInt))
                    {
                        Console.WriteLine("Give a valid end year.");
                        endYear = Console.ReadLine();
                    }

                    while (startYearInt > endYearInt)
                    {
                        Console.WriteLine("Start year must be less than end year.");
                        Console.WriteLine("Give a start year.");
                        startYear = Console.ReadLine();

                        while (!int.TryParse(startYear, out startYearInt))
                        {
                            Console.WriteLine("Give a valid start year.");
                            startYear = Console.ReadLine();
                        }

                        Console.WriteLine("Give an end year.");
                        endYear = Console.ReadLine();

                        while (!int.TryParse(endYear, out endYearInt))
                        {
                            Console.WriteLine("Give a valid end year.");
                            endYear = Console.ReadLine();
                        }
                    }

                    List<int> years = new List<int>();
                    for (int year = startYearInt; year <= endYearInt; year++)
                    {
                        years.Add(year);
                    }

                    List<decimal> amounts = new List<decimal>();

                    foreach (DataRow dr in dtSales.Rows)
                    {
                        if (years.Contains(Convert.ToDateTime(dr["DateOfSale"]).Year))
                        {
                            amounts.Add(Convert.ToDecimal(dr["SaleAmount"]));
                        }
                    }

                    if (amounts.Count == 0)
                    {
                        Console.WriteLine("No sales found for the specific range of years.");
                    }
                    else
                    {
                        Console.WriteLine("The average earnings from year " + startYearInt + " to year " + endYearInt + " is " + GetAverage(amounts));
                    }
                }
                else if (userInput.ToUpper() == "B")
                {
                    Console.WriteLine("Give a year.");
                    string year = Console.ReadLine();
                    int yearInt;
                    while (!int.TryParse(year, out yearInt))
                    {
                        Console.WriteLine("Give a valid year.");
                        year = Console.ReadLine();
                    }

                    List<decimal> amounts = new List<decimal>();

                    foreach (DataRow dr in dtSales.Rows)
                    {
                        if (Convert.ToDateTime(dr["DateOfSale"]).Year == yearInt)
                        {
                            amounts.Add(Convert.ToDecimal(dr["SaleAmount"]));
                        }
                    }

                    if (amounts.Count == 0)
                    {
                        Console.WriteLine("No sales found for the specific year.");
                    }
                    else
                    {
                        Console.WriteLine("The standard deviation of earnings in year " + year + " is " + GetStandardDeviation(amounts));
                    }
                }
                else if (userInput.ToUpper() == "C")
                {
                    Console.WriteLine("Give a start year.");
                    string startYear = Console.ReadLine();
                    int startYearInt;
                    while (!int.TryParse(startYear, out startYearInt))
                    {
                        Console.WriteLine("Give a valid start year.");
                        startYear = Console.ReadLine();
                    }

                    Console.WriteLine("Give an end year.");
                    string endYear = Console.ReadLine();
                    int endYearInt;
                    while (!int.TryParse(endYear, out endYearInt))
                    {
                        Console.WriteLine("Give a valid end year.");
                        endYear = Console.ReadLine();
                    }

                    while (startYearInt > endYearInt)
                    {
                        Console.WriteLine("Start year must be less than end year.");
                        Console.WriteLine("Give a start year.");
                        startYear = Console.ReadLine();

                        while (!int.TryParse(startYear, out startYearInt))
                        {
                            Console.WriteLine("Give a valid start year.");
                            startYear = Console.ReadLine();
                        }

                        Console.WriteLine("Give an end year.");
                        endYear = Console.ReadLine();

                        while (!int.TryParse(endYear, out endYearInt))
                        {
                            Console.WriteLine("Give a valid end year.");
                            endYear = Console.ReadLine();
                        }
                    }

                    List<int> years = new List<int>();

                    for (int year = startYearInt; year <= endYearInt; year++)
                    {
                        years.Add(year);
                    }

                    List<decimal> amounts = new List<decimal>();

                    foreach (DataRow dr in dtSales.Rows)
                    {
                        if (years.Contains(Convert.ToDateTime(dr["DateOfSale"]).Year))
                        {
                            amounts.Add(Convert.ToDecimal(dr["SaleAmount"]));
                        }
                    }

                    if (amounts.Count == 0)
                    {
                        Console.WriteLine("No sales found for the specific range of years.");
                    }
                    else
                    {
                        Console.WriteLine("The standard deviation of earnings from year " + startYearInt + " to year " + endYearInt + " is " + GetStandardDeviation(amounts));
                    }
                }

                Console.WriteLine("Press A to get the average of earnings for a range of years.");
                Console.WriteLine("Press B to get the standard deviation of earnings within a specific year.");
                Console.WriteLine("Press C to get the standard deviation of earnings for a range of years.");
                Console.WriteLine("Press E to exit the application.");

                userInput = Console.ReadLine();

                while (userInput.ToUpper() != "A" && userInput.ToUpper() != "B" && userInput.ToUpper() != "C" && userInput.ToUpper() != "E")
                {
                    Console.WriteLine("Press A to get the average of earnings for a range of years.");
                    Console.WriteLine("Press B to get the standard deviation of earnings within a specific year.");
                    Console.WriteLine("Press C to get the standard deviation of earnings for a range of years.");
                    Console.WriteLine("Press E to exit the application.");
                    userInput = Console.ReadLine();
                }
            }

        }

        public static decimal GetAverage(List<decimal> numbers)
        {
            decimal sum = 0;
            foreach (decimal num in numbers)
            {
                sum = sum + num;
            }

            return Math.Round(sum / numbers.Count, 2);
        }
        public static decimal GetStandardDeviation(List<decimal> numbers)
        {
            decimal sum = 0;
            decimal average = GetAverage(numbers);
            foreach (decimal num in numbers)
            {
                sum = sum + Convert.ToDecimal(Math.Pow(Convert.ToDouble((num - average)), 2));
            }

            return Convert.ToDecimal(Math.Round(Math.Sqrt(Convert.ToDouble(sum / numbers.Count)), 2));
        }

    }
}
