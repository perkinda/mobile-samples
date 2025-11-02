using System;
using System.IO;
using CongregationVisitTracker.BL;
using System.Collections.Generic;

namespace CongregationVisitTracker.DAL
{
	/// <summary>
	/// Data Access Layer manager for visits.
	/// Provides a singleton instance of the database.
	/// </summary>
	public class VisitManager
	{
		DL.VisitDatabase _db = null;
		protected static string _dbLocation;
		protected static VisitManager _me;

		static VisitManager()
		{
			_me = new VisitManager();
		}

		protected VisitManager()
		{
			// Set the db location to the user's personal folder
			_dbLocation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "CongregationVisits.db3");

			// Instantiate the database
			this._db = new CongregationVisitTracker.DL.VisitDatabase(_dbLocation);
		}

		#region Visit Methods

		public static Visit GetVisit(int id)
		{
			return _me._db.GetVisit(id);
		}

		public static IEnumerable<Visit> GetVisits()
		{
			return _me._db.GetVisits();
		}

		public static IEnumerable<Visit> GetVisitsByFamily(string familyName)
		{
			return _me._db.GetVisitsByFamily(familyName);
		}

		public static IEnumerable<Visit> GetVisitsByDateRange(DateTime startDate, DateTime endDate)
		{
			return _me._db.GetVisitsByDateRange(startDate, endDate);
		}

		public static int SaveVisit(Visit item)
		{
			return _me._db.SaveVisit(item);
		}

		public static int DeleteVisit(int id)
		{
			return _me._db.DeleteVisit(id);
		}

		#endregion

		#region VisitStaff Methods

		public static VisitStaff GetVisitStaff(int id)
		{
			return _me._db.GetVisitStaff(id);
		}

		public static IEnumerable<VisitStaff> GetVisitStaffByVisit(int visitId)
		{
			return _me._db.GetVisitStaffByVisit(visitId);
		}

		public static IEnumerable<VisitStaff> GetVisitStaffByName(string staffName)
		{
			return _me._db.GetVisitStaffByName(staffName);
		}

		public static IEnumerable<VisitStaff> GetVisitStaffByRole(string role)
		{
			return _me._db.GetVisitStaffByRole(role);
		}

		public static int SaveVisitStaff(VisitStaff item)
		{
			return _me._db.SaveVisitStaff(item);
		}

		public static int DeleteVisitStaff(int id)
		{
			return _me._db.DeleteVisitStaff(id);
		}

		#endregion
	}
}
