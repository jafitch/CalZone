using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.BL
{
    public static class UserManager
    {
        private static string GetHash(string password)
        {
            var hasher = SHA1.Create();
            var hasbytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(hasher.ComputeHash(hasbytes));
        }

        public static bool Login(User user)
        {
            try
            {
                if (!string.IsNullOrEmpty(user.Username))
                {
                    if (!string.IsNullOrEmpty(user.Password))
                    {
                        //We have a userId and password, so we can attempt to login
                        using CalZoneEntities dc = new();
                        tblUser? row = dc.tblUsers.FirstOrDefault(e => e.Id == user.Id);
                        if (row != null)
                        {
                            if (row.Password == GetHash(user.Password))
                            {
                                //Login successful
                               

                                return true;
                            }
                            else
                            {
                                throw new LoginFailureException("Password is incorrect.");
                            }
                        }
                        else
                        {
                            throw new LoginFailureException("User was not found.");
                        }
                    }
                    else
                    {
                        throw new LoginFailureException("Password is required.");
                    }
                }
                else
                {
                    throw new LoginFailureException("UserName is required.");
                }

            }
            catch (Exception)
            {

                throw;
            }
        }
        public static int Insert(User entity, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (CalZoneEntities dc = new CalZoneEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();
                    //Make a new row
                    tblUser row = new tblUser();
                    //Set the properties on the row from the entity
                    row.Username = entity.Username;
                    row.Id=Guid.NewGuid();
                    row.Password = GetHash(entity.Password);

                    //IMPORTANT!! DO NOT FORGET TO BACKFILL THE ID
                    entity.Id = row.Id;
                    //Add the row to the table
                    dc.tblUsers.Add(row);
                    //Commit the changes
                    results = dc.SaveChanges();
                    if (rollback) transaction.Rollback();
                }
                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static int Update(User entity, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (CalZoneEntities dc = new CalZoneEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();
                    tblUser row = dc.tblUsers.FirstOrDefault(e => e.Id == entity.Id)!;
                    if (row != null)
                    {
                        //Set the properties on the row from the entity
                        row.Username = entity.Username;
                        row.Id = entity.Id;
                        row.Password = entity.Password;
                        results = dc.SaveChanges();
                        if (rollback) transaction.Rollback();
                    }
                    else
                    {
                        throw new Exception("Row was not found.");
                    }
                }
                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static int Delete(Guid id, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (CalZoneEntities dc = new CalZoneEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();
                    tblUser row = dc.tblUsers.FirstOrDefault(e => e.Id == id)!;
                    dc.tblUsers.Remove(row);
                    results = dc.SaveChanges();
                    if (rollback) transaction.Rollback();
                }
                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static List<User> Load(Guid? id = null)
        {
            try
            {
                List<User> entities = new List<User>();
                using (CalZoneEntities dc = new CalZoneEntities())
                {
                    (from e in dc.tblUsers
                     where (e.Id == id || id == null)
                     select new
                     {
                         e.Id,
                         e.Username,
                         e.Password
                     })
                     .ToList()
                     .ForEach(entity => entities.Add(new User
                     {
                         Id = entity.Id,
                         Username = entity.Username,
                         Password = entity.Password
                     }));
                }
                return entities;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static User LoadById(Guid id)
        {
            try
            {
                var entity = Load(id).FirstOrDefault()!;

                return entity;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
    public class LoginFailureException : Exception
    {
        // Add a default error message
        public LoginFailureException() : base("Cannot log in with these credentials.  No soup for you!")
        {
        }

        public LoginFailureException(string? message) : base(message)
        {
        }

        public LoginFailureException(string? message, Exception? innerException) : base(message, innerException)
        {
        }

    }
}
