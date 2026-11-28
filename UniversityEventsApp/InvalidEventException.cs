using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityEventsApp
{
    public class InvalidEventException: Exception
    {
        public InvalidEventException(string message) : base(message)
        {
        }
    }
}
