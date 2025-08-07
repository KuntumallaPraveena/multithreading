using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace multithreading
{
    class myclass
    {
        internal void Method1()
        {
            for(int i=0; i<10;i++)
            {
                Console.WriteLine("Method 1 value is:" + i);
            }
        }
        internal void Method2()
        {
            for(int i=0;i<10;i++)
            {
                Console.WriteLine("Mrthod 2 value is:" + i);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass m = new myclass();
            ThreadStart tstart = new ThreadStart(m.Method1);
            Thread thr1 = new Thread(tstart);
            thr1.Start();
            ThreadStart tstart1 = new ThreadStart(m.Method2);
            Thread thr2 = new Thread(tstart1);
            thr2.Start();

        }
    }
}
