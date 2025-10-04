User user1 = new User
{
    Id = 1,
    FullName = "John Doe",
    Email = "saad@saad",
    Password = "12345",
    SecurityStamp = Guid.NewGuid()
};
UserDto dto = user1.ToDto();
Console.WriteLine($"Id: {dto.Id}, FullName: {dto.FullName}, Email: {dto.Email}");

UserDto dto2 = new UserDto
{
    Id = 2,
    FullName = "Jane Smith",
    Email = "jane@doe"
};
User user2 = dto2.ToUser("54321");
Console.WriteLine($"Id: {user2.Id}, FullName: {user2.FullName}, Email: {user2.Email}, Password: {user2.Password}, SecurityStamp: {user2.SecurityStamp}");

//-----------------------------------------------------

Payment[] payments =
{
  new CreditCardPayment(100, "1234-5678-9012"),
  new CreditCardPayment(50, "123"),
  new PayPalPayment(75, "customer@example.com"),
  new PayPalPayment(20, "invalidEmail"),
  new CashOnDeliveryPayment(120, "123 Main Street"),
  new CashOnDeliveryPayment(90, "")

};
foreach (var payment in payments)
{
    try
    {
        payment.Validate();
        payment.ProcessPayment();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Payment validation failed: {ex.Message}");
    }
    Console.WriteLine();
}


#region part1
    #region q1
class Calculator
{
    public int Add(int a,int b)
    {
        return a + b;
    }
    public int Add(int a, int b,int c)
    {
        return a + b + c;
    }
    public double Add(double a, double b)
    {
        return a + b;
    }
}
#endregion

#region q2
class Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }
    public Rectangle()
    {
        Width = 0;
        Height = 0;
    }

    public Rectangle(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public Rectangle(int x)
    {
        Width = x;
        Height = x;
    }
}
#endregion

#region q3
class ComplexNumber
{
    public int Real { get; set; }
    public int Imag { get; set; }

    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber { Real = a.Real + b.Real,Imag =  a.Imag + b.Imag };
    }

    public static ComplexNumber operator - (ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber { Real = a.Real - b.Real, Imag = a.Imag - b.Imag };
    }

    override public string ToString()
    {
        return $"{Real} + {Imag}i";
    }
}
#endregion

#region q4
class Employee
{
    public string Name { get; set; }
    public double Salary { get; set; }
    public Employee(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }
  public virtual void Work()
    {
        
        Console.WriteLine($"Employee is working.");
    }
}

class Manager : Employee
{
    public Manager(string name, double salary) : base(name, salary)
    {
    }
    public override void Work()
    {
        base.Work();
        Console.WriteLine($"Manager is managing.");
    }
}
#endregion

#region q5
class BaseClass
{
    public virtual void DisplayMessage()
    {
        Console.WriteLine("Message from BaseClass");
    }
}

class DerivedClass1 : BaseClass
{
    public override void DisplayMessage()
    {
        Console.WriteLine("Message from DerivedClass1");
    }
}
class DerivedClass2 : BaseClass
{
    public new void DisplayMessage()
    {
        Console.WriteLine("Message from DerivedClass2");
    }
}
/*
 في BaseClass

عندك ميثود DisplayMessage() معمولة virtual → يعني ممكن تتعملها Override في الكلاسات اللي تورّث منها.

🔹 في DerivedClass1

كتبت override → يعني إنك غيّرت (أو عدّلت) سلوك الميثود الأصلية.

النتيجة: لو استدعيت الميثود حتى من خلال مرجع (Reference) من نوع BaseClass، هتتنفذ نسخة DerivedClass1.

✅ ده اسمه Late Binding (أو Run-time Polymorphism).

🔹 في DerivedClass2

استخدمت new → يعني إنك خبّيت (Hid) الميثود الأصلية بس ما عدّلتهاش.

النتيجة: لو استدعيت الميثود من خلال مرجع (Reference) من نوع BaseClass، هتتنفذ النسخة الأصلية اللي في BaseClass، مش اللي في DerivedClass2.

لكن لو استدعيتها من خلال مرجع من نوع DerivedClass2، هتتنفذ نسختها الخاصة.

✅ ده اسمه Early Binding (أو Compile-time Binding).
*/
#endregion
#endregion

#region part2

class Duration
{
    public Duration(int hours, int minutes, int seconds)
    {
        Hours = hours;
        Minutes = minutes;
        Seconds = seconds;
    }
    public Duration(int totalSeconds)
    {
        Hours = totalSeconds / 3600;
        Minutes = (totalSeconds % 3600) / 60;
        Seconds = totalSeconds % 60;
    }

    public int Hours { get; set; }
    public int Minutes { get; set; }
    public int Seconds { get; set; }

    public override string ToString()
    {
        string result = "";
        if (Hours > 0)
        {
            result += $"{Hours}h ";
        }
        if (Minutes > 0)
        {
            result += $"{Minutes}m ";
        }
        if (Seconds > 0 || result == "")
        {
            result += $"{Seconds}s";
        }
        return result.Trim().TrimEnd(',');
    }
    public override bool Equals(object? obj)
    {
        if (obj is Duration other)
        {
            return Hours == other.Hours && Minutes == other.Minutes && Seconds == other.Seconds;
        }
        else
        {
            return false;
        }


    }
    override public int GetHashCode()
    {
        return HashCode.Combine(Hours, Minutes, Seconds);
    }

