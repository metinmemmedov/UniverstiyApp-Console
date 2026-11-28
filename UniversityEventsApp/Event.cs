using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityEventsApp
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime EventDate { get; set; }
        public int MaxParticipants { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | Ad: {Name} | Tarix: {EventDate:yyyy-MM-dd HH:mm} | Maks. İştirakçı: {MaxParticipants}";
        }
    }
}
