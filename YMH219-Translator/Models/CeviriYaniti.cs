using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;



namespace YMH219_Translator.Models
{
    internal class CeviriYaniti
    {
        [JsonPropertyName("responseData")]
        public YanitVerisi? ResponseData { get; set; }

        [JsonPropertyName("responseDetails")]
        public string? ResponseDetails { get; set; }

    }
    //JSON'daki 'reponseData' kutunsunun içindeki 'translatedText' alanını karşılayacak property
    public class YanitVerisi
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }
    }
}
