namespace ConsoleApp10
{
   
    public delegate void Func(string str);

    
    public class MyClass
    {
        public string Text { get; set; }

        public MyClass(string str)
        {
            Text = str;
        }

        public void Space(string str)
        {
            for (int i = 0; i < str.Length; i++)
            {
                Console.Write(str[i]);

                if (i != str.Length - 1)
                {
                    Console.Write("_");
                }
            }

            Console.WriteLine();
        }

        public void Reverse(string str)
        {
            for (int i = str.Length - 1; i >= 0; i--)
            {
                Console.Write(str[i]);
            }

            Console.WriteLine();
        }
    }

    
    public class Run
    {
        public void runFunc(Func funcDell, string argument)
        {
            funcDell.Invoke(argument);
        }
    }

    
    internal class Program
    {
        public static void Main()
        {
            Console.WriteLine("Enter string");
            var str = Console.ReadLine();

            MyClass cls = new MyClass(str);

            Func funcDell = new Func(cls.Space);
            funcDell += cls.Reverse;

            Run run = new Run();
            run.runFunc(funcDell, str);
        }
    }
}
