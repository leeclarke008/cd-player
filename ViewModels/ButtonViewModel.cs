using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cdplayer.ViewModels
{
    public class ButtonViewModel
    {
        public ButtonViewModel(string name)
        {
            this.Name = name;
        }

        public string Name { get; private set; }
    }
}
