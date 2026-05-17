using System;

namespace GenericRepository
{
    // Customer represents a database table
    // It MUST inherit BaseEntity because of our constraint
    public class Customer : BaseEntity
    {
        public string Name { get; set; }  // customer has a name
    }
}