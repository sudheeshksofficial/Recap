using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seasharp
{
    internal class Arrayssharp
    {
        public void arrayoperation()
        {
            string[] namelist = { "ram","mandir","yojan","ujwal","scheme"};
            int[] numberlist = { 1, 2, 3, 4, 5, 6 ,3};

            int largestnumber = numberlist.Max();
            Console.WriteLine("the largest number is : " + largestnumber);

            var secondlargest = numberlist.Distinct().OrderByDescending(x => x).Skip(1).First();

            Console.WriteLine("the second largest number is : " + secondlargest);

            //numberlist.Reverse();

            //numberlist.ToList().ForEach(x => Console.WriteLine("Reverse ordere value "+x));

            var duplicateValue = numberlist.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key);

            foreach (var pair in duplicateValue) {
                Console.WriteLine(pair);
            }

            foreach (var item in numberlist)
            {
                if (item %2 == 0)
                {
                    Console.WriteLine("Event number is : "+item);
                }
                else
                {
                    Console.WriteLine("odd value is : "+item);
                }
            }

            Dictionary<int, int> freq = new Dictionary<int, int>();

            foreach (int num in numberlist)
            {
                if (freq.ContainsKey(num))
                    freq[num]++;
                else
                    freq[num] = 1;
            }

            Console.WriteLine("Number Frequencies:");

            foreach (var item in freq)
            {
                Console.WriteLine(item.Key + " => " + item.Value);
            }


            //Console.WriteLine("array item is : ");

            //foreach (var item in namelist)
            //{
            //    Console.WriteLine(item);
            //}
        }
    }
}
