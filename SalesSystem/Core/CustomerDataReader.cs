namespace SalesSystem.Core;

internal class CustomerDataReader
{
    public IEnumerable<Customer> GetCustomers()
    {
        return new[]
        {
            new Customer { Id = 1, Name = "Mohammed Ahmed Elmahdy", Category = CustomerCategory.Gold },
            new Customer { Id = 2, Name = "Ibrahim Khalid Elnaggar", Category = CustomerCategory.Silver },
            new Customer { Id = 3, Name = "New Customer", Category = CustomerCategory.New },
          new Customer { Id = 4, Name = "Customer" }

        };
    }
}

