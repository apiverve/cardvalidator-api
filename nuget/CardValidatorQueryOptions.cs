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

        /// <summary>
        /// Optional card expiry date as MM/YY or MM/YYYY (e.g. 12/2030). When given, expiryValid and expired report on it. Never send the CVV
        /// </summary>
        [JsonProperty("expiry")]
        public string Expiry { get; set; }
    }
}
