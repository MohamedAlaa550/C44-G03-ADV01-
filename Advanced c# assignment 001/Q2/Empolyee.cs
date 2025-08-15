using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_c__assignment_001.Q2
{
    internal class Empolyee :IComparable<Empolyee>
    {
       

        public int Id { get; set; }
        public string? Name { get; set; }

        public int Salary { get; set; }

        public Empolyee(int id, string? name, int salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Salary: {Salary}";
        }

        public int CompareTo(Empolyee? other)
        {
            if (other == null) return 1; 
            return this.Salary.CompareTo(other.Salary);
        }
    }
}
