using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

class Program
{
    static void Main()
    {
        Sys OurSystem = new Sys();
        OurSystem.start();
        //AttendanceFile s = new AttendanceFile();
        //List<string> temp = new List<string>();
        //temp.Add("1");
        //temp.Add("2");
        //temp.Add("3");
        //Attendance a = new Attendance("ahmad", "aldamen", temp);
        //s.saveAttendance(a);
        //Console.WriteLine("hello");
    }
}
class Sys
{
    public void start()
    {
        while (true)
        {
            MainLoginMenu();
            int ch1 = Convert.ToInt32(Console.ReadLine());
            if (ch1 == 1)
            {
                while (true)
                {
                    AdminMenu();
                    int point = Convert.ToInt32(Console.ReadLine());
                    Administrator admin = new Administrator();
                    if (point == 1)
                        admin.issueCard();
                    else if (point == 2)
                        admin.blockCard();
                    else if (point == 3)
                        admin.unblockCard();
                    else if (point == 4)
                        admin.viewAllCards();
                    else if (point == 5)
                        admin.viewAllTransactions();
                    else if (point == 6)
                        break;
                }
            }
            else if (ch1 == 2)
            {
                while (true)
                {
                    CardHolderLoginMenu();
                    int ch2 = Convert.ToInt32(Console.ReadLine());
                    if (ch2 == 1)
                    {
                        LoginAsPrompt("student");
                        int cardNumber = Convert.ToInt32(Console.ReadLine());
                        if (Files.Cards.CheckValidCard(cardNumber, "student"))
                        {
                            if (Files.Cards.CheckIfBlocked(cardNumber))
                            {
                                Console.WriteLine("Blocked User, cannot Login");
                                break;
                            }
                            while (true)
                            {
                                StudentMenu();
                                int ch3 = Convert.ToInt32(Console.ReadLine());
                                Student student = Files.Cards.GetExactStudent(cardNumber);
                                if (ch3 == 1)
                                    student.RechargeCard();
                                else if (ch3 == 2)
                                    student.RecoredLectureAttendance();
                                else if (ch3 == 3)
                                    student.PayForCafeteria();
                                else if (ch3 == 4)
                                    student.PayForBusRide();
                                else if (ch3 == 5)
                                    student.ViewTransactionsHistory();
                                else if (ch3 == 6)
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Card Number!");
                        }
                    }
                    else if (ch2 == 2)
                    {
                        LoginAsPrompt("faculty member");
                        int cardNumber = Convert.ToInt32(Console.ReadLine());
                        if (Files.Cards.CheckValidCard(cardNumber, "faculty member"))
                        {
                            if (Files.Cards.CheckIfBlocked(cardNumber))
                            {
                                Console.WriteLine("Blocked User, cannot Login");
                                break;
                            }
                            while (true)
                            {
                                FacultyMemberMenu();
                                int ch3 = Convert.ToInt32(Console.ReadLine());
                                FacultyMember facultyMember = Files.Cards.GetExactFacultyMember(cardNumber);
                                if (ch3 == 1)
                                    facultyMember.RechargeCard();
                                else if (ch3 == 2)
                                    facultyMember.AccessCarParking();
                                else if (ch3 == 3)
                                    facultyMember.GenerateAttendanceReport();
                                else if (ch3 == 4)
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Card Number!");
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else
            {
                break;
            }
        }
    }
    public void MainLoginMenu()
    {
        Console.WriteLine("[1] " + "Login As Admin");
        Console.WriteLine("[2] " + "Login as Card Holder");
        Console.WriteLine("[3] " + "Exit");
        Console.WriteLine();
        Console.Write("Enter Your Choice:");
    }
    public void AdminMenu()
    {
        Console.WriteLine("[1] " + "Issue card");
        Console.WriteLine("[2] " + "Block card");
        Console.WriteLine("[3] " + "Unblock card");
        Console.WriteLine("[4] " + "View all cards");
        Console.WriteLine("[5] " + "View all transactions");
        Console.WriteLine("[6] " + "Back To Main Login Screen");
        Console.WriteLine();
        Console.Write("Enter Your Choice:");
    }
    public void CardHolderLoginMenu()
    {
        Console.WriteLine("[1] " + "Login As Student");
        Console.WriteLine("[2] " + "Login as Faculty Member");
        Console.WriteLine("[3] " + "Back To Main Login Screen");
        Console.WriteLine();
        Console.Write("Enter Your Choice:");
    }
    public void StudentMenu()
    {
        Console.WriteLine("[1] " + "Recharge Card");
        Console.WriteLine("[2] " + "Record lecture attendance");
        Console.WriteLine("[3] " + "Pay for cafeteria");
        Console.WriteLine("[4] " + "Pay for bus ride");
        Console.WriteLine("[5] " + "View transaction history");
        Console.WriteLine("[6] " + "Logut");
        Console.WriteLine();
        Console.Write("Enter Your Choice:");
    }
    public void FacultyMemberMenu()
    {
        Console.WriteLine("[1] " + "Recharge Card");
        Console.WriteLine("[2] " + "Access car parking");
        Console.WriteLine("[3] " + "Generate attendance report");
        Console.WriteLine("[4] " + "Logut");
        Console.WriteLine();
        Console.Write("Enter Your Choice:");
    }
    public void LoginAsPrompt(string CardHolder)
    {
        Console.WriteLine("Hmm, you're trying to login as " + CardHolder);
        Console.WriteLine();
        Console.Write("Enter valid card number:");
    }
}
class Administrator
{
    public void issueCard()
    {
        int cardNumber;
        string cardType, userID;
        Console.WriteLine("Enter card number:");
        cardNumber = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter card type:");
        cardType = Console.ReadLine();
        Console.WriteLine("Enter user id:");
        userID = Console.ReadLine();

        Card newCard = new Card(cardNumber, 50, cardType, "Unblocked", userID);
        Files.Cards.saveCard(newCard);
    }
    public void blockCard()
    {
        Files.Cards.ViewAllUnBlockedCards();
        Console.WriteLine("Enter Card Number: ");
        int cardNumber = Convert.ToInt32(Console.ReadLine());
        Files.Cards.ChangeStatus(cardNumber, "blocked");
    }
    public void unblockCard()
    {
        Files.Cards.ViewAllBlockedCards();
        Console.WriteLine("Enter Card Number: ");
        int cardNumber = Convert.ToInt32(Console.ReadLine());
        Files.Cards.ChangeStatus(cardNumber, "Unblocked");
    }
    public void viewAllCards()
    {
        List<Card> temp = Files.Cards.getAllCards();
        temp = temp.OrderBy(c => c.Type).ToList();
        foreach (Card c in temp)
        {
            c.PrintCardInfo();
        }
    }
    public void viewAllTransactions()
    {
        List<Transaction> temp = Files.Transactions.getAllTransactions();
        temp = temp.OrderBy(t => t.Type).ToList();
        foreach (Transaction t in temp)
        {
            t.PrintTransactionInfo();
        }
    }
}
class Student
{
    private String userID;
    private String name;
    public List<string> registeredCourses { get; set; } = new();
    public String UserID
    {
        set
        {
            userID = value;
        }
        get
        {
            return userID;
        }
    }
    public String Name
    {
        set
        {
            name = value;
        }
        get
        {
            return name;
        }
    }
    public void RechargeCard()
    {
        Card card = Files.Cards.GetCardByUserID(this.userID);
        card.PrintCardInfo();

        Console.WriteLine("Enter new balance: ");
        double newBalance = Convert.ToDouble(Console.ReadLine());
        card.Balance += newBalance;
        Console.WriteLine("Updated Balance: " + card.Balance);
        Files.Cards.ChangeBalance(card.Number, card.Balance);

        Console.WriteLine("Enter Transaction ID: ");
        string TransactionID = Console.ReadLine();
        Transaction t = new Transaction(TransactionID, card.Number, "recharge", newBalance);


        Files.Transactions.saveTransaction(t);
    }
    public void RecoredLectureAttendance()
    {
        Console.WriteLine("Registered Courses:");
        foreach (string course in this.registeredCourses)
        {
            Console.WriteLine(course);
        }

        Console.WriteLine("Enter Course ID: ");
        string courseID = Console.ReadLine();
        Console.WriteLine("Enter the date of the lecture: ");
        string date = Console.ReadLine();

        Files.Attendances.record(courseID, date, this.userID);

        Card card = Files.Cards.GetCardByUserID(this.userID);
        Transaction t = new Transaction(this.userID, card.Number, "attendance", 0);
        Files.Transactions.saveTransaction(t);
    }
    public void PayForCafeteria()
    {
        Dictionary<string, double> menu = new Dictionary<string, double> {
            {"Steak",8},{"Soup",2},{"Sandwich",3},{"Salad",4},{"Tea",2},{"Juice",3},{"Cake",5},{"Water",1}
        };

        Console.WriteLine("--- Cafeteria Menu ---");
        int i = 1;
        foreach (var item in menu) { Console.WriteLine($"{i}- {item.Key} => {item.Value} JD"); i++; }
        double totalAmount = 0;
        while (true)
        {
            Console.Write("Enter item number to buy or 'done' to finish: ");
            string choice = Console.ReadLine();
            if (choice.ToLower() == "done") break;

            switch (choice)
            {
                case "1": totalAmount += menu["Steak"]; break;
                case "2": totalAmount += menu["Soup"]; break;
                case "3": totalAmount += menu["Sandwich"]; break;
                case "4": totalAmount += menu["Salad"]; break;
                case "5": totalAmount += menu["Tea"]; break;
                case "6": totalAmount += menu["Juice"]; break;
                case "7": totalAmount += menu["Cake"]; break;
                case "8": totalAmount += menu["Water"]; break;
                default: Console.WriteLine("Item not found!"); break;
            }
        }
        Console.WriteLine($"Total Amount: {totalAmount}");
        Card card = Files.Cards.GetCardByUserID(this.UserID);

        if (card.Balance >= totalAmount)
        {
            card.Balance -= totalAmount;

            List<Card> allCards = Files.Cards.getAllCards();
            int index = allCards.FindIndex(c => c.UserID == this.UserID);
            if (index != -1)
            {
                allCards[index] = card;
                Files.Cards.saveAllCards(allCards);
            }
            Console.Write("Enter Transaction ID: ");
            string transID = Console.ReadLine();
            Transaction t = new Transaction(transID, card.Number, "payment", totalAmount);
            Files.Transactions.saveTransaction(t);

            Console.WriteLine($"Payment successful! New Balance: {card.Balance}");
        }
        else
        {
            Console.WriteLine("Insufficient card balance! Please recharge your card.");
        }

    }
    public void PayForBusRide()
    {
        Console.WriteLine("Track 1 -> origin: main gate   destination: Northern buildings   cost: 3 JD");
        Console.WriteLine("Track 2 -> origin: main gate   destination: Southern buildings   cost: 4 JD");
        Console.WriteLine("Track 3 -> origin: main gate   destination: Library              cost: 5 JD");
        Console.WriteLine("Enter One Track:");
        int track = Convert.ToInt32(Console.ReadLine());

        int amount = 0;
        if (track == 1)
            amount = 3;
        else if (track == 2)
            amount = 4;
        else if (track == 3)
            amount = 5;

        Card card = Files.Cards.GetCardByUserID(this.userID);
        if (card.Balance >= amount)
        {
            card.Balance -= amount;
            List<Card> allCards = Files.Cards.getAllCards();
            int index = allCards.FindIndex(c => c.UserID == this.UserID);
            if (index != -1)
            {
                allCards[index] = card;
                Files.Cards.saveAllCards(allCards);
                Console.WriteLine("Enter Transaction ID:");
                string trID = Console.ReadLine();
                Transaction t = new Transaction(trID, card.Number, "payment", amount);
                Files.Transactions.saveTransaction(t);
            }
        }
        else
        {
            Console.WriteLine("Insufficient card balance! Please recharge your card.");
        }
    }
    public void ViewTransactionsHistory()
    {
        Card c = Files.Cards.GetCardByUserID(this.userID);
        List<Transaction> temp = Files.Transactions.getAllTransactions();
        List<Transaction> sortedAns = new List<Transaction>();
        foreach (Transaction t in temp)
        {
            if (t.CardNumber == c.Number)
            {
                sortedAns.Add(t);
            }
        }
        sortedAns = sortedAns.OrderBy(t => t.Type).ToList();
        foreach (Transaction t in sortedAns)
        {
            t.PrintTransactionInfo();
        }
    }
}
class FacultyMember
{
    private String userID;
    private String name;
    public List<string> taughtCourses { get; set; } = new();
    public String UserID
    {
        set
        {
            userID = value;
        }
        get
        {
            return userID;
        }
    }
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }
    public void RechargeCard()
    {
        Card card = Files.Cards.GetCardByUserID(this.userID);
        card.PrintCardInfo();

        Console.WriteLine("Enter new balance: ");
        double newBalance = Convert.ToDouble(Console.ReadLine());
        card.Balance += newBalance;
        Console.WriteLine("Updated Balance: " + card.Balance);
        Files.Cards.ChangeBalance(card.Number, card.Balance);

        Console.WriteLine("Enter Transaction ID: ");
        string TransactionID = Console.ReadLine();
        Transaction t = new Transaction(TransactionID, card.Number, "recharge", newBalance);


        Files.Transactions.saveTransaction(t);
    }
    public void AccessCarParking()
    {
        Console.WriteLine(" Car Parking Service");
        Console.WriteLine("1st hour: 5 JD");
        Console.WriteLine("2nd hour: 4 JD");
        Console.WriteLine("3rd hour: 3 JD");
        Console.WriteLine("4th hour: 2 JD");
        Console.WriteLine("5th hour: 1 JD");
        Console.Write("Enter number of hours: ");
        if (!int.TryParse(Console.ReadLine(), out int hours) || hours <= 0)
        {
            Console.WriteLine("Invalid input. Please enter a positive number of hours.");
            return;
        }

        double totalAmount = 0;

        for (int i = 1; i <= hours; i++)
        {
            if (i == 1) totalAmount += 5;
            else if (i == 2) totalAmount += 4;
            else if (i == 3) totalAmount += 3;
            else if (i == 4) totalAmount += 2;
            else if (i == 5) totalAmount += 1;
            else break;
        }

        Console.WriteLine($"Calculated Cost for {hours} hours: {totalAmount} JD");


        Card card = Files.Cards.GetCardByUserID(this.UserID);
        if (card == null) { Console.WriteLine("Card not found!"); return; }


        if (card.Balance >= totalAmount)
        {

            card.Balance -= totalAmount;

            List<Card> allCards = Files.Cards.getAllCards();
            int index = allCards.FindIndex(c => c.UserID == this.UserID);
            if (index != -1)
            {
                allCards[index] = card;
                Files.Cards.saveAllCards(allCards);
            }
            Console.Write("Enter Transaction ID: ");
            string transID = Console.ReadLine();

            Transaction t = new Transaction(transID, card.Number, "payment", totalAmount);
            Files.Transactions.saveTransaction(t);

        }
        else
        {
            Console.WriteLine($"Insufficient card balance! Required: {totalAmount} JD, Available: {card.Balance} JD.");
        }
    }
    public void GenerateAttendanceReport()
    {
        foreach (var c in taughtCourses) Console.WriteLine($"- {c}");
        Console.Write("Enter Course ID: ");
        string cid = Console.ReadLine();
        Console.Write("Enter Date: ");
        string dt = Console.ReadLine();

        Attendance res = Files.Attendances.find(cid, dt);
        if (res != null)
        {
            Console.WriteLine("Attendees:");
            res.attendees.ForEach(a => Console.WriteLine(a));
        }
        else Console.WriteLine("No record found.");


    }
}
class Card
{
    private int number;
    private double balance;
    private String type;
    private String status;
    private String userID;
    public int Number
    {
        get
        {
            return number;
        }
        set
        {
            number = value;
        }
    }
    public double Balance
    {
        get
        {
            return balance;
        }
        set
        {
            balance = value;
        }
    }
    public string Type
    {
        get
        {
            return type;
        }
        set
        {
            type = value;
        }
    }
    public string UserID
    {
        get
        {
            return userID;
        }
        set
        {
            userID = value;
        }
    }
    public string Status
    {
        get
        {
            return status;
        }
        set
        {
            status = value;
        }
    }
    public Card(int number, double balance, String type, String status, String userID)
    {
        this.number = number;
        this.balance = balance;
        this.type = type;
        this.status = status;
        this.userID = userID;
    }
    //public bool checkBalance(double amount)
    //{

    //}
    public void updateBalance(double amount)
    {
        this.balance += amount;
    }
    public void PrintCardInfo()
    {
        Console.WriteLine("number: " + this.number + " ,balance: " + this.balance + " ,type: " + this.type + " ,status: " + this.status + " ,userID: " + this.userID);
    }
}
class Attendance
{
    private String courseID;
    private String date;
    public List<String> attendees { get; set; } = new();
    public string CourseID
    {
        get { return courseID; }
        set { courseID = value; }
    }
    public string Date
    {
        get { return date; }
        set { date = value; }
    }
    public Attendance(String courseID, String date, List<String> attendees)
    {
        this.courseID = courseID;
        this.date = date;
        this.attendees = attendees;
    }
    public void addUserID(string userID)
    {
        attendees.Add(userID);
    }
}
class Transaction
{
    private string id;
    private int cardNumber;
    private string type;
    private double amount;
    public string ID
    {
        get { return id; }
        set { id = value; }
    }
    public int CardNumber
    {
        get { return cardNumber; }
        set { cardNumber = value; }
    }
    public string Type
    {
        get { return type; }
        set { type = value; }
    }
    public double Amount
    {
        get { return amount; }
        set { amount = value; }
    }
    public Transaction(string id, int cardNumber, String type, double amount)
    {
        this.id = id;
        this.cardNumber = cardNumber;
        this.type = type;
        this.amount = amount;
    }
    public void PrintTransactionInfo()
    {
        string amo = "N/A";
        if (this.amount == 0)
        {
            Console.WriteLine("ID: " + this.id + " ,cardNumber: " + this.cardNumber + " ,type: " + this.type + " ,amount: " + amo);
        }
        else
        {
            Console.WriteLine("ID: " + this.id + " ,cardNumber: " + this.cardNumber + " ,type: " + this.type + " ,amount: " + this.amount);
        }

    }
}


// All Files.......
static class Files
{
    public static StudentFile Students = new StudentFile();
    public static FacultyMembersFile FacultyMembers = new FacultyMembersFile();
    public static CardFile Cards = new CardFile();
    public static TransactionFile Transactions = new TransactionFile();
    public static AttendanceFile Attendances = new AttendanceFile();
}
class StudentFile
{
    private const string FileName = "students.json";
    public List<Student> getAllStudents()
    {
        if (!File.Exists(FileName))
        {
            return new List<Student>();
        }
        using FileStream fs = new FileStream(FileName, FileMode.Open);
        return JsonSerializer.Deserialize<List<Student>>(fs) ?? new List<Student>();
    }
    public Student GetExactStudent(String userID)
    {
        List<Student> temp = getAllStudents();
        foreach (Student s in temp)
        {
            if (s.UserID == userID)
            {
                return s;
            }
        }
        return null;
    }
}
class FacultyMembersFile
{
    private const string FileName = "facultyMembers.json";
    public List<FacultyMember> getAllFacultyMembers()
    {
        if (!File.Exists(FileName))
        {
            return new List<FacultyMember>();
        }
        using FileStream fs = new FileStream(FileName, FileMode.Open);
        return JsonSerializer.Deserialize<List<FacultyMember>>(fs) ?? new List<FacultyMember>();
    }
    public FacultyMember GetExactFacultyMember(String userID)
    {
        List<FacultyMember> temp = getAllFacultyMembers();
        foreach (FacultyMember f in temp)
        {
            if (f.UserID == userID)
            {
                return f;
            }
        }
        return null;
    }
}
class CardFile
{
    private const string FileName = "cards.json";
    public void saveCard(Card c)
    {
        List<Card> temp = getAllCards();
        temp.Add(c);
        saveAllCards(temp);
    }
    public void saveAllCards(List<Card> temp)
    {
        using FileStream fs = new FileStream(FileName, FileMode.Create);
        JsonSerializer.Serialize(fs, temp);
    }
    public void ChangeStatus(int cardNumber, String status)
    {
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.Number == cardNumber)
            {
                c.Status = status;
                break;
            }
        }
        saveAllCards(temp);
    }
    public void ChangeBalance(int cardNumber, double newBalance)
    {
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.Number == cardNumber)
            {
                c.Balance = newBalance;
                break;
            }
        }
        saveAllCards(temp);
    }
    public bool CheckValidCard(int cardNumber, String Type)
    {
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.Number == cardNumber && c.Type == Type)
                return true;
        }
        return false;
    }
    public void ViewAllUnBlockedCards()
    {
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.Status == "Unblocked")
                c.PrintCardInfo();
        }
    }
    public void ViewAllBlockedCards()
    {
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.Status == "blocked")
                c.PrintCardInfo();
        }
    }
    public List<Card> getAllCards()
    {
        if (!File.Exists(FileName))
        {
            return new List<Card>();
        }
        using FileStream fs = new FileStream(FileName, FileMode.Open);
        return JsonSerializer.Deserialize<List<Card>>(fs) ?? new List<Card>();
    }
    public Student GetExactStudent(int cardNumber)
    {
        //get userID
        String userID = "";
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.Number == cardNumber)
            {
                userID = c.UserID;
                break;
            }
        }
        //return Student
        return Files.Students.GetExactStudent(userID);
    }
    public FacultyMember GetExactFacultyMember(int cardNumber)
    {
        //get userID
        String userID = "";
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.Number == cardNumber)
            {
                userID = c.UserID;
                break;
            }
        }
        //return FacultyMember
        return Files.FacultyMembers.GetExactFacultyMember(userID);
    }
    public Card GetCardByUserID(string userID)
    {
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.UserID == userID)
                return c;
        }
        return null;
    }
    public bool CheckIfBlocked(int cardNumber)
    {
        List<Card> temp = getAllCards();
        foreach (Card c in temp)
        {
            if (c.Number == cardNumber)
            {
                if (c.Status == "Unblocked")
                {
                    return false;
                }
                else
                    return true;
            }
        }
        return true;
    }
}
class AttendanceFile
{
    private const string FileName = "attendees.json";
    public void record(string courseID, string date, string userID)
    {
        List<Attendance> temp = getAllAttendees();
        foreach (Attendance a in temp)
        {
            if (a.CourseID == courseID && a.Date == date)
            {
                //
                a.addUserID(userID);
                saveAllAttendees(temp);
                return;
            }
        }
        //
        List<String> l = new List<String>();
        l.Add(userID);
        Attendance t = new Attendance(courseID, date, l);
        Files.Attendances.saveAttendance(t);
    }
    public void saveAttendance(Attendance a)
    {
        List<Attendance> temp = getAllAttendees();
        temp.Add(a);
        saveAllAttendees(temp);
    }
    public void saveAllAttendees(List<Attendance> temp)
    {
        using FileStream fs = new FileStream(FileName, FileMode.Create);
        JsonSerializer.Serialize(fs, temp);
    }
    public List<Attendance> getAllAttendees()
    {
        if (!File.Exists(FileName))
        {
            return new List<Attendance>();
        }
        using FileStream fs = new FileStream(FileName, FileMode.Open);
        return JsonSerializer.Deserialize<List<Attendance>>(fs) ?? new List<Attendance>();
    }
    public Attendance find(string courseID, string date)
    {
        List<Attendance> allAttendance = getAllAttendees();

        foreach (Attendance a in allAttendance)
        {
            if (a.CourseID == courseID && a.Date == date)
            {
                return a;
            }
        }

        return null;
    }
}
class TransactionFile
{
    private const string FileName = "transactions.json";
    public void saveTransaction(Transaction t)
    {
        List<Transaction> temp = getAllTransactions();
        temp.Add(t);
        saveAllTransactions(temp);
    }
    public void saveAllTransactions(List<Transaction> temp)
    {
        using FileStream fs = new FileStream(FileName, FileMode.Create);
        JsonSerializer.Serialize(fs, temp);
    }
    // public List<Transaction> getTransactionsByCard(int cardNumber)
    // {

    // }
    public List<Transaction> getAllTransactions()
    {
        if (!File.Exists(FileName))
        {
            return new List<Transaction>();
        }
        using FileStream fs = new FileStream(FileName, FileMode.Open);
        return JsonSerializer.Deserialize<List<Transaction>>(fs) ?? new List<Transaction>();
    }
}
