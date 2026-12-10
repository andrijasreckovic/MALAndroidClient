using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AniListApp.BusinessLayer.ApiClasses
{
    public class AnimeRankingItem
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Datum
        {
            public Node node { get; set; }
            public Ranking ranking { get; set; }
            public ListStatus list_status { get; set; }
        }

        public class MainPicture
        {
            public string medium { get; set; }
            public string large { get; set; }
        }

        public class Node
        {
            public int id { get; set; }
            public string title { get; set; }
            public MainPicture main_picture { get; set; }

            public double mean { get; set; }
        }

        public class ListStatus
        {
            public string status { get; set; }
            public int score { get; set; }
            public int num_episodes_watched { get; set; }
            public bool is_rewatching { get; set; }
            public string start_date { get; set; }
            public string finish_date { get; set; }
            public int priority { get; set; }
            public int num_times_rewatched { get; set; }
            public int rewatch_value { get; set; }
            public List<string> tags { get; set; }
            public string comments { get; set; }
            public string updated_at { get; set; }
        }

        public class Paging
        {
            public string next { get; set; }
        }

        public class Ranking
        {
            public int rank { get; set; }
        }

        public class Root
        {
            public List<Datum> data { get; set; }
            public Paging paging { get; set; }
        }


    }
}
