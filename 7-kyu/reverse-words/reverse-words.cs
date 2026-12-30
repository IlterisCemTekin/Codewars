using System;
​
public static class Kata
{
  
  public static void Twist(ref string str, ref string h)
  {
      if(h == "")
        return;
    
      string t = "";
      for(int i = h.Length - 1;i >= 0;i--)
      {
         t = t + h[i];
      }
    
      str = str.Replace(h, t);
  }
  
  public static string ReverseWords(string str)
  {
    string hold = "";
    for(int i = 0; i < str.Length;i++)
    {
          char c = str[i];
          if(c == ' ')
          {
             Twist(ref str, ref hold); 
             hold = ""; 
          }
          else
          { 
            hold = hold + c;
          }
    }
    Twist(ref str, ref hold); 
    return str;
  }
}