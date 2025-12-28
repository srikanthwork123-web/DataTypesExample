using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTypesExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //datatypes:int,float,double,string,char,bool.......etc
            //datatypes indicates what type of to store in the variables
            //variables declaration.

            //before variablename datatype should be required.
  //syntax:DataType variablename;
            int a;//int variables declaration,it will accept integers only like 1,2.....(DataType variablename)
            float b;//float variables declaration,it will accept float values only like 1.2f.(DataType variablename)
            string c;//string variables declaration,it will accept group of characters only like "abc".(DataType variablename)
            char d;//char variables declaration,it will accepts single character only like 'a'.(DataType variablename)
            bool e;//bool variables declaration,it will accept true or false only.(DataType variablename)
                   //=  ( is called assignment opertor,it takes data from rightside and given to left hand side variable)
                   //leftside=rightsidevalue(for understanding purposr written)
                   //variablename=value
            a = 100000;
            b = 1.2f;
            c = "hai";
            // c = 1;//if you assign wrong value to string it will throw compiletime error.
            d = 'a';
            e = false;
            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine("all variables data printed");

        }
    }
}