    public static Duration operator +(Duration a, Duration b)
    {
        int hours = a.Hours + b.Hours;
        int minutes = a.Minutes + b.Minutes;
        int seconds = a.Seconds + b.Seconds;
        if (seconds >= 60)
        {
            minutes += seconds / 60;
            seconds = seconds % 60;
        }
        if (minutes >= 60)
        {
            hours += minutes / 60;
            minutes = minutes % 60;
        }
        return new Duration(hours, minutes, seconds);
    }

    public static Duration operator +(Duration d, int seconedsToAdd)
    {
        int totalSeconds = d.Hours * 3600 + d.Minutes * 60 + d.Seconds + seconedsToAdd;
        return new Duration(totalSeconds);
    }

    public static Duration operator +(int seconedsToAdd, Duration d)
    {
        return d + seconedsToAdd;
    }
    public static Duration operator ++(Duration d)
    {
        return d + 60;
    }
    public static Duration operator --(Duration d)
    {
                return d + (-60);
    }
    public static Duration operator -(Duration a, Duration b)
    {
        int totalSecondsA = a.Hours * 3600 + a.Minutes * 60 + a.Seconds;
        int totalSecondsB = b.Hours * 3600 + b.Minutes * 60 + b.Seconds;
        int diffSeconds = totalSecondsA - totalSecondsB;
        return new Duration(diffSeconds);
    }
    public static bool operator >(Duration a, Duration b)
    {
        int totalSecondsA = a.Hours * 3600 + a.Minutes * 60 + a.Seconds;
        int totalSecondsB = b.Hours * 3600 + b.Minutes * 60 + b.Seconds;
        return totalSecondsA > totalSecondsB;
    }
    public static bool operator <(Duration a, Duration b)
    {
        int totalSecondsA = a.Hours * 3600 + a.Minutes * 60 + a.Seconds;
        int totalSecondsB = b.Hours * 3600 + b.Minutes * 60 + b.Seconds;
        return totalSecondsA < totalSecondsB;
    }
    public static bool operator >=(Duration a, Duration b)
    {
        return (a > b) || a.Equals(b);
    }
    public static bool operator <=(Duration a, Duration b)
    {
        return (a < b) || a.Equals(b);
    }

    public static bool operator true(Duration d)
    {
        return (d.Hours != 0 || d.Minutes != 0 || d.Seconds != 0);
    }
    public static bool operator false(Duration d)
    {
        return (d.Hours == 0 && d.Minutes == 0 && d.Seconds == 0);
    }
    public static explicit operator DateTime(Duration d)
    {
        return new DateTime(1, 1, 1, d.Hours, d.Minutes, d.Seconds);
    }
}



#endregion

#region part3

#region part1
class User
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public Guid SecurityStamp { get; set; }

    public UserDto ToDto()
    {
        return new UserDto
        {
            Id = this.Id,
            FullName = this.FullName,
            Email = this.Email
        };
    }
}

class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }

    public User ToUser(string password)
    {
        return new User
        {
            Id = this.Id,
            FullName = this.FullName,
            Email = this.Email,
            Password = password,
            SecurityStamp = Guid.NewGuid()
        };
    }
}
#endregion

#region part2
class Payment
{

    public decimal Amount { get; set; }

    public Payment(decimal amount)
    {
        Amount = amount;
    }
public virtual void Validate()
    {
        if (Amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }
    }
    public virtual void ProcessPayment()
    {
        Console.WriteLine($"Processing payment ");
    }

}

class CreditCardPayment : Payment
{

    public string CardNumber { get; set; }

    public CreditCardPayment(decimal amount, string cardNumber)
    : base(amount)
    {
        CardNumber = cardNumber;
    }
    public override void Validate()
    {
        base.Validate();
        if (string.IsNullOrWhiteSpace(CardNumber) || CardNumber.Length < 12)
        {
            throw new ArgumentException("Invalid card number.");
        }
    }
    public override void ProcessPayment()
    {
        Console.WriteLine($"Charging credit card {CardNumber} with amount {Amount}");
    }

}

class PayPalPayment : Payment
{

    public String Email { get; set; }

    public PayPalPayment(decimal amount, string email)
    : base(amount)
    {
        Email = email;
    }

    public override void Validate()
    {
        base.Validate();
        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
        {
            throw new ArgumentException("Invalid PayPal email.");
        }
    }

}

class CashOnDeliveryPayment : Payment
{
    public string Address { get; set; }
    public CashOnDeliveryPayment(decimal amount, string address)
        : base(amount)
    {
        Address = address;
    }
    public override void Validate()
    {
        base.Validate();
        if (string.IsNullOrWhiteSpace(Address))
        {
            throw new ArgumentException("Invalid delivery address.");
        }
    }
    public override void ProcessPayment()
    {
        Console.WriteLine($"Cash will be collected on delivery to address: {Address}");
    }
}
#endregion
#endregion