using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Interface
{
    public interface IBackgroundServiceActivity
    {
        void Start();
        void Stop();
    }
}
