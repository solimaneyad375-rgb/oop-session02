namespace oop_assignament_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*theory 1
            * question1
            * 1\
            *  class is a refernce type adn the dafult to making large projects
            *  struct is a value type and the default to making small projects
            *  2\ because class allow to make inheritance and polymorphism and struct not allow to make inheritance and polymorphism
            *  question2
            *  1\ Shipment class is the parent class
            *  2\ ExpressShipment class is the child class
            *  3\ tracking code is the member that inherited from Shipment class to ExpressShipment class
            *  4/ to make code reusable and to avoid code duplication
            */
            //part 2 : practical
            DeliveryCenter center = new DeliveryCenter();
            Console.WriteLine("enter center name:");
            center.CenterName = Console.ReadLine();
            Console.WriteLine("enter tracking code:");
            string trackingCode = Console.ReadLine();
            Console.WriteLine("enter description:");
            string description = Console.ReadLine();
            Console.WriteLine("enter weight:");
            decimal weight = decimal.Parse(Console.ReadLine());
            Console.WriteLine("enter delivery fee:");
            decimal deliveryFee = decimal.Parse(Console.ReadLine());
            Console.WriteLine("enter destination:");
            Console.WriteLine("enter city:");
            string city = Console.ReadLine();
            Console.WriteLine("enter street:");
            string street = Console.ReadLine();
            Console.WriteLine("enter building number:");
            int buildingNumber = int.Parse(Console.ReadLine());
            DeliveryAddress destination = new DeliveryAddress(city,street,buildingNumber);
           
            Console.WriteLine("center name: " + center.CenterName);
            Console.WriteLine("tracking code: " + trackingCode);
            Console.WriteLine("description: " + description);
            Console.WriteLine("weight: " + weight);
            Console.WriteLine("delivery fee: " + deliveryFee);
            Console.WriteLine("destination: " + destination.GetFullAddress());

            StandardShipment standardShipment = new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
            center.addShipment(standardShipment);
            Console.WriteLine("enter extra fee:");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            ExpressShipment expressShipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
            center.addShipment(expressShipment);

            
            Console.WriteLine("enter destination country:");
            string destinationCountry = Console.ReadLine();
            Console.WriteLine("enter customs fee:");
            decimal customsFee = decimal.Parse(Console.ReadLine());
            InternationalShipment internationalShipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, destination,destinationCountry,customsFee);
            center.addShipment(internationalShipment);
            center.PrintAllShipments();

        }
    }
}
