namespace Part_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] numbers = { 1, 5, 3, 6, 11, 2, 15, 21, 13, 12, 10 };



            //var outputNumbers = numbers
            //    .Where(numbers => numbers > 5)
            //    .OrderByDescending(n => n);

            //foreach (var number in outputNumbers)
            //    {
            //    Console.WriteLine(number.ToString());
            //}
            //Console.ReadLine();

            //FileInfo[] files = new DirectoryInfo(@"C:\Windows").GetFiles();

            //var query = from item in files
            //            where item.Length > 100000
            //            orderby item.Length descending, item.Name
            //            select new MyFileInfo
            //            {
            //                Name = item.Name,
            //                Length = item.Length,
            //                CreationTime = item.CreationTime
            //            };

            //Console.WriteLine("{0, -40}{1,6} MB {2}", "Filenames", "Size", "Creation Date");

            //foreach (MyFileInfo item in query)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.ReadLine();

            //FileInfo[] files = new DirectoryInfo(@"C:\Windows").GetFiles();

            //var query = from item in files
            //            where item.Length > 100000
            //            orderby item.Length descending, item.Name
            //            select new 
            //            {
            //                Name = item.Name,
            //                Length = item.Length,
            //                CreationTime = item.CreationTime
            //            };

            //Console.WriteLine("Filename\tSize\t\tCreation Date");

            //foreach (var item in query)
            //{
            //    Console.WriteLine("{0} \t{1} bytes,\t{2}", item.Name, item.Length, item.CreationTime);
            //}
            //Console.ReadLine();

            //FileInfo[] files = new DirectoryInfo(@"C:\Windows").GetFiles();

            //var query = files
            //    .Where(f => f.Length > 10000)
            //    .OrderBy(f => f.Length).ThenBy(f => f.Name)
            //    .Select(f => new
            //    {
            //        Name = f.Name,
            //        Length = f.Length,
            //        CreationTime = f.CreationTime
            //    });

            //Console.WriteLine("Filename\tSize\t\tCreation Date");

            //foreach (var item in query)
            //{
            //    Console.WriteLine("{0} \t{1} bytes,\t{2}", item.Name, item.Length, item.CreationTime);
            //}
            //Console.ReadLine();

            //int[] numbers = { 1, 5, 3, 6, 10, 12, 8};
            //var query = numbers
            //    .Select(n => DoubleIt(n));

            //Console.WriteLine("Before the foreach loop");

            //foreach (var item in query)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.ReadLine();

            //var query1 = from number in numbers
            //             orderby number descending
            //             select number;

            //var query2 = from number in query1
            //             where number < 8
            //             select number;

            //var query3 = from number in query2
            //select DoubleIt(number);   

            //var query1 = numbers
            //    .OrderByDescending(n => n);

            //var query2 = query1
            //    .Where(n => n < 8);

            //var query3 = query2
            //    .Select(n => DoubleIt(n));



            //foreach (var item in query3)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.ReadLine();

            //string[] names = { "Mary", "Joseph", "Michael", "Sarah", "Margaret", "John" };

            //sort alphabetically
            //var query = names
            //    .OrderBy(n => n);
            //foreach (var name in query)
            //    {
            //    Console.WriteLine(name);
            //    }

            //only select names with M
            //var query = names
            //    .Where(n => n.StartsWith("M"))
            //    .OrderBy(n => n);
            //foreach (var name in query)
            //    {
            //    Console.WriteLine(name);
            //}

            //create query to select names with city like dublin or galway
            List<Customer> customers = GetCustomers();
            var query = customers
                .Where(c => c.City == "Dublin" || c.City == "Galway")
                .OrderBy(c => c.Name);
            foreach (var customer in query)
                {
                Console.WriteLine(customer.Name + " from " + customer.City);
            }
        }

        private static List<Customer> GetCustomers()
        {
            Customer c1 = new Customer { Name = "Tom", City = "Dublin" };
            Customer c2 = new Customer { Name = "Sarah", City = "Cork" };
            Customer c3 = new Customer { Name = "Jack", City = "Dublin" };
            Customer c4 = new Customer { Name = "Hannah", City = "Galway" };
            Customer c5 = new Customer { Name = "Paul", City = "Cork" };

            List<Customer> customers = new List<Customer> { c1, c2, c3, c4, c5 };

            return customers;
        }

        private static int DoubleIt(int value)
        {
            Console.WriteLine("About to double the number " + value.ToString());
            return value * 2;
        }
    }
}
