using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Inheriting two Abstract classes into  single class

namespace ConstructorAbstract
{
    abstract class vechile
    {
        protected string vechilename;

        public vechile(string vechilename)
        {
            this.vechilename = vechilename;
            Console.WriteLine("Vechile Name is called");
        }
        public void vechilenamedetails()
        {
            Console.WriteLine($"Vechile Name is:" + vechilename);
        }
        public abstract void vechiletype();
    }

    abstract class VechileModel:vechile
    {
        protected string modelname;

        public VechileModel(string modelname, string vechilename):base(vechilename)
        {
            this.modelname = modelname;
            Console.WriteLine("Vechile Model is called");
        }

        public void modelnamedetails()
        {
            Console.WriteLine($"Model Name is:" + modelname);
        }
        public abstract void modeltype();
    }

    class VechileData:VechileModel
    {
        public int vechilenumber;

        public VechileData(string vechilename,string modelname ,int vechilenumber):base(modelname,vechilename)
        {
            this.vechilenumber = vechilenumber;
            Console.WriteLine("Vechile Data is called");
        }

        public override void vechiletype()
        {
            Console.WriteLine("Cars");
        }

        public override void modeltype()
        {
            Console.WriteLine("Petrol Model");
        }
    }
    internal class Class1
    {
        static void Main(string[] args)
        {
            VechileData v = new VechileData("volvo","XUV700",1177);
            v.vechiletype();
            v.modeltype();
            v.modelnamedetails();
            v.vechilenamedetails();
            
        }
    }
}
