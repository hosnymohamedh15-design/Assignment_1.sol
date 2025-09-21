namespace Assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1-
            //Console.WriteLine("Enter a number");
            //int.TryParse(Console.ReadLine(),out int num);
            //Console.WriteLine($"The num is : {num}");
            #endregion
            #region 2-
            // Console.WriteLine("Enter a string contains non-numeric characters ");
            //int num= Convert.ToInt32(Console.ReadLine());//do not run because FormatException
            // Console.WriteLine($"The num is : {num}");
            #endregion
            #region 3-
            //float num = 2.345f;// it will take 4 bytes because float is 32 bit
            //float num2 = 3.456f;
            //float sum = num + num2;
            //Console.WriteLine($"The sum is : {sum}");   
            //float product = num * num2;
            //Console.WriteLine($"The product is : {product}");
            // it will work 
            #endregion
            #region 4-
            //Console.WriteLine("Enter a string");
            //string? str =Console.ReadLine();
            //string subStr = str.Substring(0, 5);
            //Console.WriteLine($"The substring is : {subStr}");

            #endregion
            #region 5-
            //int num1 = 5;
            //int num2 = 10;
            //num1=num2;
            //Console.WriteLine($"num1 is : {num1}");
            //num2 = 20;
            //Console.WriteLine($"num1 is : {num1}");//10 because int is value type not reference type so it can not see the change in num2
            #endregion
            #region 6-
            //test t1 = new test();
            //test t2 = new test();
            //t1.num = 5;
            //t2.num = 10;
            //t1 = t2;
            //Console.WriteLine($"t1.num is : {t1.num}");
            //t2.num = 20;
            //Console.WriteLine($"t1.num1 is : {t1.num}");

            #endregion
            #region 7-
            //Console.WriteLine("Enter a string");
            //string? s1=Console.ReadLine();
            //string? s2 = Console.ReadLine();
            //Console.WriteLine($"s1 + s2 = {s1+s2}");
            #endregion
            #region 8-
            //Console.WriteLine("Enter a principal");
            //int.TryParse(Console.ReadLine(), out int principal);
            //Console.WriteLine("Enter a rate");  
            //float.TryParse(Console.ReadLine(), out float rate);
            //Console.WriteLine("Enter a time");
            //int.TryParse(Console.ReadLine(), out int time);
            //float simpleInterest = (principal * rate * time) / 100;
            //Console.WriteLine($"The simple interest is : {simpleInterest}");

            #endregion
            #region 9-
            //Console.WriteLine("Enter a Weight in kilograms ");
            //double.TryParse(Console.ReadLine(), out double weight);
            //Console.WriteLine("Enter a Height in meters");
            //double.TryParse(Console.ReadLine(), out double height);
            //double bmi = weight / (height * height);
            //Console.WriteLine($"The BMI is : {bmi}");

            #endregion
            #region 10-
            //Console.WriteLine("Enter a temperature in Celsius");
            //int.TryParse(Console.ReadLine(), out int temperature);
            //string result = temperature < 10 ? "Just Cold": temperature > 30 ? "Just Hot"
            //        : "Just Good";
            //Console.WriteLine(result);
            #endregion
            #region 11-
            //Console.WriteLine("Enter a date");
            //DateTime.TryParse(Console.ReadLine(), out DateTime date);
            //Console.WriteLine($"Today’s date : {date:dd/MM/yyyy}");
            #endregion
            #region 12-
            //c)	 The event is on 06/14/2024
            #endregion
            #region 13-
            //f)	A value 1 will be assigned to d.
            #endregion
            #region 14-
            //d)	6 1
            #endregion
            #region 15-
            //d)	7 7
            #endregion
        }
    }
}
