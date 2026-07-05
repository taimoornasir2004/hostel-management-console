using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HMS
{ 
  public class HostelManagementSystem
  {
    private const int MAX_ADMINS = 5;
    private const int MAX_STUDENTS = 100;

    public class Admin
    {
        public string Username;
        public int Password;
       
    }

    public class Student
    {
        public string Username;
        public int Password;
        public string Name;
        public string FatherName;
        public int RollNumber;
        public double CNIC;
        public double PhoneNumber;
        public string HostelName;
        public int RoomNumber;
        public int BedCapacity;
        public string BloodGroup;
        
    }

    private Admin[] admins = new Admin[MAX_ADMINS];
    private Student[] students = new Student[MAX_STUDENTS];

    private bool adminLoginSuccess = false;
    private bool studentLoginSuccess = false;

    public HostelManagementSystem()
    {
        // Constructor logic, if needed
    }

    public static void Main()
    {
        HostelManagementSystem hostelSystem = new HostelManagementSystem();
        int userType = hostelSystem.MainMenu();

        while (true)
        {
            if (userType == 1)
            {
                int opt;
                Console.WriteLine("What You want to sign up or sign in : ");
                opt = int.Parse(Console.ReadLine());
                if (opt == 1)
                {
                    hostelSystem.SignUpAdmin();
                }
                if (opt == 2)
                {
                    hostelSystem.SignInAdmin();
                    if (hostelSystem.adminLoginSuccess)
                    {
                        Console.WriteLine("Admin login successful.");
                        System.Threading.Thread.Sleep(1000);
                        Console.Clear();
                        hostelSystem.AdminMenu();
                    }
                    else
                    {
                        Console.WriteLine("Admin login failed.");
                        Environment.Exit(0);
                    }
                }
            }
            else if (userType == 2)
            {
                int opt;
                Console.WriteLine("What You want to sign up or sign in : ");
                opt = int.Parse(Console.ReadLine());
                if (opt == 1)
                {
                    hostelSystem.SignUpStudent();
                }
                if (opt == 2)
                {
                    hostelSystem.SignInStudent();
                    if (hostelSystem.studentLoginSuccess)
                    {
                        Console.WriteLine("Student login successful.");
                        System.Threading.Thread.Sleep(1000);
                        Console.Clear();
                        hostelSystem.StudentMenu();
                    }
                    else
                    {
                        Console.WriteLine("Student login failed.");
                        Environment.Exit(0);
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Exiting UAMS. Goodbye!");
                Environment.Exit(0);
            }
        }
    }

    public int MainMenu()
    {
        int choice;
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.Clear();
        Console.WriteLine("-------------------------");
        Console.WriteLine("       Main Menu          ");
        Console.WriteLine("-------------------------");
        Console.WriteLine("1. Admin");
        Console.WriteLine("2. Student");
        Console.WriteLine("3. Exit");
        Console.Write("Enter your choice: ");
        choice = int.Parse(Console.ReadLine());
        return choice;
    }

    public void SignUpAdmin()
    {
        Console.BackgroundColor = ConsoleColor.DarkYellow;
        Console.Clear();
        admins[0] = new Admin();
        Console.Write("Enter the username for admin to sign up: ");
        admins[0].Username = Console.ReadLine();
        Console.Write("Enter the password for admin to sign up: ");
        admins[0].Password = int.Parse(Console.ReadLine());
    }

    public void SignInAdmin()
    {
        Console.BackgroundColor = ConsoleColor.DarkYellow;
        Console.Clear();
        string inputUsername;
        int inputPassword;

        Console.Write("Enter the username for admin to sign in: ");
        inputUsername = Console.ReadLine();
        Console.Write("Enter the password for admin to sign in: ");
        inputPassword = int.Parse(Console.ReadLine());

        if (admins[0].Username == inputUsername && admins[0].Password == inputPassword)
        {
            adminLoginSuccess = true;
        }
    }

    public void SignUpStudent()
    {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.Clear();
        students[0] = new Student();
        Console.Write("Enter the username for student to sign up: ");
        students[0].Username = Console.ReadLine();
        Console.Write("Enter the password for student to sign up: ");
        students[0].Password = int.Parse(Console.ReadLine());
    }

    public void SignInStudent()
    {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.Clear();
        string inputUsername;
        int inputPassword;

        Console.Write("Enter the username for student to sign in: ");
        inputUsername = Console.ReadLine();
        Console.Write("Enter the password for student to sign in: ");
        inputPassword = int.Parse(Console.ReadLine());

        if (students[0].Username == inputUsername && students[0].Password == inputPassword)
        {
            studentLoginSuccess = true;
        }
    }

    public void AdminMenu()
    {
        while (true)
        {
            Console.BackgroundColor = ConsoleColor.DarkYellow;
            Console.Clear();
            int opt = -1;
            Header();
            Console.WriteLine("1- Admin Menu");
            Console.WriteLine("2- Exit Admin Menu");
            Console.Write("Choose option (1 for admin menu, 2 to exit): ");
            opt = int.Parse(Console.ReadLine());

            if (opt == 1)
            {
                int adminOpt = -1;
                Header();
                Console.WriteLine("----------------- Admin Menu ---------------------");
                Console.WriteLine("1- Add Student ");
                Console.WriteLine("2- View Student Record ");
                Console.WriteLine("3- Delete Student Record ");
                Console.WriteLine("4- Update Student Record ");
                Console.WriteLine("5- Exit Admin Menu");
                Console.WriteLine("-------------------------------------------------- ");
                Console.Write("Choose option from the admin menu (1 for add, 2 for view, and so on...)\nEnter your option: ");
                adminOpt = int.Parse(Console.ReadLine());

                if (adminOpt == 1)
                {
                    AddStudentRecord();
                }
                else if (adminOpt == 2)
                {
                    ViewStudentRecord();
                }
                else if (adminOpt == 3)
                {
                    DeleteStudentRecord();
                }
                else if (adminOpt == 4)
                {
                    UpdateRecord();
                }
                else if (adminOpt == 5)
                {
                    Console.WriteLine("Exiting Admin Menu. Goodbye!");
                    Main();
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
            else if (opt == 2)
            {
                Console.WriteLine("Exiting UAMS. Goodbye!");
                Main();
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }

    public void StudentMenu()
    {
        while (true)
        {
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.Clear();
            int studentOpt = -1;
            Header();
            Console.WriteLine("----------------- Student Menu ---------------------");
            Console.WriteLine("1- View Your Record ");
            Console.WriteLine("2- Exit Student Menu");
            Console.WriteLine("---------------------------------------------------- ");
            Console.Write("Choose option from the student menu (1 for view, 2 to exit): ");
            studentOpt = int.Parse(Console.ReadLine());

            if (studentOpt == 1)
            {
                ViewStudentRecord();
            }
            else if (studentOpt == 2)
            {
                Console.WriteLine("Exiting Student Menu. Goodbye!");
                Main();
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }

    public void Header()
    {
        Console.WriteLine("*******************************************************************************");
        Console.WriteLine("***                                                                         ***");
        Console.WriteLine("***                   Hostel Management System (HMS)                        ***");
        Console.WriteLine("***                                                                         ***");
        Console.WriteLine("*******************************************************************************");
    }

   

    public void AddStudentRecord()
    {
        char add;
        Header();

        for (int i = 0; i < MAX_STUDENTS; ++i)
        {
            Console.WriteLine("------------------------------------------------ ");
            Console.WriteLine("Add Student Record " + (i + 1) + "...");

            students[i] = new Student(); // Create a new instance before assigning values

            Console.Write("Enter Name of Student = ");
            students[i].Name = Console.ReadLine();
            Console.Write("Enter Name of Student Father = ");
            students[i].FatherName = Console.ReadLine();
            Console.Write("Enter Roll number = ");
            students[i].RollNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Your CNIC = ");
            students[i].CNIC = double.Parse(Console.ReadLine());
            Console.Write("Enter Your Phone Number = ");
            students[i].PhoneNumber = double.Parse(Console.ReadLine());
            Console.Write("Enter Your Hostel Name = ");
            students[i].HostelName = Console.ReadLine();
            Console.Write("Enter Your Hostel Room No = ");
            students[i].RoomNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Your Room Bed Capacity = ");
            students[i].BedCapacity = int.Parse(Console.ReadLine());
            Console.Write("Enter Your Blood Group = ");
            students[i].BloodGroup = Console.ReadLine();

            System.Threading.Thread.Sleep(1000);
            Console.Clear();

            Console.Write("Enter Y to add a new student or press N if you don't want to: ");
            add = char.Parse(Console.ReadLine());

            if (add == 'N')
            {
                break;
            }
        }
    }

    public void ViewStudentRecord()
    {
        int viewChoice;
        Console.Write("Enter the Student Number to View (1-" + MAX_STUDENTS + "): ");
        viewChoice = int.Parse(Console.ReadLine());

        if (viewChoice >= 1 && viewChoice <= MAX_STUDENTS)
        {
            Console.WriteLine("Viewing Student Record " + viewChoice + "...");
            Console.WriteLine("Roll number: " + students[viewChoice - 1].RollNumber);
            Console.WriteLine("Student Name: " + students[viewChoice - 1].Name);
            Console.WriteLine("Father Name: " + students[viewChoice - 1].FatherName);
            Console.WriteLine("CNIC: " + students[viewChoice - 1].CNIC);
            Console.WriteLine("Phone Number: " + students[viewChoice - 1].PhoneNumber);
            Console.WriteLine("Hostel Name: " + students[viewChoice - 1].HostelName);
            Console.WriteLine("Hostel Room No: " + students[viewChoice - 1].RoomNumber);
            Console.WriteLine("Room Bed Capacity: " + students[viewChoice - 1].BedCapacity);
            Console.WriteLine("Blood Group: " + students[viewChoice - 1].BloodGroup);
            System.Threading.Thread.Sleep(2000);
            Console.Clear();
        }
        else
        {
            Console.WriteLine("Invalid choice. Please enter a number between 1 and " + MAX_STUDENTS + ".");
        }
    }

    public void DeleteStudentRecord()
    {
        int choice;
        Console.Write("Enter Student Number to Delete (1-" + MAX_STUDENTS + "): ");
        choice = int.Parse(Console.ReadLine());

        if (choice >= 1 && choice <= MAX_STUDENTS)
        {
            students[choice - 1] = new Student(); // Clearing student data
        }
        else
        {
            Console.WriteLine("Invalid choice. Please enter a number between 1 and " + MAX_STUDENTS + ".");
        }

        Console.Clear();
    }

    public void UpdateRecord()
    {
        int choice;
        Console.Write("Enter Student Number to Update (1-" + MAX_STUDENTS + "): ");
        choice = int.Parse(Console.ReadLine());

        if (choice >= 1 && choice <= MAX_STUDENTS)
        {
            Console.WriteLine("Updating Student Record " + choice + "...");
            Console.ReadLine(); 
            Console.Write("Enter Name of Student = ");
            students[choice - 1].Name = Console.ReadLine();
            Console.Write("Enter Name of Student Father = ");
            students[choice - 1].FatherName = Console.ReadLine();
            Console.Write("Enter Roll number = ");
            students[choice - 1].RollNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Your CNIC = ");
            students[choice - 1].CNIC = double.Parse(Console.ReadLine());
            Console.Write("Enter Your Phone Number = ");
            students[choice - 1].PhoneNumber = double.Parse(Console.ReadLine());
            Console.Write("Enter Your Hostel Name = ");
            students[choice - 1].HostelName = Console.ReadLine();
            Console.Write("Enter Your Hostel Room No = ");
            students[choice - 1].RoomNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter Your Room Bed Capacity = ");
            students[choice - 1].BedCapacity = int.Parse(Console.ReadLine());
            Console.Write("Enter Your Blood Group = ");
            students[choice - 1].BloodGroup = Console.ReadLine();
            System.Threading.Thread.Sleep(1000);
            Console.Clear();
        }
        else
        {
            Console.WriteLine("Invalid choice. Please enter a number between 1 and " + MAX_STUDENTS + ".");
        }
    }
  }  
}