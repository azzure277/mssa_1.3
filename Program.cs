namespace mssa_1._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                bool continueCalculating = true;
                while (continueCalculating)
                {
                    Console.WriteLine("Shape Area Calculator");
                    Console.WriteLine("---------------------");
                    Console.WriteLine("1. Calculate Triangle Area");
                    Console.WriteLine("2. Calculate Square Area");
                    Console.WriteLine("3. Calculate Rectangle Area");
                    Console.WriteLine("4. Exit");
                    Console.WriteLine("---------------------");
                    Console.Write("Enter your choice: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            CalculateTriangleArea();
                            break;
                        case "2":
                            CalculateSquareArea();
                            break;
                        case "3":
                            CalculateRectangleArea();
                            break;
                        case "4":
                            continueCalculating = false;
                            Console.WriteLine("Exiting program.");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                    Console.WriteLine(); // Add a newline for better readability
                }
            }

            static void CalculateTriangleArea()
            {
                Console.Write("Enter the base of the triangle: ");
                double baseValue = GetValidDoubleInput();

                Console.Write("Enter the height of the triangle: ");
                double height = GetValidDoubleInput();

                double area = (baseValue * height) / 2;
                Console.WriteLine($"The area of the triangle is: {area}");
            }

            static void CalculateSquareArea()
            {
                Console.Write("Enter the side length of the square: ");
                double side = GetValidDoubleInput();

                double area = side * side;
                Console.WriteLine($"The area of the square is: {area}");
            }

            static void CalculateRectangleArea()
            {
                Console.Write("Enter the length of the rectangle: ");
                double length = GetValidDoubleInput();

                Console.Write("Enter the width of the rectangle: ");
                double width = GetValidDoubleInput();

                double area = length * width;
                Console.WriteLine($"The area of the rectangle is: {area}");
            }

            static double GetValidDoubleInput()
            {
                double value;
                while (!double.TryParse(Console.ReadLine(), out value))
                {
                    Console.Write("Invalid input. Please enter a valid number: ");
                }
                return value;
            }
        }
    }
}
    

