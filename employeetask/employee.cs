using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace employeetask
{
    internal class employee
    {
        int eid;
        string ename;
        int esal;
        int esalhike;
        static string company = "abc company";
        
        public employee()
        {
            eid = 1;
            ename = "siri";
            esal = 15000;
            esalhike = esal + (esal * 10 / 100);

        }
        public void employeeDisplay()
        {
            Console.WriteLine("emp id is:" + eid);
            Console.WriteLine("emp name is:" + ename);
            Console.WriteLine("emp sal is:" + esal);
            Console.WriteLine("salary hiked is:" + esalhike);
            Console.WriteLine("emp company name:" + company);
        }
        public void salaryhike()
        {
            Console.WriteLine("salary hiked is:" + esalhike);
        }
        static void companydisplay()
        {
            Console.WriteLine("company name is:" + company);
        }
        static void Main(string[] args)
        {
            employee objemp= new employee();
            objemp.employeeDisplay();
            employee objemp2=new employee();
            objemp2.employeeDisplay();
        }
    }
}
