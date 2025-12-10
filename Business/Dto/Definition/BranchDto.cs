using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Dto.Definition
{
    public class BranchCreateDto
    {
        public string BID { get; set; }
        public string? BName { get; set; }
        public string? ContP { get; set; }
        public string? Adres { get; set; }
    }
    public class BranchUpdateDto
    {
        public string? BName { get; set; }
        public string? ContP { get; set; }
        public string? Adres { get; set; }
    }
    public class BranchDto
    {
        public string BID { get; set; }
        public string? BName { get; set; }
        public string? ContP { get; set; }
        public string? Adres { get; set; }
    }

}
