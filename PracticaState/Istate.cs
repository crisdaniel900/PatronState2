using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaState
{
    public interface Istate
    {
        void Handle(Context context);
    }
}
