 using System;

class Program
{
 static void Main(string[] args)
{
 double[] Arr;
 double num =0 ;
 double total =0;
 double ave =0;
 double A=0;
 double B;
 double Sd;


Console.WriteLine("How Many Number ?");
num = int.Parse (Console.ReadLine());
Arr = new double[(int)num];
    for (int i =0;i<num;i++)
    {
        System.Console.WriteLine("enter your number "+i);
        Arr[i]=double.Parse(System.Console.ReadLine());
        total+=Arr[i];
      
     
    }
         ave = (double)total/num;

     for (int i =0;i<num;i++)
    {
     A+=Math.Pow (Arr[i]-ave ,2);
  
    }
       B=A/num;
     Sd = Math.Sqrt(B);
     System.Console.WriteLine("ave =="+ave);
     System.Console.WriteLine("Sd =="+Sd);

}}