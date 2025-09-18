using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the bridge: ");
        string bridge = Console.ReadLine();

        if (IsValidBridge(bridge))
        {
            Console.WriteLine("VALID");
            Console.WriteLine(bridge.Length);
        }
        else
        {
            Console.WriteLine("INVALID");
        }
    }

    static bool IsValidBridge(string bridge)
    {
        
        if (bridge == null || bridge.Length < 2 || bridge[0] != '*' || bridge[bridge.Length - 1] != '*')
            return false;

      
        for (int k = 1; k < bridge.Length - 1; k++)
            if (bridge[k] == '*')
                return false;

     
        string inner = bridge.Substring(1, bridge.Length - 2);

       
        string revInner = new string(inner.ToCharArray().Reverse().ToArray());
        if (inner != revInner)
            return false;

    
        int n = inner.Length;
        int i = 0;
        while (i < n)
        {
            char c = inner[i];
            if (c == '=')
            {
                int j = i;
                while (j < n && inner[j] == '=') j++;
                int L = j - i;

                if (L > 3) return false;

                
                if (L == 3)
                {
                    int centerIndex = i + 1; 
                    if (centerIndex != n / 2) return false;
                }

                if (L == 2)
                {
                    bool leftPlus = (i - 1 >= 0 && inner[i - 1] == '+');
                    bool rightPlus = (j < n && inner[j] == '+');
                    if (!(leftPlus || rightPlus)) return false;
                }

                
                i = j;
            }
            else
            {
                
                if (c != '+') return false;
                i++;
            }
        }

        return true;
    }
}
