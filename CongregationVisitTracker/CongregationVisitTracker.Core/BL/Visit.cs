using System;
using CongregationVisitTracker.DL.SQLite;

namespace CongregationVisitTracker.BL
{
	/// <summary>
	/// Represents a visit to a congregation family by Elders and/or Deacons.
	/// </summary>
	public class Visit
	{
		public Visit()
		{
		}

		[PrimaryKey, AutoIncrement]
		public int ID { get; set; }

		public DateTime VisitDate { get; set; }

		public string FamilyName { get; set; }

		public string FamilyMembersPresent { get; set; }

		public string Purpose { get; set; }

		public string Notes { get; set; }
	}
}
