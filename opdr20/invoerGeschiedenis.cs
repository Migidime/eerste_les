using System;
using System.Collections.Generic;
using System.Text;

namespace opdr20
{
    public class invoerGeschiedenis
    {
       
        public int returngetal { get; }
      
        public static List<invoerGeschiedenis> invoerGeschiedenissen;
        public static object list;

        public invoerGeschiedenis( int returngetal )
        {

            
            this.returngetal = returngetal;
            



        }


        public string PrintinvoerGeschiedenis()
        {


            return $"{returngetal}";

        }






    } 
}
