List<int> data = new List<int>();

int? largest = null;
int? smallest = null;

string[] menuList = new string[]
{
    "P  - Print numbers",
    "A  - Add a number",
    "M  - Display mean",
    "SR - Sort elements",
    "SW - Swap elements",
    "S  - Display smallest",
    "L  - Display largest",
    "F  - Find a number",
    "C  - Clear the whole list",
    "Q  - Quit"
};

bool isRunning = true;

while (isRunning)
{
    int width = 33;
    int left = (Console.WindowWidth - width) / 2;

    Console.ForegroundColor = ConsoleColor.DarkGreen;

    Console.SetCursorPosition(left, Console.CursorTop);
    Console.WriteLine($"╔═ Options {new string('═', width - 10)}╗");

    for (int i = 0; i < menuList.Length; i++)
    {
        Console.SetCursorPosition(left, Console.CursorTop);
        Console.WriteLine($"║ {menuList[i].PadRight(width - 2)} ║");
    }

    Console.SetCursorPosition(left, Console.CursorTop);
    Console.WriteLine($"╚{new string('═', width)}╝");

    Console.ResetColor();

    Console.Write("Inset Option: ");

    string option = Console.ReadLine();

    if (option == null)
    {
        continue;
    }

    string top = $"╔{new string('═', width)}╗";
    string leftSide = "║ ";
    string rightSide = "║";
    string bottom = $"╚{new string('═', width)}╝";

    switch (option.ToUpper())
    {
        //Print
        case "P":
            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            if (data.Count < 1)
            {
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine($"{leftSide}{"[]".PadRight(width - 2)} {rightSide}");

                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine(bottom);

                break;
            }

            string printResult = "[ ";

            for (int i = 0; i < data.Count; i++)
            {
                printResult += $"{data[i]},";
            }

            printResult += "]";

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{printResult.PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //Add
        case "A":
            Console.Write("Insert A Number: ");

            int addNumber = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            for (int i = 0; i < data.Count; i++)
            {
                if (addNumber == data[i]) found = true;
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            if (found)
            {
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine($"{leftSide}{$"{addNumber} already exists".PadRight(width - 2)} {rightSide}");
            }
            else
            {
                if (smallest == null || smallest > addNumber)
                {
                    smallest = addNumber;
                }

                if (largest == null || largest < addNumber)
                {
                    largest = addNumber;
                }

                data.Add(addNumber);

                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine($"{leftSide}{$"{addNumber} added successfully".PadRight(width - 2)} {rightSide}");
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //Mean
        case "M":
            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            if (data.Count < 1)
            {
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine($"{leftSide}{"[]".PadRight(width - 2)} {rightSide}");

                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine(bottom);

                break;
            }

            int sum = 0;

            for (int i = 0; i < data.Count; i++)
            {
                sum += data[i];
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{$"the mean is: {sum / data.Count}".PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //Sort
        case "SR":

            if (data.Count < 1)
            {
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine(top);

                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine($"{leftSide}{"List is empty".PadRight(width - 2)} {rightSide}");

                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine(bottom);
                break;
            }

            Stack<int> stack = new();

            stack.Push(0);
            stack.Push(data.Count - 1);

            while (stack.Count > 0)
            {
                int high = stack.Pop();
                int low = stack.Pop();

                if (low >= high)
                    continue;

                int pivot = data[high];
                int i = low - 1;

                for (int j = low; j < high; j++)
                {
                    if (data[j] < pivot)
                    {
                        i++;

                        int temp = data[i];
                        data[i] = data[j];
                        data[j] = temp;
                    }
                }

                i++;

                int tempPivot = data[i];
                data[i] = data[high];
                data[high] = tempPivot;

                int pivotIndex = i;

                if (pivotIndex - 1 > low)
                {
                    stack.Push(low);
                    stack.Push(pivotIndex - 1);
                }

                if (pivotIndex + 1 < high)
                {
                    stack.Push(pivotIndex + 1);
                    stack.Push(high);
                }
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            string sortResult = "Sorted => [ ";

            for (int i = 0; i < data.Count; i++)
            {
                sortResult += $"{data[i]},";
            }

            sortResult += "]";

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{sortResult.PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //Swap
        case "SW":
            Console.Write("insert first number: ");

            int firstNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("insert second number: ");

            int secondNumber = Convert.ToInt32(Console.ReadLine());

            int firstNumberIndex = -1;
            int secondNumberIndex = -1;

            for (int i = 0; i < data.Count; i++)
            {
                if (data[i] == firstNumber)
                {
                    firstNumberIndex = i;
                }
                else if (data[i] == secondNumber)
                {
                    secondNumberIndex = i;
                }

                if (firstNumberIndex != -1 && secondNumberIndex != -1)
                {
                    break;
                }
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            if (firstNumberIndex == -1)
            {
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine($"{leftSide}{"First number not exist".PadRight(width - 2)} {rightSide}");
            }
            else if (secondNumberIndex == -1)
            {
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine($"{leftSide}{"Second number not exist".PadRight(width - 2)} {rightSide}");
            }
            else
            {
                data[firstNumberIndex] = secondNumber;
                data[secondNumberIndex] = firstNumber;

                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine($"{leftSide}{"Numbers swapped successfully".PadRight(width - 2)} {rightSide}");
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //smallest
        case "S":
            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            string smallestResponse = $"smallest number: {smallest}";

            if (smallest == null)
            {
                smallestResponse = "[]";
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{smallestResponse.PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //largest
        case "L":
            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            string largestResponse = $"largest number: {largest}";

            if (largest == null)
            {
                largestResponse = "[]";
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{largestResponse.PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //Find
        case "F":
            Console.Write("insert number: ");

            int findNumber = Convert.ToInt32(Console.ReadLine());

            int index = -1;

            for (int i = 0; i < data.Count; i++)
            {
                if (findNumber == data[i])
                {
                    index = i;

                    break;
                }

            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            string findResponse = "";

            findResponse = $"Number found at {index}";

            if (index == -1)
            {
                findResponse = $"Number {findNumber} not found";
            }

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{findResponse.PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //clear
        case "C":
            data.Clear();
            smallest = null;
            largest = null;

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{"Data cleaned successfully".PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //quit
        case "Q":
            isRunning = false;

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{"Thanks, Bye Bye *_*".PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;

        //unknown 
        default:
            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(top);

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine($"{leftSide}{"Sorry, try again please".PadRight(width - 2)} {rightSide}");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(bottom);
            break;
    }

    Console.ReadKey();
}