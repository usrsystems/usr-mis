using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Services
{

    public class ScrollToNodeMessage : ValueChangedMessage<(double X, double Y)>
    {
        public ScrollToNodeMessage((double X, double Y) value) : base(value)
        {
        }
    }

}
