namespace CZ.CalZone.BL
{
    public class LoginFailureException : Exception
    {
        public LoginFailureException() : base("Cannot log in with these credentials.")
        {
        }

        public LoginFailureException(string message) : base(message)
        {
        }
    }

    public class UserManager : GenericManager<tblUser>
    {
        public UserManager(DbContextOptions<CalZoneEntities> options, ILogger logger) : base(options, logger) { }
        public UserManager(DbContextOptions<CalZoneEntities> options) : base(options) { }
        public static string GetHash(string password)
        {
            using (var hasher = SHA256.Create())
            {
                var hashbytes = Encoding.UTF8.GetBytes(password);
                return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
            }
        }

        public async Task<Guid> InsertAsync(User user, bool rollback = false)
        {
            try
            {
                user.Password = GetHash(user.Password);
                tblUser row = Map<User, tblUser>(user);
                return await base.InsertAsync(row,
                                              e => e.Username == user.Username,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(User user, bool rollback = false)
        {
            try
            {
                tblUser row = Map<User, tblUser>(user);
                return await base.UpdateAsync(row,
                                              e => e.Username == user.Username,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public new async Task<User?> LoadByIdAsync(Guid id)
        {
            tblUser? row = await base.LoadByIdAsync(id);
            if (row == null)
                return null;

            return Map<tblUser, User>(row);
        }

        public async Task<List<User>> LoadAsync()
        {
            try
            {
                List<User> rows = new List<User>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblUser, User>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> Login(User user)
        {
            try
            {
                if (!string.IsNullOrEmpty(user.Username))
                {
                    if (!string.IsNullOrEmpty(user.Password))
                    {
                        using (CalZoneEntities dc = new CalZoneEntities(options))
                        {
                            tblUser tblUser = dc.tblUsers.FirstOrDefault(u => u.Username == user.Username)!;
                            if (tblUser != null)
                            {
                                if (tblUser.Password == GetHash(user.Password))
                                {
                                    // Login successful
                                    user.Id = tblUser.Id;
                                    user.Username = tblUser.Username;
                                    return true;
                                }
                                else
                                {
                                    throw new LoginFailureException();
                                }
                            }
                            else
                            {
                                throw new LoginFailureException("Username was not found.");
                            }
                        }
                    }
                    else
                    {
                        throw new LoginFailureException("Password was not entered.");
                    }
                }
                else
                {
                    throw new LoginFailureException("Username was not entered.");
                }
            }
            catch (LoginFailureException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
