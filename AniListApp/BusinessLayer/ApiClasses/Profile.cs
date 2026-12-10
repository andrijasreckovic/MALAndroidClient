using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AniListApp.BusinessLayer.ApiClasses
{
    public class Profile
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class AnimeStatistics
        {
            public int num_items_watching { get; set; }
            public int num_items_completed { get; set; }
            public int num_items_on_hold { get; set; }
            public int num_items_dropped { get; set; }
            public int num_items_plan_to_watch { get; set; }
            public int num_items { get; set; }
            public double num_days_watched { get; set; }
            public double num_days_watching { get; set; }
            public double num_days_completed { get; set; }
            public double num_days_on_hold { get; set; }
            public double num_days_dropped { get; set; }
            public double num_days { get; set; }
            public int num_episodes { get; set; }
            public int num_times_rewatched { get; set; }
            public double mean_score { get; set; }
        }

        public class Root
        {
            public int id { get; set; }
            public string name { get; set; }
            public string picture { get; set; }
            public string gender { get; set; }
            public string birthday { get; set; }
            public string location { get; set; }
            public DateTime joined_at { get; set; }
            public AnimeStatistics anime_statistics { get; set; }
            public string time_zone { get; set; }
            public bool is_supporter { get; set; }
        }


    }
}
