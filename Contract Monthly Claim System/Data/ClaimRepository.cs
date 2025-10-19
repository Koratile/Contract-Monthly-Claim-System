/*
using Contract_Monthly_Claim_System.Models;
using System.Collections.Concurrent;

namespace Contract_Monthly_Claim_System.Data
{
    /// <summary>
    /// Simple thread-safe in-memory repository for claims.
    /// Data persists while the app runs, is lost on restart.
    /// </summary>
    public static class ClaimRepository
    {
        private static readonly ConcurrentDictionary<int, Claim> _claims = new();
        private static int _nextId = 100;

        // Seed with sample claims
        static ClaimRepository()
        {
            Add(new Claim
            {
                LecturerName = "Dr. Smith",
                MonthYear = new DateTime(2025, 1, 1),
                Hours = 40,
                Rate = 250,
                Status = ClaimStatus.Pending
            });
            Add(new Claim
            {
                LecturerName = "Prof. Johnson",
                MonthYear = new DateTime(2025, 2, 1),
                Hours = 35,
                Rate = 250,
                Status = ClaimStatus.Submitted
            });
        }

        public static IEnumerable<Claim> GetAll() => _claims.Values.OrderByDescending(c => c.SubmitDate);

        public static IEnumerable<Claim> GetByLecturer(string lecturerName) =>
            _claims.Values.Where(c => c.LecturerName.Equals(lecturerName, StringComparison.OrdinalIgnoreCase));

        public static IEnumerable<Claim> GetPending() =>
            _claims.Values.Where(c => c.Status == ClaimStatus.Pending || c.Status == ClaimStatus.Submitted);

        public static Claim? Get(int id) => _claims.TryGetValue(id, out var c) ? c : null;

        public static Claim Add(Claim claim)
        {
            var id = Interlocked.Increment(ref _nextId);
            claim.Id = id;
            claim.SubmitDate = DateTime.Now;
            _claims[id] = claim;
            return claim;
        }

        public static bool Update(Claim claim)
        {
            if (!_claims.ContainsKey(claim.Id)) return false;
            _claims[claim.Id] = claim;
            return true;
        }

        public static bool Delete(int id) => _claims.TryRemove(id, out _);
    }
}
*/ //commented out
