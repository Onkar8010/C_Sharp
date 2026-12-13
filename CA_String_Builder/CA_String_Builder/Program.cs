using System.Text;

namespace CA_String_Builder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str = "programming";
            var count = 0;

            StringBuilder output =new StringBuilder();
            foreach (char ch in str)
            {

                if(ch=='r')
                {
                    count++;

                    if(count == 1)
                    {
                        output.Append('$');
                    }
                    else
                    {
                        output.Append(ch);

                    }
                }
                else
                {
                    output.Append(ch);
                }
                
            }
            string  outputstring = output.ToString();
            Console.WriteLine(outputstring);

        }
    }
}
