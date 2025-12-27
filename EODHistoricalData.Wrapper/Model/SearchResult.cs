using System;

namespace EOD.Model 
{
	/// <summary>
	/// 
	/// </summary>
	public class SearchResult 
	{
		/// <summary>
		/// 
		/// </summary>
		public string Code { get; set; } = null!;
		/// <summary>
		/// 
		/// </summary>
		public string Exchange { get; set; } = null!;
		/// <summary>
		/// 
		/// </summary>
		public string Name { get; set; } = null!;
		/// <summary>
		/// 
		/// </summary>
		public string Type { get; set; } = null!;
		/// <summary>
		/// 
		/// </summary>
		public string Country { get; set; } = null!;
		/// <summary>
		/// 
		/// </summary>
		public string Currency { get; set; } = null!;
		/// <summary>
		/// 
		/// </summary>
		public string ISIN { get; set; } = null!;
		/// <summary>
		/// 
		/// </summary>
		public bool IsPrimary { get; set; }
		/// <summary>
		/// 
		/// </summary>
		public decimal PreviousClose { get; set; }
		/// <summary>
		/// 
		/// </summary>
		public DateOnly PreviousCloseDate { get; set; }
	}
}
