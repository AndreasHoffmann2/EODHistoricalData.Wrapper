using System;

namespace EOD.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class HistoricalDividend
    {
        /// <summary>
        /// 
        /// </summary>
        public DateOnly Date { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateOnly? DeclarationDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateOnly? RecordDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateOnly? PaymentDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string? Period { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal Value { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal UnadjustedValue { get; set; }
		/// <summary>
		/// 
		/// </summary>
		public string Currency { get; set; } = null!;
    }
}
