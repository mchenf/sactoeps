using sactoeps.core;

namespace sactoeps
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var gs = new GraphService();


            var messages = gs.GetInboxAsync().GetAwaiter().GetResult();

            foreach (var m in messages)
            {
                Console.WriteLine(m.Subject);
            }

            Console.WriteLine("EXIT 0");
        }
    }
}
