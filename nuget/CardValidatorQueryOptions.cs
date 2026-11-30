using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.CardValidator
{
    /// <summary>
    /// Query options for the Card Validator API
    /// </summary>
    public class CardValidatorQueryOptions
    {
        /// <summary>
        /// The card number to validate, up to 19 digits; spaces or dashes between digit groups are accepted
        /// </summary>
        [JsonProperty("number")]
        public string Number { get; set; }
    }
}
