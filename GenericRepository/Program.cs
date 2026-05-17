using System;

namespace GenericRepository
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a repository that works with Customer
            Repository<Customer> repo = new Repository<Customer>();

            // Create a test customer
            Customer customer = new Customer();
            customer.Id = 1;
            customer.Name = "John";

            // Test all 4 methods
            Console.WriteLine(repo.Add(customer));     // prints: Add
            Console.WriteLine(repo.Update(customer));  // prints: Update
            Console.WriteLine(repo.Delete(customer));  // prints: Delete
            Console.WriteLine(repo.GetAll());          // prints: GetAll
        }
    }
}