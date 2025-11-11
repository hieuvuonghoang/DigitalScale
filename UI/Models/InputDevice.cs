using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalScale.Models
{
    public class InputDevice
    {
        public int Port { get; set; }
        public int BaudRate { get; set; }
        public Guid DeviceId { get; set; }
    }
}
