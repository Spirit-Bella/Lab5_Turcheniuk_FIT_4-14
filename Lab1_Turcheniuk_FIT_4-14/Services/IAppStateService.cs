using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_Turcheniuk_FIT_4_14.Services
{
    public interface IAppStateService
    {
        string CurrentUser { get; set; }
    }
}
