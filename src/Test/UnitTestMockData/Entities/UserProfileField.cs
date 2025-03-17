using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestMockData.Entities
{
    /// <summary>
    /// UserProfileField
    /// </summary>
    public class UserProfileField
    {
        public string Type { get; set; }
        public int DisplayOrder { get; set; }
        public string Name { get; set; }
        public bool Editable { get; set; }
        public bool Mandatory { get; set; }
        public List<string> PossibleValues { get; set; }
        public string ValidationLogic { get; set; }
        public int MappingId { get; set; }
        public bool Expand { get; set; }
    }
}
