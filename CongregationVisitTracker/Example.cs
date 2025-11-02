using System;
using System.Linq;
using CongregationVisitTracker.BL;
using CongregationVisitTracker.BL.Managers;

namespace CongregationVisitTracker.Examples
{
	/// <summary>
	/// Example usage of the Congregation Visit Tracker library.
	/// This demonstrates the main features and operations.
	/// </summary>
	public class ExampleUsage
	{
		public static void Main(string[] args)
		{
			Console.WriteLine("=== Congregation Visit Tracker - Example Usage ===\n");

			// Example 1: Create a new visit with Elders and Deacons
			Console.WriteLine("Example 1: Creating a new visit...");
			CreateSampleVisit();

			// Example 2: View all visits
			Console.WriteLine("\nExample 2: Viewing all visits...");
			ViewAllVisits();

			// Example 3: Search visits by family
			Console.WriteLine("\nExample 3: Searching visits by family name...");
			SearchByFamily("Smith Family");

			// Example 4: Get visits within a date range
			Console.WriteLine("\nExample 4: Getting visits in date range...");
			GetVisitsInDateRange();

			// Example 5: View visits by Elder or Deacon
			Console.WriteLine("\nExample 5: Finding visits by staff role...");
			GetVisitsByStaffRole("Elder");

			Console.WriteLine("\n=== Example Complete ===");
		}

		/// <summary>
		/// Example 1: Create a new visit with multiple staff members
		/// </summary>
		static void CreateSampleVisit()
		{
			// Create a new visit
			var visit = new Visit
			{
				VisitDate = DateTime.Now,
				FamilyName = "Smith Family",
				FamilyMembersPresent = "John Smith, Mary Smith, Sarah Smith",
				Purpose = "Encouragement and prayer for job transition",
				Notes = "Family is doing well despite challenges. John is looking for new employment. " +
				        "Prayed for wisdom and provision. Follow up in 2 weeks."
			};

			// Save the visit
			int visitId = VisitManager.SaveVisit(visit);
			Console.WriteLine($"Created visit #{visitId} for {visit.FamilyName}");

			// Add Elder to the visit
			var elder = new VisitStaff
			{
				VisitID = visitId,
				StaffName = "Pastor Robert Johnson",
				Role = "Elder"
			};
			VisitManager.SaveVisitStaff(elder);
			Console.WriteLine($"  - Added Elder: {elder.StaffName}");

			// Add Deacon to the visit
			var deacon = new VisitStaff
			{
				VisitID = visitId,
				StaffName = "Michael Williams",
				Role = "Deacon"
			};
			VisitManager.SaveVisitStaff(deacon);
			Console.WriteLine($"  - Added Deacon: {deacon.StaffName}");

			// Create another visit - Elder only
			var visit2 = new Visit
			{
				VisitDate = DateTime.Now.AddDays(-7),
				FamilyName = "Johnson Family",
				FamilyMembersPresent = "David Johnson, Rebecca Johnson",
				Purpose = "New member welcome visit",
				Notes = "Welcome to the church. Discussed small groups and volunteer opportunities."
			};

			int visitId2 = VisitManager.SaveVisit(visit2);
			var elder2 = new VisitStaff
			{
				VisitID = visitId2,
				StaffName = "Pastor Robert Johnson",
				Role = "Elder"
			};
			VisitManager.SaveVisitStaff(elder2);
			Console.WriteLine($"Created visit #{visitId2} for {visit2.FamilyName} with Elder only");
		}

		/// <summary>
		/// Example 2: View all visits in the system
		/// </summary>
		static void ViewAllVisits()
		{
			var visits = VisitManager.GetVisits();
			Console.WriteLine($"Total visits: {visits.Count}");

			foreach (var visit in visits)
			{
				Console.WriteLine($"\nVisit #{visit.ID}:");
				Console.WriteLine($"  Date: {visit.VisitDate.ToShortDateString()}");
				Console.WriteLine($"  Family: {visit.FamilyName}");
				Console.WriteLine($"  Members Present: {visit.FamilyMembersPresent}");
				Console.WriteLine($"  Purpose: {visit.Purpose}");

				// Get staff for this visit
				var staff = VisitManager.GetVisitStaffByVisit(visit.ID);
				Console.WriteLine($"  Staff on visit:");
				foreach (var s in staff)
				{
					Console.WriteLine($"    - {s.StaffName} ({s.Role})");
				}
			}
		}

		/// <summary>
		/// Example 3: Search for visits to a specific family
		/// </summary>
		static void SearchByFamily(string familyName)
		{
			var visits = VisitManager.GetVisitsByFamily(familyName);
			Console.WriteLine($"Found {visits.Count} visit(s) to {familyName}");

			foreach (var visit in visits)
			{
				Console.WriteLine($"  - {visit.VisitDate.ToShortDateString()}: {visit.Purpose}");
			}
		}

		/// <summary>
		/// Example 4: Get visits within a specific date range
		/// </summary>
		static void GetVisitsInDateRange()
		{
			var startDate = DateTime.Now.AddDays(-30);
			var endDate = DateTime.Now;

			var visits = VisitManager.GetVisitsByDateRange(startDate, endDate);
			Console.WriteLine($"Visits in last 30 days: {visits.Count}");

			foreach (var visit in visits)
			{
				Console.WriteLine($"  - {visit.VisitDate.ToShortDateString()}: {visit.FamilyName}");
			}
		}

		/// <summary>
		/// Example 5: Find all visits by staff role (Elder or Deacon)
		/// </summary>
		static void GetVisitsByStaffRole(string role)
		{
			var staffVisits = VisitManager.GetVisitStaffByRole(role);
			Console.WriteLine($"Total visits by {role}s: {staffVisits.Count}");

			// Group by staff name to show visit count per person
			var grouped = staffVisits.GroupBy(s => s.StaffName);
			foreach (var group in grouped)
			{
				Console.WriteLine($"  {group.Key}: {group.Count()} visit(s)");
			}
		}

		/// <summary>
		/// Example 6: Update an existing visit
		/// </summary>
		static void UpdateVisit(int visitId)
		{
			var visit = VisitManager.GetVisit(visitId);
			if (visit != null)
			{
				visit.Notes += "\n[UPDATE] Follow-up scheduled for next week.";
				VisitManager.SaveVisit(visit);
				Console.WriteLine($"Updated visit #{visitId}");
			}
		}

		/// <summary>
		/// Example 7: Delete a visit
		/// </summary>
		static void DeleteVisit(int visitId)
		{
			VisitManager.DeleteVisit(visitId);
			Console.WriteLine($"Deleted visit #{visitId} and associated staff records");
		}
	}
}
