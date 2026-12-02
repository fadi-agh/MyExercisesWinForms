using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BankManagementSystem
{
    class Program
    {
        const string FileName = "ClientFile.txt";
        const string Separator = "#//#";
        const string UsersFileName = "Users.txt";

        public class ClientInfo
        {
            public string AccountNumber { get; set; }
            public string PinCode { get; set; }
            public string Name { get; set; }
            public string PhoneNumber { get; set; }
            public double AccountBalance { get; set; }
            public bool MarkForDelete { get; set; } = false;
        }

        public class UserInfo
        {
            public string UserName { get; set; }
            public string Password { get; set; }
            public int Permissions { get; set; }
            public bool MarkForDelete { get; set; } = false;
        }

        [Flags]
        enum MainMenuPermissions
        {
            eAll = -1,
            pListClients = 1,
            pAddNewClient = 2,
            pDeleteClient = 4,
            pUpdateClients = 8,
            pFindClient = 16,
            pTransactions = 32,
            pManageUsers = 64
        }

        enum MainMenuOptions
        {
            eShowClients = 1,
            eAddNewClient = 2,
            eDeleteClient = 3,
            eUpdateClient = 4,
            eFindClient = 5,
            eTransactionMenu = 6,
            eManageUsers = 7,
            Logout = 8
        }

        enum TransactionsOptions
        {
            eDeposit = 1,
            eWithdraw = 2,
            eTotalBalances = 3,
            eMainMenu = 4
        }

        enum ManageUserOptions
        {
            eListUsers = 1,
            eAddNewUser = 2,
            eDeleteUser = 3,
            eUpdateUser = 4,
            eFindUser = 5,
            eMainMenu2 = 6
        }

        static UserInfo CurrentUser = new UserInfo();

        // ==================== Input Helper Methods ====================
        static int ReadNumberInRange(string message, int from, int to)
        {
            int num;
            do
            {
                Console.Write(message);
                while (!int.TryParse(Console.ReadLine(), out num))
                {
                    Console.Write(message);
                }
                Console.WriteLine();
            } while (num < from || num > to);
            return num;
        }

        static char ReadChar(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            return string.IsNullOrEmpty(input) ? 'n' : input[0];
        }

        static string ReadString(string message)
        {
            Console.Write(message);
            return Console.ReadLine()?.Trim() ?? "";
        }

        // ==================== Client Data Handling ====================->
        static ClientInfo ConvertLineToRecord(string line)
        {
            string[] words = line.Split(new string[] { Separator }, StringSplitOptions.None);
            return new ClientInfo
            {
                AccountNumber = words[0],
                PinCode = words[1],
                Name = words[2],
                PhoneNumber = words[3],
                AccountBalance = double.Parse(words[4])
            };
        }


        static string ConvertRecordToLine(ClientInfo client, string separator)
        {
            return $"{client.AccountNumber}{separator}{client.PinCode}{separator}{client.Name}{separator}{client.PhoneNumber}{separator}{client.AccountBalance}";
        }
        static List<ClientInfo> LoadRecordFromFileToList(string fileName)
        {
            List<ClientInfo> listFileData = new List<ClientInfo>();
            if (File.Exists(fileName))
            {
                string[] lines = File.ReadAllLines(fileName);
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        listFileData.Add(ConvertLineToRecord(line));
                    }
                }
            }
            return listFileData;
        }


        static void SaveRecordsToFile(List<ClientInfo> clients, string fileName)
        {
            List<string> lines = new List<string>();
            foreach (var client in clients)
            {
                if (!client.MarkForDelete)
                {
                    lines.Add(ConvertRecordToLine(client, Separator));
                }
            }
            File.WriteAllLines(fileName, lines);
        }

        // ==================== Client Operations ====================
        static void PrintClientRecord(ClientInfo client)
        {
            Console.WriteLine($"| {client.AccountNumber,-15}| {client.PinCode,-15}| {client.Name,-30}| {client.PhoneNumber,-12}| {client.AccountBalance,-12}");
        }

        static void PrintAllClientsData(List<ClientInfo> clients)
        {
            Console.WriteLine($"\n\t\t\t\t_Client List ({clients.Count}) Client(s)_");
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------");
            Console.WriteLine($"| {"AccountNumber",-15}| {"PinCode",-15}| {"Name",-30}| {"PhoneNumber",-12}| {"AccountBalance",-12}");
            Console.WriteLine("--------------------------------------------------------------------------------------------------");
            if (clients.Count == 0)
            {
                Console.WriteLine("\t\t\t\nNo clients Available In The System...\n");
            }
            else
            {
                foreach (var client in clients)
                {
                    PrintClientRecord(client);
                }
            }
            Console.WriteLine("--------------------------------------------------------------------------------------------------");
        }

        static bool DoesFindClient(string accountNumber, List<ClientInfo> clients)
        {
            return clients.Any(c => c.AccountNumber == accountNumber);
        }

        static ClientInfo ReadNewClient()
        {
            ClientInfo client = new ClientInfo();
            List<ClientInfo> clients = LoadRecordFromFileToList(FileName);

            Console.Write("Enter Your Account Number : ");
            client.AccountNumber = Console.ReadLine()?.Trim();
            while (DoesFindClient(client.AccountNumber, clients))
            {
                Console.Write($"Client With [{client.AccountNumber}] Already Exists. Enter Another Account Number: ");
                client.AccountNumber = Console.ReadLine()?.Trim();
            }

            Console.Write("Enter Your Pin Code: ");
            client.PinCode = Console.ReadLine()?.Trim();

            Console.Write("Enter Your Name: ");
            client.Name = Console.ReadLine()?.Trim();

            Console.Write("Enter Your Phone Number: ");
            client.PhoneNumber = Console.ReadLine()?.Trim();

            Console.Write("Enter Your Account Balance: ");
            double.TryParse(Console.ReadLine(), out double balance);
            client.AccountBalance = balance;

            return client;
        }

        static void AddNewClientLine(string fileName)
        {
            ClientInfo client = ReadNewClient();
            File.AppendAllText(fileName, ConvertRecordToLine(client, Separator) + Environment.NewLine);
        }

        static void PrintRecordInStruct(ClientInfo client)
        {
            Console.WriteLine("\nThe Following Are The Client details: ");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Account Number: " + client.AccountNumber);
            Console.WriteLine("PinCode: " + client.PinCode);
            Console.WriteLine("Name: " + client.Name);
            Console.WriteLine("PhoneNumber: " + client.PhoneNumber);
            Console.WriteLine("AccountBalance: " + client.AccountBalance);
            Console.WriteLine("---------------------------------");
        }

        static bool FindClientByAccountNumber(string accountNumber, List<ClientInfo> clients, out ClientInfo clientFind)
        {
            clientFind = clients.FirstOrDefault(c => c.AccountNumber == accountNumber);
            return clientFind != null;
        }

        static bool DeleteClientByAccountNumber(string accountNumber)
        {
            List<ClientInfo> clients = LoadRecordFromFileToList(FileName);
            if (FindClientByAccountNumber(accountNumber, clients, out ClientInfo clientFind))
            {
                PrintRecordInStruct(clientFind);
                char answer = ReadChar("\nAre you sure you want Delete this Client (Y/N): ");
                if (char.ToLower(answer) == 'y')
                {
                    clientFind.MarkForDelete = true;
                    SaveRecordsToFile(clients, FileName);
                    Console.WriteLine("\nYour Delete Successfully");
                }
                return true;
            }
            Console.WriteLine($"Client With Account Number ({accountNumber}) Not Found\n");
            return false;
        }

        static ClientInfo UpdateClientInfo(string accountNumber)
        {
            ClientInfo client = new ClientInfo { AccountNumber = accountNumber };

            Console.Write("Please Enter Your Pin Code: ");
            client.PinCode = Console.ReadLine()?.Trim();

            Console.Write("Please Enter Your Name: ");
            client.Name = Console.ReadLine()?.Trim();

            Console.Write("Please Enter Your Phone Number: ");
            client.PhoneNumber = Console.ReadLine()?.Trim();

            Console.Write("Please Enter Your Account Balance: ");
            double.TryParse(Console.ReadLine(), out double balance);
            client.AccountBalance = balance;

            return client;
        }

        static bool UpdateClientByAccountNumber(string accountNumber)
        {
            List<ClientInfo> clients = LoadRecordFromFileToList(FileName);
            if (FindClientByAccountNumber(accountNumber, clients, out ClientInfo clientFind))
            {
                PrintRecordInStruct(clientFind);
                char answer = ReadChar("\nAre you sure you want Update this Client (Y/N): ");
                if (char.ToLower(answer) == 'y')
                {
                    for (int i = 0; i < clients.Count; i++)
                    {
                        if (clients[i].AccountNumber == accountNumber)
                        {
                            clients[i] = UpdateClientInfo(accountNumber);
                            break;
                        }
                    }
                    SaveRecordsToFile(clients, FileName);
                    Console.WriteLine("\nYour Update Successfully");
                }
                return true;
            }
            Console.WriteLine($"Client With Account Number ({accountNumber}) Not Found\n");
            return false;
        }

        static bool FindClient(string accountNumber)
        {
            List<ClientInfo> clients = LoadRecordFromFileToList(FileName);
            if (FindClientByAccountNumber(accountNumber, clients, out ClientInfo clientFind))
            {
                PrintRecordInStruct(clientFind);
                return true;
            }
            Console.WriteLine($"Client With Account Number ({accountNumber}) Not Found\n");
            return false;
        }

        // ==================== Transactions ====================
        static bool DepositBalance(string accountNumber)
        {
            List<ClientInfo> clients = LoadRecordFromFileToList(FileName);
            if (FindClientByAccountNumber(accountNumber, clients, out ClientInfo clientFind))
            {
                PrintRecordInStruct(clientFind);
                int deposit = ReadNumberInRange("\nPlease Enter Deposit Amount: ", 1, 10000);
                char answer = ReadChar("\nAre you sure you want Perform this Transaction (Y/N): ");
                if (char.ToLower(answer) == 'y')
                {
                    clientFind.AccountBalance += deposit;
                    SaveRecordsToFile(clients, FileName);
                    Console.WriteLine($"\n\nDone Successfully. Your Balance Become: {clientFind.AccountBalance}");
                }
                return true;
            }
            Console.WriteLine($"Client With Account Number ({accountNumber}) Not Found\n");
            return false;
        }

        static int ReadWithdrawAmount(string message, int from, double to)
        {
            int num;
            Console.Write(message);
            int.TryParse(Console.ReadLine(), out num);
            Console.WriteLine();
            while (num < from || num > to)
            {
                Console.WriteLine($"Amount Exceeds The Balance, You Can WithDraw Up : {to}");
                Console.Write(message);
                int.TryParse(Console.ReadLine(), out num);
            }
            return num;
        }

        static bool WithdrawBalance(string accountNumber)
        {
            List<ClientInfo> clients = LoadRecordFromFileToList(FileName);
            if (FindClientByAccountNumber(accountNumber, clients, out ClientInfo clientFind))
            {
                PrintRecordInStruct(clientFind);
                int withdraw = ReadWithdrawAmount("\nPlease Enter Withdraw Amount: ", 1, clientFind.AccountBalance);
                char answer = ReadChar("\nAre you sure you want Perform this Transaction (Y/N): ");
                if (char.ToLower(answer) == 'y')
                {
                    clientFind.AccountBalance -= withdraw;
                    SaveRecordsToFile(clients, FileName);
                    Console.WriteLine($"\n\nDone Successfully. Your Balance Become: {clientFind.AccountBalance}");
                }
                return true;
            }
            Console.WriteLine($"Client With Account Number ({accountNumber}) Not Found\n");
            return false;
        }

        static void PrintPartOfStructRecord(ClientInfo client)
        {
            Console.WriteLine($"| {client.AccountNumber,-15}| {client.Name,-35}| {client.AccountBalance,-15}");
        }

        static void PrintTotalBalances()
        {
            List<ClientInfo> clients = LoadRecordFromFileToList(FileName);
            double total = 0;
            Console.WriteLine($"\n\t\t\t\t_Client List ({clients.Count}) Client(s)_");
            Console.WriteLine("\n-------------------------------------------------------------------------------------------");
            Console.WriteLine($"| {"Account Number",-15}| {"Name",-35}| {"Balance",-15}");
            Console.WriteLine("-------------------------------------------------------------------------------------------");
            if (clients.Count == 0)
            {
                Console.WriteLine("\t\t\t\nNo clients Available In The System...\n");
            }
            else
            {
                foreach (var client in clients)
                {
                    PrintPartOfStructRecord(client);
                    total += client.AccountBalance;
                }
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------");
            Console.WriteLine($"\t\t\t\tTotal Balances = {total}");
        }

        // ==================== Users Data Handling ====================
        static UserInfo ConvertLineToRecordFromUsersFile(string line)
        {
            string[] words = line.Split(new string[] { Separator }, StringSplitOptions.None);
            return new UserInfo
            {
                UserName = words[0],
                Password = words[1],
                Permissions = int.Parse(words[2])
            };
        }

        static List<UserInfo> LoadRecordFromFileUsersToList(string usersFileName)
        {
            List<UserInfo> listFileData = new List<UserInfo>();
            if (File.Exists(usersFileName))
            {
                string[] lines = File.ReadAllLines(usersFileName);
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        listFileData.Add(ConvertLineToRecordFromUsersFile(line));
                    }
                }
            }
            return listFileData;
        }

        static bool FindUserByUserName(string userName, List<UserInfo> users, out UserInfo userFind)
        {
            userFind = users.FirstOrDefault(u => u.UserName == userName);
            return userFind != null;
        }

        static bool CheckUserNameAndPassword(string userName, string password, out UserInfo currentUser)
        {
            List<UserInfo> users = LoadRecordFromFileUsersToList(UsersFileName);
            if (FindUserByUserName(userName, users, out currentUser))
            {
                if (currentUser.Password == password)
                {
                    return true;
                }
            }
            return false;
        }

        static void PrintUserRecord(UserInfo user)
        {
            Console.WriteLine($"| {user.UserName,-30}| {user.Password,-30}| {user.Permissions,-15}");
        }

        static void PrintAllUsersData()
        {
            List<UserInfo> users = LoadRecordFromFileUsersToList(UsersFileName);
            Console.WriteLine($"\n\t\t\t\t_Users List ({users.Count}) User(s)_");
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------");
            Console.WriteLine($"| {"UserName",-30}| {"Password",-30}| {"Permissions",-15}");
            Console.WriteLine("--------------------------------------------------------------------------------------------------");
            if (users.Count == 0)
            {
                Console.WriteLine("\t\t\t\nNo Users Available In The System...\n");
            }
            else
            {
                foreach (var user in users)
                {
                    PrintUserRecord(user);
                }
            }
            Console.WriteLine("--------------------------------------------------------------------------------------------------");
        }

        static string ConvertRecordToLineFromUserFile(UserInfo user, string separator)
        {
            return $"{user.UserName}{separator}{user.Password}{separator}{user.Permissions}";
        }

        static int ReadPermissionsToSet()
        {
            int permissions = 0;
            char answer = ReadChar("\nDo you want to give full access? y/n? ");
            if (char.ToLower(answer) == 'y') return -1;

            if (char.ToLower(ReadChar("\nShow Client List? y/n? ")) == 'y')
                permissions += (int)MainMenuPermissions.pListClients;

            if (char.ToLower(ReadChar("\nAdd New Client? y/n? ")) == 'y')
                permissions += (int)MainMenuPermissions.pAddNewClient;

            if (char.ToLower(ReadChar("\nDelete Client? y/n? ")) == 'y')
                permissions += (int)MainMenuPermissions.pDeleteClient;

            if (char.ToLower(ReadChar("\nUpdate Client? y/n? ")) == 'y')
                permissions += (int)MainMenuPermissions.pUpdateClients;

            if (char.ToLower(ReadChar("\nFind Client? y/n? ")) == 'y')
                permissions += (int)MainMenuPermissions.pFindClient;

            if (char.ToLower(ReadChar("\nTransactions? y/n? ")) == 'y')
                permissions += (int)MainMenuPermissions.pTransactions;

            if (char.ToLower(ReadChar("\nManage Users? y/n? ")) == 'y')
                permissions += (int)MainMenuPermissions.pManageUsers;

            return permissions;
        }

        static UserInfo ReadNewUser()
        {
            UserInfo user = new UserInfo();
            List<UserInfo> users = LoadRecordFromFileUsersToList(UsersFileName);

            Console.Write("Enter Your UserName: ");
            user.UserName = Console.ReadLine()?.Trim();
            while (FindUserByUserName(user.UserName, users, out _))
            {
                Console.Write($"User With [{user.UserName}] Already Exists. Enter Another UserName: ");
                user.UserName = Console.ReadLine()?.Trim();
            }

            Console.Write("Enter Password: ");
            user.Password = Console.ReadLine()?.Trim();
            user.Permissions = ReadPermissionsToSet();
            return user;
        }

        static void AddNewUserLine(string userFileName)
        {
            UserInfo user = ReadNewUser();
            File.AppendAllText(userFileName, ConvertRecordToLineFromUserFile(user, Separator) + Environment.NewLine);
        }

        static void PrintRecordInStructFromUserFile(UserInfo user)
        {
            Console.WriteLine("\nThe Following Are The User details: ");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("UserName: " + user.UserName);
            Console.WriteLine("Password: " + user.Password);
            Console.WriteLine("Permissions: " + user.Permissions);
            Console.WriteLine("---------------------------------");
        }

        static void SaveRecordsToUserFile(List<UserInfo> users, string userFileName)
        {
            List<string> lines = new List<string>();
            foreach (var user in users)
            {
                if (!user.MarkForDelete)
                {
                    lines.Add(ConvertRecordToLineFromUserFile(user, Separator));
                }
            }
            File.WriteAllLines(userFileName, lines);
        }

        static bool DeleteUserByUserName(string userName)
        {
            List<UserInfo> users = LoadRecordFromFileUsersToList(UsersFileName);
            if (FindUserByUserName(userName, users, out UserInfo userFind))
            {
                PrintRecordInStructFromUserFile(userFind);
                char answer = ReadChar("\nAre you sure you want Delete this User (Y/N): ");
                if (char.ToLower(answer) == 'y')
                {
                    userFind.MarkForDelete = true;
                    SaveRecordsToUserFile(users, UsersFileName);
                    Console.WriteLine("\nYour Delete Successfully");
                }
                return true;
            }
            Console.WriteLine($"User With User Name ({userName}) Not Found\n");
            return false;
        }

        static UserInfo UpdateUserInfo(string userName)
        {
            UserInfo user = new UserInfo { UserName = userName };
            Console.Write("Enter Password: ");
            user.Password = Console.ReadLine()?.Trim();
            user.Permissions = ReadPermissionsToSet();
            return user;
        }

        static bool UpdateUserByUserName(string userName)
        {
            List<UserInfo> users = LoadRecordFromFileUsersToList(UsersFileName);
            if (FindUserByUserName(userName, users, out UserInfo userFind))
            {
                PrintRecordInStructFromUserFile(userFind);
                char answer = ReadChar("\nAre you sure you want Update this User (Y/N): ");
                if (char.ToLower(answer) == 'y')
                {
                    for (int i = 0; i < users.Count; i++)
                    {
                        if (users[i].UserName == userName)
                        {
                            users[i] = UpdateUserInfo(userName);
                            break;
                        }
                    }
                    SaveRecordsToUserFile(users, UsersFileName);
                    Console.WriteLine("\nYour Update Successfully");
                }
                return true;
            }
            Console.WriteLine($"User With UserName ({userName}) Not Found\n");
            return false;
        }

        static bool FindUser(string userName)
        {
            List<UserInfo> users = LoadRecordFromFileUsersToList(UsersFileName);
            if (FindUserByUserName(userName, users, out UserInfo userFind))
            {
                PrintRecordInStructFromUserFile(userFind);
                return true;
            }
            Console.WriteLine($"User With UserName ({userName}) Not Found\n");
            return false;
        }

        // ==================== Login & Permissions ====================
        static bool CheckAccessPermission(MainMenuPermissions permission)
        {
            if (CurrentUser.Permissions == (int)MainMenuPermissions.eAll)
                return true;
            return ((int)permission & CurrentUser.Permissions) == (int)permission;
        }

        static void Login()
        {
            bool loginFailed = false;
            do
            {
                Console.Clear();
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("\t\tLogin Screen");
                Console.WriteLine("-----------------------------------------\n");
                if (loginFailed)
                {
                    Console.WriteLine("Invalid UserName/Password!");
                }
                string userName = ReadString("Enter UserName: ");
                string password = ReadString("Enter Password: ");

                loginFailed = !CheckUserNameAndPassword(userName, password, out CurrentUser);
            } while (loginFailed);

            StartUserInterface();
        }

        static void ShowAccessDeniedMessage()
        {
            Console.WriteLine("\n------------------------------------");
            Console.WriteLine("Access Denied, \nYou don't Have Permission To Do this, \nPlease Contact Your Admin.");
            Console.WriteLine("------------------------------------");
        }

        // ==================== Main Menu Interfaces ====================
        static void ShowClientListInterface()
        {
            if (!CheckAccessPermission(MainMenuPermissions.pListClients))
            {
                ShowAccessDeniedMessage();
                return;
            }
            PrintAllClientsData(LoadRecordFromFileToList(FileName));
        }

        static void AddInterface()
        {
            if (!CheckAccessPermission(MainMenuPermissions.pAddNewClient))
            {
                ShowAccessDeniedMessage();
                return;
            }

            char letter;
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("\tAdd New Client Screen");
            Console.WriteLine("-------------------------------------------\n");
            do
            {
                AddNewClientLine(FileName);
                letter = ReadChar("Client Added Successfully. Do you Want To Add More Clients: Y/N ");
            } while (char.ToLower(letter) == 'y');
        }

        static void DeleteInterface()
        {
            if (!CheckAccessPermission(MainMenuPermissions.pDeleteClient))
            {
                ShowAccessDeniedMessage();
                return;
            }
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("\tDelete Client Screen");
            Console.WriteLine("----------------------------------------\n");
            string accountNum = ReadString("Please Enter Account Number: ");
            DeleteClientByAccountNumber(accountNum);
        }

        static void UpdateInterface()
        {
            if (!CheckAccessPermission(MainMenuPermissions.pUpdateClients))
            {
                ShowAccessDeniedMessage();
                return;
            }
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("\tUpdate Client info Screen");
            Console.WriteLine("-----------------------------------------\n");
            string accountNum = ReadString("Please Enter Account Number: ");
            UpdateClientByAccountNumber(accountNum);
        }

        static void FindInterface()
        {
            if (!CheckAccessPermission(MainMenuPermissions.pFindClient))
            {
                ShowAccessDeniedMessage();
                return;
            }
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("\tFind Client info Screen");
            Console.WriteLine("----------------------------------------\n");
            string accountNum = ReadString("Please Enter Account Number: ");
            FindClient(accountNum);
        }

        static void GoBackToMainMenu()
        {
            Console.WriteLine("\n\nPress any key to go back to Main Menu...");
            Console.ReadKey(true);
            StartUserInterface();
        }

        static void PerformMainMenuOption()
        {
            MainMenuOptions option = (MainMenuOptions)ReadNumberInRange("Choose What Do You Want To Do [1 to 8]: ", 1, 8);
            switch (option)
            {
                case MainMenuOptions.eShowClients:
                    Console.Clear();
                    ShowClientListInterface();
                    GoBackToMainMenu();
                    break;
                case MainMenuOptions.eAddNewClient:
                    Console.Clear();
                    AddInterface();
                    GoBackToMainMenu();
                    break;
                case MainMenuOptions.eDeleteClient:
                    Console.Clear();
                    DeleteInterface();
                    GoBackToMainMenu();
                    break;
                case MainMenuOptions.eUpdateClient:
                    Console.Clear();
                    UpdateInterface();
                    GoBackToMainMenu();
                    break;
                case MainMenuOptions.eFindClient:
                    Console.Clear();
                    FindInterface();
                    GoBackToMainMenu();
                    break;
                case MainMenuOptions.eTransactionMenu:
                    Console.Clear();
                    AtmInterface();
                    break;
                case MainMenuOptions.eManageUsers:
                    Console.Clear();
                    ManageUsersInterface();
                    break;
                case MainMenuOptions.Logout:
                    Console.Clear();
                    Login();
                    break;
            }
        }

        static void StartUserInterface()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("\t\tMain Menu Screen");
            Console.WriteLine("=============================================");
            Console.WriteLine("\t[1] Show Client List.");
            Console.WriteLine("\t[2] Add New Client.");
            Console.WriteLine("\t[3] Delete Client.");
            Console.WriteLine("\t[4] Update Client Info.");
            Console.WriteLine("\t[5] Find Client.");
            Console.WriteLine("\t[6] Transaction Menu.");
            Console.WriteLine("\t[7] Manage Users.");
            Console.WriteLine("\t[8] Logout.");
            Console.WriteLine("=============================================\n");
            PerformMainMenuOption();
        }

        // ==================== Transactions Menu Interfaces ====================
        static void DepositInterface()
        {
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("\t\tDeposit Screen");
            Console.WriteLine("-----------------------------------------\n");
            string accountNum = ReadString("Please Enter Account Number: ");
            DepositBalance(accountNum);
        }

        static void WithdrawInterface()
        {
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("\t\tWithdraw Screen");
            Console.WriteLine("-----------------------------------------\n");
            string accountNum = ReadString("Please Enter Account Number: ");
            WithdrawBalance(accountNum);
        }

        static void GoBackToAtmScreen()
        {
            Console.WriteLine("\n\nPress any key to go back to Transactions menu....");
            Console.ReadKey(true);
            AtmInterface();
        }

        static void PerformAtmOption()
        {
            TransactionsOptions option = (TransactionsOptions)ReadNumberInRange("Choose What Do You Want To Do [1 to 4]: ", 1, 4);
            switch (option)
            {
                case TransactionsOptions.eDeposit:
                    Console.Clear();
                    DepositInterface();
                    GoBackToAtmScreen();
                    break;
                case TransactionsOptions.eWithdraw:
                    Console.Clear();
                    WithdrawInterface();
                    GoBackToAtmScreen();
                    break;
                case TransactionsOptions.eTotalBalances:
                    Console.Clear();
                    PrintTotalBalances();
                    GoBackToAtmScreen();
                    break;
                case TransactionsOptions.eMainMenu:
                    StartUserInterface();
                    break;
            }
        }

        static void AtmInterface()
        {
            if (!CheckAccessPermission(MainMenuPermissions.pTransactions))
            {
                ShowAccessDeniedMessage();
                GoBackToMainMenu();
                return;
            }
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("\tTransactions Menu Screen");
            Console.WriteLine("=============================================");
            Console.WriteLine("\t[1] Deposit.");
            Console.WriteLine("\t[2] Withdraw.");
            Console.WriteLine("\t[3] Total Balances.");
            Console.WriteLine("\t[4] Main Menu.");
            Console.WriteLine("=============================================\n");
            PerformAtmOption();
        }

        // ==================== Manage Users Interfaces ====================
        static void AddUserInterface()
        {
            char letter;
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("\tAdd New User Screen");
            Console.WriteLine("-------------------------------------------\n");
            do
            {
                AddNewUserLine(UsersFileName);
                letter = ReadChar("User Added Successfully. Do you Want To Add More Users: Y/N ");
            } while (char.ToLower(letter) == 'y');
        }

        static void DeleteUserInterface()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("\tDelete User Screen");
            Console.WriteLine("----------------------------------------\n");
            string userName = ReadString("Please Enter User Name: ");
            DeleteUserByUserName(userName);
        }

        static void UpdateUserInterface()
        {
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("\tUpdate User info Screen");
            Console.WriteLine("-----------------------------------------\n");
            string userName = ReadString("Please Enter User Name: ");
            UpdateUserByUserName(userName);
        }

        static void FindUserInterface()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("\tFind User info Screen");
            Console.WriteLine("----------------------------------------\n");
            string userName = ReadString("Please Enter User Name: ");
            FindUser(userName);
        }

        static void GoBackToManageUsersScreen()
        {
            Console.WriteLine("\n\nPress any key to go back to Manage Users screen menu....");
            Console.ReadKey(true);
            ManageUsersInterface();
        }

        static void PerformManageUsersOption()
        {
            ManageUserOptions option = (ManageUserOptions)ReadNumberInRange("Choose What Do You Want To Do [1 to 6]: ", 1, 6);
            switch (option)
            {
                case ManageUserOptions.eListUsers:
                    Console.Clear();
                    PrintAllUsersData();
                    GoBackToManageUsersScreen();
                    break;
                case ManageUserOptions.eAddNewUser:
                    Console.Clear();
                    AddUserInterface();
                    GoBackToManageUsersScreen();
                    break;
                case ManageUserOptions.eDeleteUser:
                    Console.Clear();
                    DeleteUserInterface();
                    GoBackToManageUsersScreen();
                    break;
                case ManageUserOptions.eUpdateUser:
                    Console.Clear();
                    UpdateUserInterface();
                    GoBackToManageUsersScreen();
                    break;
                case ManageUserOptions.eFindUser:
                    Console.Clear();
                    FindUserInterface();
                    GoBackToManageUsersScreen();
                    break;
                case ManageUserOptions.eMainMenu2:
                    StartUserInterface();
                    break;
            }
        }

        static void ManageUsersInterface()
        {
            if (!CheckAccessPermission(MainMenuPermissions.pManageUsers))
            {
                ShowAccessDeniedMessage();
                GoBackToMainMenu();
                return;
            }
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("\tManage User Menu Screen");
            Console.WriteLine("=============================================");
            Console.WriteLine("\t[1] List Users.");
            Console.WriteLine("\t[2] Add New User.");
            Console.WriteLine("\t[3] Delete User.");
            Console.WriteLine("\t[4] Update User.");
            Console.WriteLine("\t[5] Find User.");
            Console.WriteLine("\t[6] Main Menu.");
            Console.WriteLine("=============================================\n");
            PerformManageUsersOption();
        }

        // ==================== Main Entry ====================
        static void Main(string[] args)
        {
            // إنشاء ملف مستخدم افتراضي في حال عدم وجوده لتتمكن من تسجيل الدخول لأول مرة
            if (!File.Exists(UsersFileName))
            {
                File.WriteAllText(UsersFileName, $"Admin{Separator}1234{Separator}-1{Environment.NewLine}");
            }

            Login();
        }
    }
}