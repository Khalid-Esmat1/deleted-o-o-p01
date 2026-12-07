namespace deleted_o_o_p01
{
    internal class Program
    {
        public struct DeliveryAddress
        {
            public string city {  get; set; }
            public string street { get; set;}
            public int buildingNumber { get; set;}

            public DeliveryAddress()
            {
                city = "";
                street = "";
                buildingNumber = 0;
            }
            public string GetFullAddress()
            {
                return $"{city} , {street} , {buildingNumber}";
            }

        }
       public class Shipment
        {
            private string _trackingCode = string.Empty;

            private string _description = string.Empty;
            private double _weight;
            private decimal _deliveryFee;
            DeliveryAddress Destination {  get; set; }

            public string TrackingCode
            {
                get => _trackingCode;
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _trackingCode = value;
                }
            }
            public string Description {
                get => _description;
              set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _description = value;
                }
            }
            public double Weight
            {
                get => _weight;
                set
                {
                    if (value > 0)
                        _weight = value;
                }
            }
            public decimal DeliveryFee
            {
                get => _deliveryFee;
                private set
                {
                    if (_deliveryFee > 0)
                        _deliveryFee = value;
                }
            }
            public decimal EstimatedCost
            {
                get => DeliveryFee + (decimal)(Weight * 5);
            }

            public Shipment(string trackingCode , string description , double weight , 
                decimal deliveryFee , DeliveryAddress destination)
            {
                _trackingCode = trackingCode;
                _description = description;
                _weight = weight;
                _deliveryFee = deliveryFee;
                Destination = destination;
            }
            public Shipment(string trackingCode)  
                :this(trackingCode , "Unknown" , 1 , 50 , default)
            {
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0) _deliveryFee = newFee;
                else Console.WriteLine("Delivery fee must be greater than 0");
            }

            public void PrintShipment()
            {
                Console.WriteLine($"TrackingCode : {TrackingCode}\n" +
                    $"Description : {Description} \n Weight : {Weight} \n " +
                    $"Delivery fee : {DeliveryFee} \n Estimated Cost : {EstimatedCost}");
            }


        }

        static void Main(string[] args)
        {
            #region Q01
            // a) the DeliveryAddress will not change , because it is a value type.
            // b) any change will affect on the two variable , because it is a reference type.
            #endregion

            #region Q02
            /* a)
             *      1 - all data is public , anyone can access and modify it.
             *      2 - there is no validation for weight variable to accept only positive value.
             *      3-  delivery fee can be calculted from weight and make it private.
             */

            /* b)
             *     maintance => if we make the delivery fee private and make method to return the value from 
             *     weight , so when the weight will change at any time there is no need to edit 
             *     the delivery fee.
             *     
             *     security => making some of fields private due to its importance and 
             *     preventing any change on it.
             */
            #endregion

            #region Q03
            DeliveryAddress firstAddress = new DeliveryAddress();
            firstAddress.city = "Hurghada";
            firstAddress.street = "sheri";
            firstAddress.buildingNumber = 0;

            DeliveryAddress secondAddress = firstAddress;
            secondAddress.city = "Cairo";
            secondAddress.street = "26 july";
            secondAddress.buildingNumber = 5;

            //Console.WriteLine(firstAddress.GetFullAddress());
            //Console.WriteLine(secondAddress.GetFullAddress());

            #endregion

            
        }
    }
}
