using System;

namespace GenericRepository
{
    // Generic Repository - the <T> means it works with ANY table class
    // "where T : BaseEntity" means only classes that inherit BaseEntity are allowed
    public class Repository<T> where T : BaseEntity
    {
        // Pretends to add a record to the database
        public string Add(T entity)
        {
            return "Add";
        }

        // Pretends to update a record in the database
        public string Update(T entity)
        {
            return "Update";
        }

        // Pretends to delete a record from the database
        public string Delete(T entity)
        {
            return "Delete";
        }

        // Pretends to get all records from the database
        public string GetAll()
        {
            return "GetAll";
        }
    }
}