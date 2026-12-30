public class CountingDuplicates {
    public static int duplicateCount(String text) {
       text = text.toLowerCase();
       int dupe = 0;
       String block = "";
       for(int i = 0;i < text.length();i++)
       {
            int count = 0;
            
            if(block.indexOf(text.charAt(i)) == -1)
            {
              for(int j = 0;j < text.length();j++)
              {
                 if(text.charAt(i) == text.charAt(j)) 
                   count++;
              }
              if(count >= 2)
              {
                  block = block + text.charAt(i);
                  dupe++;  
              }
            }
       }
      
       return dupe;
    }
}