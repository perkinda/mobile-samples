using System;
using System.Collections.Generic;
using CongregationVisitTracker.BL;

namespace CongregationVisitTracker.BL.Managers
{
	/// <summary>
	/// Business Logic manager for visits.
	/// Provides high-level business operations for managing congregation visits.
	/// </summary>
	public static class VisitManager
	{
		static VisitManager()
		{
		}

		#region Visit Methods

		public static Visit GetVisit(int id)
		{
			return DAL.VisitManager.GetVisit(id);
		}

		public static IList<Visit> GetVisits()
		{
			return new List<Visit>(DAL.VisitManager.GetVisits());
		}

		public static IList<Visit> GetVisitsByFamily(string familyName)
		{
			return new List<Visit>(DAL.VisitManager.GetVisitsByFamily(familyName));
		}

		public static IList<Visit> GetVisitsByDateRange(DateTime startDate, DateTime endDate)
		{
			return new List<Visit>(DAL.VisitManager.GetVisitsByDateRange(startDate, endDate));
		}

		public static int SaveVisit(Visit item)
		{
			return DAL.VisitManager.SaveVisit(item);
		}

		public static int DeleteVisit(int id)
		{
			return DAL.VisitManager.DeleteVisit(id);
		}

		#endregion

		#region VisitStaff Methods

		public static VisitStaff GetVisitStaff(int id)
		{
			return DAL.VisitManager.GetVisitStaff(id);
		}

		public static IList<VisitStaff> GetVisitStaffByVisit(int visitId)
		{
			return new List<VisitStaff>(DAL.VisitManager.GetVisitStaffByVisit(visitId));
		}

		public static IList<VisitStaff> GetVisitStaffByName(string staffName)
		{
			return new List<VisitStaff>(DAL.VisitManager.GetVisitStaffByName(staffName));
		}

		public static IList<VisitStaff> GetVisitStaffByRole(string role)
		{
			return new List<VisitStaff>(DAL.VisitManager.GetVisitStaffByRole(role));
		}

		public static int SaveVisitStaff(VisitStaff item)
		{
			return DAL.VisitManager.SaveVisitStaff(item);
		}

		public static int DeleteVisitStaff(int id)
		{
			return DAL.VisitManager.DeleteVisitStaff(id);
		}

		#endregion

		#region Helper Methods

		/// <summary>
		/// Gets a complete visit with all staff members.
		/// Returns a tuple of the visit and its associated staff.
		/// </summary>
		public static Tuple<Visit, IList<VisitStaff>> GetVisitWithStaff(int visitId)
		{
			var visit = GetVisit(visitId);
			var staff = GetVisitStaffByVisit(visitId);
			return new Tuple<Visit, IList<VisitStaff>>(visit, staff);
		}

		/// <summary>
		/// Creates a complete visit record with staff members.
		/// </summary>
		public static int CreateVisitWithStaff(Visit visit, IList<VisitStaff> staffMembers)
		{
			int visitId = SaveVisit(visit);

			foreach (var staff in staffMembers)
			{
				staff.VisitID = visitId;
				SaveVisitStaff(staff);
			}

			return visitId;
		}

		#endregion
	}
}
