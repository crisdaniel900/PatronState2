using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaState
{
public class Context
    {
    public Istate State { get; set; }

    public Context(Istate initialState)
        {
            State = initialState;
        }

    public void Request()
        {
            State.Handle(this);
        }
    }
}
