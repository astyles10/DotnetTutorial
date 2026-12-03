using System.ComponentModel.DataAnnotations;
using System.Data.SQLite;
using System.Globalization;
using System.Reflection;

namespace TestAttributes
{
  [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
  public class AuthorAttribute(string name) : Attribute
  {
    public string Name { get; } = name;
  }

  // Attributes are kind of like applying metadata to an entity.
  // System.Reflection is used inspect the attributes applied to a class, function etc.
  [Author("Brian"), Author("Dennis")]
  public class Class1(int number)
  {
    public string Credits () =>
      string.Join(", ", GetType().GetCustomAttributes<AuthorAttribute>().Select(a => a.Name));

    [Required]
    [Range(1, 100, ErrorMessage = "Fuck me dead the number is out of range!!!")]
    public int SomeNumber { get; set; } = number;
  }  
}
