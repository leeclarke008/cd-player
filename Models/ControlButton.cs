using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cdplayer.Models
{
    public class ControlButton
    {
        public ControlButton(string name)
        {
            this.Name = name;
        }

        public string Name { get; private set; }
    }
}
