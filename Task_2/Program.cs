using System;
using System.Text;


public class Human
{
    private string firstName;
    private string lastName;

    public Human(string firstName, string lastName)
    {
        this.FirstName = firstName;
        this.LastName = lastName;
    }

    public string FirstName
    {
        get
        {
            return this.firstName;
        }
        set
        {
            if (!char.IsUpper(value[0]))
            {
                throw new ArgumentException("Expected upper case letter! Argument: firstName");
            }
            if (value.Length < 4)
            {
                throw new ArgumentException("Expected length at least 4 symbols! Argument: firstName");
            }
            this.firstName = value;
        }
    }

    public string LastName
    {
        get
        {
            return this.lastName;
        }
        set
        {
            if (!char.IsUpper(value[0]))
            {
                throw new ArgumentException("Expected upper case letter! Argument: firstName");
            }
            if (value.Length < 3)
            {
                throw new ArgumentException("Expected length at least 3 symbols! Argument: firstName");
            }
            this.lastName = value;
        }
    }

    public override string ToString()
    {
        var result = new StringBuilder();
        result.AppendLine($"First Name: {this.FirstName}")
            .AppendLine($"Last Name: {this.LastName}");
        return result.ToString();
    }
}

public class Student : Human
{
    private string facultyNumber;

    public Student(string firstName, string lastName, string facultyNumber) : base(firstName, lastName)
    {
        this.FacultyNumber = facultyNumber;
    }

    public string FacultyNumber
    {
        get
        {
            return this.facultyNumber;
        }
        set
        {
            if (value.Length < 5 || value.Length > 10 || !IsAlphaNumeric(value))
            {
                throw new ArgumentException("Invalid faculty number!");
            }
            this.facultyNumber = value;
        }
    }

    private bool IsAlphaNumeric(string value)
    {
        foreach (char c in value)
        {
            if (!char.IsLetterOrDigit(c))
                return false;
        }
        return true;
    }

    public override string ToString()
    {
        var result = new StringBuilder();
        result.Append(base.ToString());
        result.AppendLine($"Faculty Number: {this.FacultyNumber}");
        return result.ToString().TrimEnd(); 
    }
}

public class Worker : Human
{
    private decimal weekSalary;
    private double hoursPerDay;

    public Worker(string firstName, string lastName, decimal weekSalary, double hoursPerDay) : base(firstName, lastName)
    {
        this.WeekSalary = weekSalary;
        this.HoursPerDay = hoursPerDay;
    }

    public decimal WeekSalary
    {
        get
        {
            return this.weekSalary;
        }
        set
        {
            if (value <= 10)
            {
                throw new ArgumentException("Expected value mismatch! Argument: weekSalary");
            }
            this.weekSalary = value;
        }
    }

    public double HoursPerDay
    {
        get
        {
            return this.hoursPerDay;
        }
        set
        {
            if (value < 1 || value > 12)
            {
                throw new ArgumentException("Expected value mismatch! Argument: workHoursPerDay");
            }
            this.hoursPerDay = value;
        }
    }

    public decimal SalaryPerHour()
    {
        return WeekSalary / (decimal)(HoursPerDay * 5);
    }

    public override string ToString()
    {
        var result = new StringBuilder();
        result.Append(base.ToString())
            .AppendLine($"Week Salary: {this.WeekSalary:F2}")
            .AppendLine($"Hours per day: {this.HoursPerDay:F2}")
            .AppendLine($"Salary per hour: {this.SalaryPerHour():F2}");
        return result.ToString().TrimEnd();
    }
}

public class Program
{
    static void Main()
    {
        try
        {
            string[] studentInfo = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] workerInfo = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Student student = new Student(studentInfo[0], studentInfo[1], studentInfo[2]);
            Worker worker = new Worker(workerInfo[0], workerInfo[1], decimal.Parse(workerInfo[2]), double.Parse(workerInfo[3]));

            Console.WriteLine(student);
            Console.WriteLine();
            Console.WriteLine(worker);
        }
        catch(ArgumentException e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
