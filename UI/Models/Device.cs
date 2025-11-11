using PlugInBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalScale.Models
{
    public class Device
    {
        public Device(int id, string name, IDigitalScaleCommand? command = null)
        {
            Id = id;
            Name = name;
            Command = command;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public IDigitalScaleCommand? Command { get; set; }
    }
}
