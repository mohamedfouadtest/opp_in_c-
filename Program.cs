using commn545;
namespace PRO1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Engine engine = new Engine() { HordePower = 1, Type = "Diesel" };
            Vehicle vec = new Vehicle(55, 2010, engine);
            //Vehicle.Engine.Type = 5; التنفيذ الفعلى لى علاقه compostion
            Console.WriteLine(vec.GetInfo());
            //encapucaltion
            vec.setyear(2012);
            vec.setmodel(23);
            //prop
            vec.Year = 2013;
            vec.MOdel = 88;
            Console.WriteLine(vec.GetInfo());
            //override
            Console.WriteLine(vec.ToString());



        }
    }
}
