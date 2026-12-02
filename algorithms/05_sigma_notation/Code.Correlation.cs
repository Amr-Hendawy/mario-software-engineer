
 using System;

class Program
{

static void Main(string[] args)
    {
        System.Console.WriteLine("please enter the count of number do you Want");
        int n=int.Parse(Console.ReadLine());
       double [] x =new double[n] ;
       double [] y =new double[n] ;
       double Total_xy=0; /**/
       double Total_X=0 ;/**/
       double Total_Y=0;/**/
       double XY;/**/
       double FiristPart;/**/
       double Numerator;/**/
       double Total_XX=0;
       double Total_YY=0;
     
       double Total_X_squared;
       double Total_y_Squared;
       double First_Denominator = 0;
double Second_Denominator = 0;
double Denominator;
double R;
 
      for(int i = 0; i < n; i++)
        {
            System.Console.WriteLine("enter the element of X");
            x[i]=double.Parse(Console.ReadLine());
            System.Console.WriteLine("enter the element of Y");
            y[i]=double.Parse(Console.ReadLine());
            Total_xy+=x[i]*y[i];
            Total_X+=x[i];
            Total_Y+=x[i];
            Total_XX+=x[i]*x[i];
            Total_YY+=y[i]*y[i];
       
        }
 
          FiristPart=n*Total_xy;
            XY=Total_X*Total_Y;
          Numerator=FiristPart-XY;
          /*جزء المقام */
               Total_X_squared=Total_X*Total_X;
            Total_y_squared=Total_Y*Total_Y;
            
                 First_Denominator=(n*Total_XX)-Total_X_squared;
        Second_Denominator=(n*Total_YY)-Total_y_Squared;
        Denominator=Math.Sqrt(First_Denominator*Second_Denominator);
        R=Numerator/Denominator;
        System.Console.WriteLine("Correlation is = "+R);
    }}