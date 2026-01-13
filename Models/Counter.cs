using System;
using System.Collections.Generic;
using System.Text;

namespace Counter.Models
{
    public class Counter
    {
        public int Value { get; set; } = 0;

        public void Increment()
        {
            Value++;
        }

        public void Decrement()
        {
            Value--;
        }
    }
}
