using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TourProjects.EntityLayer.Concrete
{
    public class Category
    {
       public int CategoryID { get; set; }

        public string CategoryName { get; set; }

        public bool CategoryStatus { get; set; }

        public List<Product> Products { get; set; }




        //int x;//Field

        //public int y { get; set; }//Property

        //void test()
        //{
        //    int z;//Local Variable


    }
    }

