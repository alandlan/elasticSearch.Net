using System.Reflection;

namespace ConsultaProdutos.Model
{
    public abstract class Enumeration : IComparable
    {
        //
        // Summary:
        //     Enumeration Id.
        public int Id { get; private set; }

        //
        // Summary:
        //     Enumeration name.
        public string Name { get; private set; }

        //
        // Summary:
        //     Constructor method.
        protected Enumeration()
        {
        }

        //
        // Summary:
        //     Conversão implícita para o tipo string
        //
        // Parameters:
        //   enumeration:
        public static implicit operator string(Enumeration enumeration)
        {
            return enumeration.ToString();
        }

        //
        // Summary:
        //     Constructor method.
        //
        // Parameters:
        //   id:
        //     Enumeration Id
        //
        //   name:
        //     Enumeration name
        protected Enumeration(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }

        public override bool Equals(object obj)
        {
            Enumeration enumeration = obj as Enumeration;
            if (obj == null)
            {
                return false;
            }

            bool num = GetType().Equals(enumeration.GetType());
            bool flag = Id == enumeration.Id;
            return num && flag;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Enumeration enumeration))
            {
                return 1;
            }

            return Id.CompareTo(enumeration.Id);
        }

        //
        // Summary:
        //     Get all enumeration type
        //
        // Type parameters:
        //   T:
        //     Enumeration
        public static IEnumerable<T> GetAll<T>() where T : Enumeration
        {
            return (from f in typeof(T).GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public)
                    select f.GetValue(null)).Cast<T>();
        }
    }
}
