namespace oop2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /* a) What is the difference between a class and a struct?
               Answer: A class is a reference type (stored on the heap, copying it copies the
               reference, supports inheritance, default value is null). A struct is a value type
               (copying it creates an independent copy, does not support inheritance).

               b) Why are classes more suitable than structs for large applications?
               Answer: Classes support inheritance and polymorphism, so code can be reused and
               extended. Large objects are passed by reference, so they are not copied again and
               again, and one object can be shared and updated from many places. */
            #endregion


            #region Q2
            /* a) Which class is the parent class?   Answer: Shipment
               b) Which class is the child class?    Answer: ExpressShipment
               c) What members are inherited by ExpressShipment?
                  Answer: The TrackingCode property (all accessible members of Shipment).
                  Constructors are not inherited.
               d) Why is inheritance better than duplicating the same code in multiple classes?
                  Answer: It removes duplication, so a fix or change is made in one place only,
                  the code is shorter and easier to maintain, and it models the "is-a" relation. */
            #endregion


            #region 1. Create DeliveryCenter and read its name
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.CenterName = InputHelper.ReadNonEmptyString("Enter Delivery Center Name: ");
            Console.WriteLine();
            #endregion


            #region 2. Read and create the three shipments
            Console.WriteLine("--- Standard Shipment Data ---");
            StandardShipment standardShipment = ReadStandardShipment();

            Console.WriteLine("--- Express Shipment Data ---");
            ExpressShipment expressShipment = ReadExpressShipment();

            Console.WriteLine("--- International Shipment Data ---");
            InternationalShipment internationalShipment = ReadInternationalShipment();
            #endregion

            #region 3. Add the shipments to the delivery center
            AddToCenter(deliveryCenter, standardShipment);
            AddToCenter(deliveryCenter, expressShipment);
            AddToCenter(deliveryCenter, internationalShipment);
            Console.WriteLine();
            #endregion

            #region 4. Print all shipments
            Console.WriteLine("========================================");
            Console.WriteLine("Delivery Center : " + deliveryCenter.CenterName);
            Console.WriteLine("========================================");
            deliveryCenter.PrintAllShipments();
            #endregion

            #region 5. Search using the tracking code indexer
            string searchCode = InputHelper.ReadNonEmptyString("Enter Tracking Code to Search: ");
            Shipment? foundShipment = deliveryCenter[searchCode];
            if (foundShipment != null)
            {
                Console.WriteLine("Shipment found: " + foundShipment.TrackingCode + " - " + foundShipment.Description);
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();
            #endregion

            #region 6. Remove one shipment
            string removeCode = InputHelper.ReadNonEmptyString("Enter Tracking Code to Remove: ");
            if (deliveryCenter.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();
            #endregion

            #region 7. Print the remaining shipments
            Console.WriteLine("========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("========================================");
            deliveryCenter.PrintAllShipments();
            #endregion

        }


        #region Helper methods
        static DeliveryAddress ReadAddress()
        {
            string city = InputHelper.ReadNonEmptyString("City: ");
            string street = InputHelper.ReadNonEmptyString("Street: ");
            int buildingNumber = InputHelper.ReadPositiveInt("Building Number: ");
            return new DeliveryAddress(city, street, buildingNumber);
        }

        static StandardShipment ReadStandardShipment()
        {
            string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
            string description = InputHelper.ReadNonEmptyString("Description: ");
            decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
            decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();
            Console.WriteLine();

            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        }

        static ExpressShipment ReadExpressShipment()
        {
            string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
            string description = InputHelper.ReadNonEmptyString("Description: ");
            decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
            decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();
            decimal extraFee = InputHelper.ReadNonNegativeDecimal("Extra Fee: ");
            Console.WriteLine();

            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
        }

        static InternationalShipment ReadInternationalShipment()
        {
            string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
            string description = InputHelper.ReadNonEmptyString("Description: ");
            decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
            decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();
            string destinationCountry = InputHelper.ReadNonEmptyString("Destination Country: ");
            decimal customsFee = InputHelper.ReadNonNegativeDecimal("Customs Fee: ");
            Console.WriteLine();

            return new InternationalShipment(trackingCode, description, weight, deliveryFee,
                                             destination, destinationCountry, customsFee);
        }

        static void AddToCenter(DeliveryCenter deliveryCenter, Shipment shipment)
        {
            if (deliveryCenter.AddShipment(shipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Delivery center is full.");
            }
        }
        #endregion
    }
}