using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared.Models
{
    public class Asset : AssetEntity
    {
        private string _pk;

        public override string Id => $"ASSET${this.SourceStorageAccountName}${this.SourceContainerName}";

        public override string Pk
        {
            get 
            {
                if (_pk == null)
                {
                    _pk = Id;
                }

                return _pk;
            }
            set
            {
                _pk = value ?? Id;
            }
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var temp = (Asset)obj;

            return Id == temp.Id && Pk == temp.Pk;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Pk);
        }
    }
}
