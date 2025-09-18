using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TC_HengJiuGame.Models
{
    public class ReturnJsonData
    {
        public int code { get; set; }

        public string msg { get; set; }

        public object data { get; set; }
    }

    public class ReturnJsonListData
    {
        public int code { get; set; }

        public string msg { get; set; }

        public int count { get; set; }

        public IEnumerable<object> data { get; set; }
    }
}