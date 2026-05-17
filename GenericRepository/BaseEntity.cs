using System;

namespace GenericRepository
{
    // This is the parent class - all table classes must inherit from this
    public class BaseEntity
    {
        public int Id { get; set; }  // every table has an Id
    }
}