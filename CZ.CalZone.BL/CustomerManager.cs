using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.BL
{
    public class CustomerManager
    {
        //protected DbContextOptions<CalZoneEntities> options;
        //public static int Insert(Customer entity, bool rollback = false)
        //{
        //    try
        //    {
        //        int results = 0;
        //        using (CalZoneEntities dc = new CalZoneEntities(options))
        //        {
        //            IDbContextTransaction transaction = null!;
        //            if (rollback) transaction = dc.Database.BeginTransaction();
        //            //Make a new row
        //            tblCustomer row = new tblCustomer();
        //            //Set the properties on the row from the entity
        //            row.FirstName = entity.FirstName;
        //            row.LastName = entity.LastName;
        //            row.Birthdate = entity.Birthdate;
        //            row.Email = entity.Email;
        //            row.Phone = entity.Phone;
        //            row.Height = entity.Height;
        //            row.Weight = entity.Weight;
        //            row.ActivityLevel = entity.ActivityLevel;
        //            row.Username = entity.Username;
        //            row.Id = Guid.NewGuid();
        //            //IMPORTANT!! DO NOT FORGET TO BACKFILL THE ID
        //            entity.Id = row.Id;
        //            //Add the row to the table
        //            dc.tblCustomers.Add(row);
        //            //Commit the changes
        //            results = dc.SaveChanges();
        //            if (rollback) transaction.Rollback();
        //        }
        //        return results;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
        //public static int Update(Customer entity, bool rollback = false)
        //{
        //    try
        //    {
        //        int results = 0;
        //        using (CalZoneEntities dc = new CalZoneEntities())
        //        {
        //            IDbContextTransaction transaction = null!;
        //            if (rollback) transaction = dc.Database.BeginTransaction();
        //            tblCustomer row = dc.tblCustomers.FirstOrDefault(e => e.Id == entity.Id)!;
        //            if (row != null)
        //            {
        //                //Set the properties on the row from the entity
        //                row.FirstName = entity.FirstName;
        //                row.LastName = entity.LastName;
        //                row.CustomerId = entity.CustomerId;

        //                results = dc.SaveChanges();
        //                if (rollback) transaction.Rollback();
        //            }
        //            else
        //            {
        //                throw new Exception("Row was not found.");
        //            }
        //        }
        //        return results;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
        //public static int Delete(int id, bool rollback = false)
        //{
        //    try
        //    {
        //        int results = 0;
        //        using (CalZoneEntities dc = new CalZoneEntities())
        //        {
        //            IDbContextTransaction transaction = null!;
        //            if (rollback) transaction = dc.Database.BeginTransaction();
        //            tblCustomer row = dc.tblCustomers.FirstOrDefault(e => e.Id == id)!;
        //            dc.tblCustomers.Remove(row);
        //            results = dc.SaveChanges();
        //            if (rollback) transaction.Rollback();
        //        }
        //        return results;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
        //public static List<Customer> Load(int? id = null)
        //{
        //    try
        //    {
        //        List<Customer> entities = new List<Customer>();
        //        using (CalZoneEntities dc = new CalZoneEntities())
        //        {
        //            (from e in dc.tblCustomers
        //             where (e.Id == id || id == null)
        //             select new
        //             {
        //                 e.Id,
        //                 e.FirstName,
        //                 e.LastName,
        //                 e.CustomerId
        //             })
        //             .ToList()
        //             .ForEach(entity => entities.Add(new Customer
        //             {
        //                 Id = entity.Id,
        //                 FirstName = entity.FirstName,
        //                 LastName = entity.LastName,
        //                 CustomerId = entity.CustomerId
        //             }));
        //        }
        //        return entities;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
        //public static Customer LoadById(int id)
        //{
        //    try
        //    {
        //        var entity = Load(id).FirstOrDefault()!;
        //        entity.Advisors = AdvisorManager.Load(entity.Id);
        //        return entity;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
    }
}
