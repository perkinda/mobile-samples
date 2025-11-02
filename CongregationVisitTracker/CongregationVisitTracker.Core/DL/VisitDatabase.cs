using System;
using System.Linq;
using CongregationVisitTracker.BL;
using System.Collections.Generic;
using CongregationVisitTracker.DL.SQLite;

namespace CongregationVisitTracker.DL
{
	/// <summary>
	/// VisitDatabase builds on SQLite.Net and represents the Congregation Visit Tracker database.
	/// It contains methods for retrieval and persistence as well as db creation, all based on the
	/// underlying ORM.
	/// </summary>
	public class VisitDatabase : SQLiteConnection
	{
		/// <summary>
		/// Initializes a new instance of the VisitDatabase.
		/// If the database doesn't exist, it will create the database and all the tables.
		/// </summary>
		/// <param name='path'>
		/// Path to the database file.
		/// </param>
		public VisitDatabase(string path) : base(path)
		{
			// Create the tables
			CreateTable<Visit>();
			CreateTable<VisitStaff>();
		}

		#region Visit Operations

		/// <summary>
		/// Gets all visits from the database.
		/// </summary>
		public IEnumerable<Visit> GetVisits()
		{
			return (from v in this.Table<Visit>()
					orderby v.VisitDate descending
					select v);
		}

		/// <summary>
		/// Gets a specific visit by ID.
		/// </summary>
		public Visit GetVisit(int id)
		{
			return (from v in Table<Visit>()
					where v.ID == id
					select v).FirstOrDefault();
		}

		/// <summary>
		/// Gets visits for a specific family.
		/// </summary>
		public IEnumerable<Visit> GetVisitsByFamily(string familyName)
		{
			return (from v in this.Table<Visit>()
					where v.FamilyName == familyName
					orderby v.VisitDate descending
					select v);
		}

		/// <summary>
		/// Gets visits within a date range.
		/// </summary>
		public IEnumerable<Visit> GetVisitsByDateRange(DateTime startDate, DateTime endDate)
		{
			return (from v in this.Table<Visit>()
					where v.VisitDate >= startDate && v.VisitDate <= endDate
					orderby v.VisitDate descending
					select v);
		}

		/// <summary>
		/// Saves a visit to the database (insert or update).
		/// </summary>
		public int SaveVisit(Visit item)
		{
			if (item.ID != 0)
			{
				base.Update(item);
				return item.ID;
			}
			else
			{
				return base.Insert(item);
			}
		}

		/// <summary>
		/// Deletes a visit from the database.
		/// </summary>
		public int DeleteVisit(int id)
		{
			// Delete associated staff records first
			var staffRecords = GetVisitStaffByVisit(id);
			foreach (var staff in staffRecords)
			{
				DeleteVisitStaff(staff.ID);
			}

			return base.Delete<Visit>(new Visit() { ID = id });
		}

		#endregion

		#region VisitStaff Operations

		/// <summary>
		/// Gets all staff records for a specific visit.
		/// </summary>
		public IEnumerable<VisitStaff> GetVisitStaffByVisit(int visitId)
		{
			return (from vs in this.Table<VisitStaff>()
					where vs.VisitID == visitId
					select vs);
		}

		/// <summary>
		/// Gets a specific visit staff record by ID.
		/// </summary>
		public VisitStaff GetVisitStaff(int id)
		{
			return (from vs in Table<VisitStaff>()
					where vs.ID == id
					select vs).FirstOrDefault();
		}

		/// <summary>
		/// Gets all visits that a specific staff member participated in.
		/// </summary>
		public IEnumerable<VisitStaff> GetVisitStaffByName(string staffName)
		{
			return (from vs in this.Table<VisitStaff>()
					where vs.StaffName == staffName
					select vs);
		}

		/// <summary>
		/// Gets all visits by Elders or Deacons.
		/// </summary>
		public IEnumerable<VisitStaff> GetVisitStaffByRole(string role)
		{
			return (from vs in this.Table<VisitStaff>()
					where vs.Role == role
					select vs);
		}

		/// <summary>
		/// Saves a visit staff record to the database (insert or update).
		/// </summary>
		public int SaveVisitStaff(VisitStaff item)
		{
			if (item.ID != 0)
			{
				base.Update(item);
				return item.ID;
			}
			else
			{
				return base.Insert(item);
			}
		}

		/// <summary>
		/// Deletes a visit staff record from the database.
		/// </summary>
		public int DeleteVisitStaff(int id)
		{
			return base.Delete<VisitStaff>(new VisitStaff() { ID = id });
		}

		#endregion
	}
}
