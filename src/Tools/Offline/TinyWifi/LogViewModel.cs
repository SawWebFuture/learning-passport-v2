using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wifi
{
    public class LogViewModel : INotifyPropertyChanged
    {
        private string _log;
        public string Log {
            get
            {
                return this._log;
            }
            set
            {
                this._log = _log + "\n" + value;
                this.RaisePropertyChanged("Log");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void RaisePropertyChanged(string propName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
