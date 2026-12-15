using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.Dividends
{
    /// <summary>
    /// Query options for the Dividends API
    /// </summary>
    public class DividendsQueryOptions
    {
        /// <summary>
        /// Stock ticker symbol (e.g. AAPL, MSFT, KO). A cashtag ($AAPL), exchange prefix (NASDAQ:AAPL) or .US suffix (AAPL.US) is accepted.
        /// </summary>
        [JsonProperty("ticker")]
        public string Ticker { get; set; }

        /// <summary>
        /// Which series to return in the history list: quarterly (default) or annual. Any other value returns a 400.
        /// </summary>
        [JsonProperty("period")]
        public string Period { get; set; }

        /// <summary>
        /// Number of periods to return in the history list (1-25). Defaults to 5.
        /// </summary>
        [JsonProperty("limit")]
        public int? Limit { get; set; }

        /// <summary>
        /// Add a metrics block with the trailing annual dividend, dividend yield and payout ratio.
        /// </summary>
        [JsonProperty("metrics")]
        public bool? Metrics { get; set; }
    }
}
