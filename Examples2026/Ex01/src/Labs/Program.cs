using System.ComponentModel.DataAnnotations;
using Labs.Utils;

namespace Labs
{
    public class Program
    {
        public static void Main(string[] args)
        {            
            if (args.Length == 0)
            {
                Console.WriteLine("HELP:");
                Console.WriteLine("    --task - task number");
                Console.WriteLine("    -x - value of X");
                Console.WriteLine("    -y - value of Y");
                Console.WriteLine("    -z - value of Z");
            }

            try
            {
                int iTask = IOUtils.GetArg<int>("--task", new AndExpression(new GreaterThan(0), new LessThan(2)));
                    iTask = IOUtils.GetArg<int>("--task", new GreaterThan(0).And(new LessThan(2)));
                    iTask = IOUtils.GetArg<int>("--task", ValidateMenuItem);
                    iTask = IOUtils.GetArg<int>("--task", (value) =>
                    {
                        if (menuItem <= 0 && menuItem >= 2)
                        {
                            throw new ValidationException("MenuItem not found");
                        }
                    });
                
                if (iTask == 1)
                {
                    Console.WriteLine("Calculator will here");
                }
                else
                {
                    Console.WriteLine("ERROR: Task {0} not found.", iTask);
                }
            } 
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: Value {0} is not integer", parameters["--task"]);
            }

            void foo(int val)
            {
                if (val == 0)
                {
                    Console.WriteLine("Нельзя делить на 0");
                    return;
                }
                if (val < 0)
                {
                    Console.WriteLine("Val должен быть больше 0");
                    return;
                }
                //...
                
            }
        }

        public void ValidateMenuItem(int menuItem)
        {
            if (menuItem <= 0 && menuItem >= 2)
            {
                throw new ValidationException("MenuItem not found");
            }
        }
    }
}