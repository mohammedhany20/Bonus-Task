namespace Bonus_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Enter Vehicle Type : 1 car , 2 Motorcycle , 3 Truck");
            int VehicleType = Convert.ToInt32(Console.ReadLine());
            int Pricehours=0;
            
            switch(VehicleType)
            {
                case 1:
                    Console.WriteLine("car ,Price Per hour  = 10  ");
                    break;
                case 2:
                    Console.WriteLine("Motorcycle ,Price Per hour  = 5 ");
                    break;
                    case 3:
                    Console.WriteLine("Truck  , Price Per hour  = 20 ");
                    break; 
                    default : Console.WriteLine("Invalid");
                    break;
                    
            }
           
          
            Console.WriteLine("Enter Parking Hours :");
            Console.WriteLine("First 2 Hours --> Normal Price , Hours Above 2 --> +50% Per Extra Hour ");
            
            int Parkinghour = Convert.ToInt32(Console.ReadLine());
            int Total = 0;
            if(Parkinghour <= 2)
            {
                Console.WriteLine($"Normal Price{Total= Parkinghour* Pricehours}");
            }
            else if(Parkinghour > 2)
            {
                Console.WriteLine("+50% Per Extra Hour");
            }
            Console.WriteLine("Do You Membership ?  1 No Membership , 2 Silver , 3 Gold  ");
            int Membership = Convert.ToInt32(Console.ReadLine());
            switch(Membership)
            {
                case 1:
                    Console.WriteLine("No Membership , Discount 0%");
                    break;  
                case 2:
                    Console.WriteLine("Silver , Discount 10%");
                    break;  
                case 3:
                    Console.WriteLine("Gold , Discount 20%");
                    break;  
            }



        }
    }
}
