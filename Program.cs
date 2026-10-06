namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----

            // TODO 1: declare a variable called userName that holds your name.
            //         Text needs the type string.
            string userName = "Puran"; 

            // TODO 2: declare a variable called luckyNumber holding your
            //         favourite single-digit number. A whole number is int.
            int luckyNumber = 3; 
            // TODO 3: print ONE line that reads exactly:
            //         Hello, <your name>! Your lucky number is <the number>.
            //         Use string interpolation, not the + operator.
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");


                        // ---- Task 2: constants ----

            // TODO 2: create a Circle object and print Circle.PI.
            //         PI is a constant, so you read it through the class
            //         name rather than through an object.
            Circle circle1 = new Circle();
            Console.WriteLine(Circle.PI);
    
         

            // TODO 3: now write this on a line of its own:
            //             Circle.PI = 3.15;
            //         then build and read the error.
            //         When you have read it, delete the line again so the
            //         remaining tasks still run.

                        // ---- Task 3: data types and type conversion ----

            byte tiny = 200;
            short small = 30000;

            // TODO 4: declare one variable for each of these types and give
            //         it a sensible value:
            //             int, long, float, double, decimal, char, bool
            int numInt = 42;
            long numLong = 8888888888888888888;
            float numFloat = 20.00f;
            double numDouble = 2.1234;
            decimal numDecimal = 2.1234567m;
            char testChar = 'P';
            bool testBool = true;

            // TODO 5: convert the number 42 into a string, storing the
            //         result in a new variable.
            String numintstr = Convert.ToString(numInt);
            Console.WriteLine(numintstr);



            // TODO 6: convert the string "3.14" into a double, storing the
            //         result in a new variable.
            double newPI = Convert.ToDouble(3.14);
            Console.WriteLine(newPI);

            // These two lines are done for you as a model.
            Console.WriteLine($"byte   = {tiny}      (type: byte)");
            Console.WriteLine($"short  = {small}     (type: short)");

            // TODO 7: print one labelled line for each of the remaining
            //         variables, including the two you converted.
            //         Keep the spacing so the columns line up.
            Console.WriteLine($"int    = {numInt}     (type: int)");
            Console.WriteLine($"long   = {numLong}     (type: long)");            
            Console.WriteLine($"float  = {numFloat}     (type: float)");
            Console.WriteLine($"double = {numDouble}     (type: double)");
            Console.WriteLine($"decimal = {numDecimal}     (type: decimal)");
            Console.WriteLine($"char   = {testChar}     (type: char)");
            Console.WriteLine($"bool   = {testBool}     (type: bool)");
            Console.WriteLine($"string = {numintstr}     (type: string)");
            Console.WriteLine($"double = {newPI}     (type: double)");



        }
    }
}
