using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using FitnessTrackerProgram_AaryaMaitra_BS_IT.Models;

namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Utilities
{
    public static class Account_Manager
    {
        // Better file paths using AppData folder
        private static readonly string UsersFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FitnessTracker", "users.txt");
        private static readonly string UsersDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FitnessTracker");

        private static List<User> users = new List<User>();
        private static Dictionary<string, int> failedLoginAttempts = new Dictionary<string, int>();
        private static Dictionary<string, DateTime> lockoutEndTime = new Dictionary<string, DateTime>();
        const int maxAttempts = 3;
        static readonly TimeSpan lockoutDuration = TimeSpan.FromMinutes(10);

        public static User CurrentUser { get; private set; }

        static Account_Manager()
        {
            InitializeDatabase();
            Load_Users();
        }

        private static void InitializeDatabase()
        {
            try
            {
                // Create directory if it doesn't exist
                if (!Directory.Exists(UsersDirectory))
                {
                    Directory.CreateDirectory(UsersDirectory);
                    Console.WriteLine($"Created database directory: {UsersDirectory}");
                }

                // Create users file if it doesn't exist
                if (!File.Exists(UsersFilePath))
                {
                    File.Create(UsersFilePath).Close();
                    Console.WriteLine($"Created users database file: {UsersFilePath}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to initialize database: {ex.Message}");
            }
        }

        public static bool RegisterUser(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validation
            if (!User.IsValidUsername(username))
            {
                errorMessage = "Username can only contain alphabets and numbers";
                return false;
            }

            if (!User.IsValidPassword(password))
            {
                errorMessage = "Password must be of 12 characters (uppercase and lowercase)";
                return false;
            }

            // Check if username already exists
            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "This username already exists.";
                return false;
            }

            try
            {
                // Hash password for security
                string hashedPassword = HashPassword(password);

                var newUser = new User
                {
                    Username = username,
                    Password = hashedPassword,
                    Weight = 0.0,
                    CalorieGoal = 0.0,
                    RegistrationDate = DateTime.Now
                };

                users.Add(newUser);
                Store_Users();

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Registration failed: {ex.Message}";
                return false;
            }
        }

        public static bool LoginUser(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Check if account is locked
            if (lockoutEndTime.TryGetValue(username, out DateTime lockoutUntil))
            {
                if (DateTime.Now < lockoutUntil)
                {
                    TimeSpan remaining = lockoutUntil - DateTime.Now;
                    errorMessage = $"Account is locked. Try again in {remaining.Minutes} minutes";
                    return false;
                }
                else
                {
                    lockoutEndTime.Remove(username);
                    failedLoginAttempts.Remove(username);
                }
            }

            // Find user
            var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                errorMessage = "Invalid username or password";
                return false;
            }

            // Verify password
            if (!VerifyPassword(password, user.Password))
            {
                // Increment failed attempts
                if (!failedLoginAttempts.ContainsKey(username))
                    failedLoginAttempts[username] = 0;

                failedLoginAttempts[username]++;

                if (failedLoginAttempts[username] >= maxAttempts)
                {
                    lockoutEndTime[username] = DateTime.Now.Add(lockoutDuration);
                    errorMessage = $"Account is locked for {lockoutDuration.TotalMinutes} minutes due 3 failed attempts";
                    return false;
                }
                else
                {
                    int remainingAttempts = maxAttempts - failedLoginAttempts[username];
                    errorMessage = $"Invalid password. You have {remainingAttempts} attempts remaining";
                    return false;
                }
            }

            // Successful login - reset failed attempts
            if (failedLoginAttempts.ContainsKey(username))
                failedLoginAttempts.Remove(username);

            // FIXED: Set CurrentUser BEFORE calling LoadUserActivities
            CurrentUser = user;

            // Now safely load activities (user is not null)
            LoadUserActivities(CurrentUser);

            return true;
        }

        private static void Load_Users()
        {
            users.Clear();

            try
            {
                if (!File.Exists(UsersFilePath))
                    return;

                foreach (var line in File.ReadLines(UsersFilePath))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        var user = new User
                        {
                            Username = parts[0].Trim(),
                            Password = parts[1].Trim(),
                            Weight = double.TryParse(parts[2].Trim(), out double weight) ? weight : 0,
                            CalorieGoal = double.TryParse(parts[3].Trim(), out double goal) ? goal : 0,
                            RegistrationDate = DateTime.TryParse(parts[4].Trim(), out DateTime regDate) ? regDate : DateTime.Now
                        };
                        users.Add(user);
                    }
                }
                Console.WriteLine($"Loaded {users.Count} users from database");
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load users: {ex.Message}");
            }
        }

        public static void Store_Users()
        {
            try
            {
                using (var writer = new StreamWriter(UsersFilePath, false))
                {
                    foreach (var user in users)
                    {
                        writer.WriteLine($"{user.Username}|{user.Password}|{user.Weight}|{user.CalorieGoal}|{user.RegistrationDate:yyyy-MM-dd HH:mm:ss}");
                    }
                }
                Console.WriteLine($"Stored {users.Count} users to database");
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to store users: {ex.Message}");
            }
        }


        // Password hashing for security
        private static string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password + "FitnessTracker2025")); // Salt
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private static bool VerifyPassword(string enteredPassword, string storedHashedPassword)
        {
            string hashedEnteredPassword = HashPassword(enteredPassword);
            return hashedEnteredPassword.Equals(storedHashedPassword);
        }

        // Check if database has any users (first time run)
        public static bool HasRegisteredUsers()
        {
            return users.Count > 0;
        }

        // Get user count for statistics
        public static int GetUserCount()
        {
            return users.Count;
        }

        public static void AddActivityRecord(Activity_Recrods record)
        {
            CurrentUser?.AddActivity(record);
            SaveUserActivities(CurrentUser);
        }

        public static void Logout()
        {
            if (CurrentUser != null)
            {
                SaveUserActivities(CurrentUser);
                CurrentUser = null;
            }
        }

        // FIXED: Added null check to prevent the exception
        private static void LoadUserActivities(User user)
        {
            // Guard clause - if user is null, do nothing
            if (user == null)
                return;

            string file = Path.Combine(UsersDirectory, $"{user.Username}_activities.txt");
            user.ActivityHistory.Clear();

            if (!File.Exists(file))
                return;

            try
            {
                var activities = Fitness_Activity.GetAllActivities();
                foreach (string line in File.ReadAllLines(file))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split('|');
                    if (parts.Length >= 7)
                    {
                        Fitness_Activity activity = null;
                        string activityName = parts[1].Trim();
                        activity = activities.FirstOrDefault(a => a.Name.Equals(activityName, StringComparison.OrdinalIgnoreCase));

                        if (activity != null)
                        {
                            try
                            {
                                var record = new Activity_Recrods
                                {
                                    Date = DateTime.Parse(parts[0]),
                                    Activity = activity,
                                    Metric1Value = double.Parse(parts[2]),
                                    Metric2Value = double.Parse(parts[3]),
                                    Metric3Value = double.Parse(parts[4]),
                                    CalorieBurned = double.Parse(parts[5]),
                                    Duration = double.Parse(parts[6])
                                };
                                user.AddActivity(record);
                            }
                            catch (Exception ex)
                            {
                                // Skip invalid activity records
                                Console.WriteLine($"Error parsing activity record: {ex.Message}");
                                continue;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading activities for user {user.Username}: {ex.Message}");
            }
        }

        // FIXED: Added null check to prevent exceptions
        public static void SaveUserActivities(User user)
        {
            // Guard clause - if user is null, do nothing
            if (user == null)
                return;

            try
            {
                string file = Path.Combine(UsersDirectory, $"{user.Username}_activities.txt");
                using (var writer = new StreamWriter(file))
                {
                    foreach (var record in user.ActivityHistory)
                    {
                        writer.WriteLine($"{record.Date:yyyy-MM-dd HH:mm:ss}|{record.Activity.Name}|{record.Metric1Value}|{record.Metric2Value}|{record.Metric3Value}|{record.CalorieBurned}|{record.Duration}");
                    }
                }
                Store_Users(); // Update user data
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving activities for user {user.Username}: {ex.Message}");
            }
        }

    }

}
