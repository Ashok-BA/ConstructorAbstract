//////using System;
//////using System.Collections.Generic;
//////using System.Linq;
//////using System.Text;
//////using System.Threading.Tasks;

//////namespace ConstructorAbstract
//////{
//////    abstract class person
//////    {
//////        protected string name;
//////        private int age;

//////        public person(string name,int age)
//////        {
//////            this.name = name;
//////            this.age = age;
//////            Console.WriteLine("Abstract class constructor is implemented");
//////        }

//////        public void DisplayINFO()
//////        {
//////            Console.WriteLine($"NAME is:{name} \nAGE is:{age}");
//////        }
//////        public abstract void Role();
//////    }

//////    class student : person
//////    {
//////        public int rollno;

//////        public student(string name, int age, int rollno):base(name,age)
//////        {
//////            this.rollno = rollno;
//////            Console.WriteLine("Dervied Class ocnstructor is called");
//////            Console.WriteLine("Rollno is:" + rollno);
//////        }

//////        public override void Role()
//////        {
//////            Console.WriteLine("I am a Student");
//////        }
//////    }

//////    //class teacher:person
//////    //{
//////    //    public teacher(string name, int age):base(name,age)
//////    //    {
//////    //        Console.WriteLine("Teacher derived class constructor is called");
//////    //    }

//////    //    public override void Role()
//////    //    {

//////    //        Console.WriteLine("I am a teacher");
//////    //    }
//////    //}
//////    internal class Program
//////    {
//////        static void Main(string[] args)
//////        {
      

//////            Console.WriteLine("Enter Student Name:");
//////            string Name = Console.ReadLine();
//////            Console.WriteLine("Enter age:");
//////            int Age = Convert.ToInt32(Console.ReadLine());
//////            Console.WriteLine("Enter Rollno:");
//////            int RollNo = Convert.ToInt32(Console.ReadLine());

//////            //person s = new student("Ashok", 24, 8);

//////            student s = new student(Name,Age,RollNo);
//////            s.DisplayINFO();
//////            s.Role();

//////            //Console.WriteLine();
//////            //s = new teacher("kiran", 35);
//////            //s.DisplayINFO();
//////            //s.Role();
//////        }
//////    }
//////}
