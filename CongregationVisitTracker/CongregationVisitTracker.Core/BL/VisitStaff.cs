using System;
using CongregationVisitTracker.DL.SQLite;

namespace CongregationVisitTracker.BL
{
	/// <summary>
	/// Represents a staff member (Elder or Deacon) participating in a visit.
	/// </summary>
	public class VisitStaff
	{
		public VisitStaff()
		{
		}

		[PrimaryKey, AutoIncrement]
		public int ID { get; set; }

		public int VisitID { get; set; }

		public string StaffName { get; set; }

		/// <summary>
		/// Role: "Elder" or "Deacon"
		/// </summary>
		public string Role { get; set; }
	}
}
