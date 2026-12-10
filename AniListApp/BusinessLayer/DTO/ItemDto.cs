using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AniListApp.BusinessLayer.DTO
{
    public class ItemDto
    {
        public int Id { get; set; }
        public string Image {  get; set; }
        public string Title { get; set; }
        public string Score { get; set; }
        public int Rank { get; set; }
        public string Status { get; set; }
    }
}
