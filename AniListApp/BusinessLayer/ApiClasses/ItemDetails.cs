using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AniListApp.BusinessLayer.ApiClasses
{
    public class ItemDetails
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Genre
        {
            public int id { get; set; }
            public string name { get; set; }
        }

        public class MainPicture
        {
            public string medium { get; set; }
            public string large { get; set; }
        }

        public class Roota
        {
            public int id { get; set; }
            public string title { get; set; }
            public MainPicture main_picture { get; set; }
            public string start_date { get; set; }
            public string end_date { get; set; }
            public string synopsis { get; set; }
            public double mean { get; set; }
            public int rank { get; set; }
            public string status { get; set; }
            public List<Genre> genres { get; set; }
            public int num_episodes { get; set; }
            public int num_chapters { get; set; }
            public List<Studio> studios { get; set; }
            public MyListStatus my_list_status { get; set; }
        }

        public class Studio
        {
            public int id { get; set; }
            public string name { get; set; }
        }

        public class MyListStatus
        {
            public string status { get; set; }
            public double score { get; set; }
            public int num_episodes_watched { get; set; }
            public bool is_rewatching { get; set; }
            public string updated_at { get; set; }
        }

    }
}
