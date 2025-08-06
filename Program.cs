using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5._2._11
{
    // create a public class 


    public class StringCounting

    {
        //Create a method to count the last string 

        public int LastString(string s)
        {

            // initiate the length to be at 0

            int Length = 0;

            // set the i index starting from the last word ( the left)
            int i = s.Length - 1;

            // Create while loop 
            // check if we are still in the string 
            // if there is a space then move the left

            while (i >= 0 && s[i] == ' ')
                i--;

            // Create while loop , check if we are still in the string
            // if there is no space but rather a string then count one 


            while (i >= 0 && s[i] != ' ')
            {

                Length++;
                i--;
            }

            return Length; 


        }
                
        }
    }



}
