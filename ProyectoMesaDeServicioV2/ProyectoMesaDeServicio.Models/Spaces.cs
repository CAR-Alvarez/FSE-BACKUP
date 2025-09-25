using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Spaces
    {
        [JsonProperty("topic")]
        public topic topic { get; set; }
        [JsonProperty("invitees")]
        public List<invitees> invitees { get; set; }
        [JsonProperty("startDateTime")]
        public String startDateTime { get; set; }
        [JsonProperty("endDateTime")]
        public String endDateTime { get; set; }
        [JsonProperty("informChannel")]
        public String informChannel { get; set; }

    }
        public class Token2
        {
            [JsonProperty("access_token")]
            public string access_token { get; set; }

            [JsonProperty("refresh_token")]
            public string refresh_token { get; set; }
        }

        public class topic
        {
            [JsonProperty("id")]
            public string id { get; set; }
            [JsonProperty("title")]
            public string title { get; set; }
            [JsonProperty("description")]
            public string description { get; set; }
            [JsonProperty("type")]
            public string type { get; set; }
        }

        public class invitees
        {
            [JsonProperty("inviteeType")]
            public string inviteeType { get; set; }

            [JsonProperty("invitee")]
            public string invitee { get; set; }
            [JsonProperty("role")]
            public string role { get; set; }
        }

       public class RespuestaSpace
    {
        [JsonProperty("data")]
        public List<ResponseData> data { get; set; }
        
    }

    public class ResponseData
    {
        [JsonProperty("topicId")]
        public string topicId { get; set; }

        [JsonProperty("startDateTime")]
        public string startDateTime { get; set; }
        [JsonProperty("endDateTime")]
        public string endDateTime { get; set; }
        [JsonProperty("_id")]
        public string _id { get; set; }
        [JsonProperty("invitees")]
        public List<invitees> invitees { get; set; }
        [JsonProperty("created")]
        public string created { get; set; }
    }

}
