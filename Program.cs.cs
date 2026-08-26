/******************************************************************************

                            Online C# Compiler.
                Code, Compile, Run and Debug C# program online.
Write your code in this editor and press "Run" button to execute it.

*******************************************************************************/

using System;
class HelloWorld {
  static void Main() {
      
      double m,cm;
      
      Console.WriteLine("Ingrese m: ");
      m = double.Parse(Console.ReadLine());
      
      cm = m * 100;
      
      
    Console.WriteLine($" {m:F2} metro es igual a {cm:F2} centrimetros");
    Console.ReadLine();
  }
}