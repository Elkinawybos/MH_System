using Microsoft.EntityFrameworkCore;
using MH1_HotelCore.Models;

namespace MH1_HotelCore.Data
{
    /// <summary>
    /// DbContext الرئيسي لإدارة كل جداول النظام
    /// </summary>
    public class DatabaseContext : DbContext
    {
        public DatabaseContext() { }

        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        // ✅ جداول الموارد البشرية
        public DbSet<HR_EMP> HR_EMP { get; set; }
        public DbSet<HR_AccommodationPlaces> HR_AccommodationPlaces { get; set; }
        public DbSet<HR_FingerprintSettings> HR_FingerprintSettings { get; set; }
        public DbSet<HR_FingerprintBinding> HR_FingerprintBinding { get; set; }
        public DbSet<HR_FingerprintUsers> HR_FingerprintUsers { get; set; }
        public DbSet<HR_FingerprintLogs> HR_FingerprintLogs { get; set; }
        public DbSet<HR_FingerprintDevices> HR_FingerprintDevices { get; set; }

        // ✅ جداول النظام
        public DbSet<SYS_USERS> SYS_USERS { get; set; }
        public DbSet<SYS_ROL> SYS_ROL { get; set; }
        public DbSet<SystemLogs> SystemLogs { get; set; }
        public DbSet<Hotels> Hotels { get; set; }
        public DbSet<Departments> Departments { get; set; }

        // ✅ جداول المالية
        public DbSet<FIN_USERS> FIN_USERS { get; set; }

        // ✅ جداول التشغيل اليومية
        public DbSet<DailyAssignments> DailyAssignments { get; set; }
        public DbSet<MaintenanceRequests> MaintenanceRequests { get; set; }
        public DbSet<Rooms> Rooms { get; set; }

        // ✅ جداول الحضور والجزاءات
        public DbSet<HR_ATT> HR_ATT { get; set; }
        public DbSet<AttendanceLog> AttendanceLogs { get; set; }
        public DbSet<ConfirmedAbsenceView> ConfirmedAbsenceViews { get; set; }
        public DbSet<HR_DailyAttendanceGap> HR_DailyAttendanceGaps { get; set; }
        public DbSet<HR_SAN> HR_SAN { get; set; }

        // ✅ جداول إضافية من القاعدة
        public DbSet<GuestComplaints> GuestComplaints { get; set; }
        public DbSet<POS_Transactions> POS_Transactions { get; set; }
        public DbSet<DailySalesSummary> DailySalesSummaries { get; set; }
        public DbSet<v_AttendanceSummary> V_AttendanceSummaries { get; set; }
        public DbSet<v_ShiftSummary> V_ShiftSummaries { get; set; }
        public DbSet<v_WorkPoliciesReport> V_WorkPoliciesReports { get; set; }
        public DbSet<HR_LatestLogPerEmp> HR_LatestLogPerEmp { get; set; }
        public DbSet<HR_EmployeeStatusToday> HR_EmployeeStatusToday { get; set; }
        public DbSet<HR_LEAVE> HR_LEAVE { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ تأكيد أسماء الجداول زي القاعدة
            modelBuilder.Entity<HR_EMP>().ToTable("HR_EMP");
            modelBuilder.Entity<HR_AccommodationPlaces>().ToTable("HR_AccommodationPlaces");
            modelBuilder.Entity<SYS_USERS>().ToTable("SYS_USERS");
            modelBuilder.Entity<SYS_ROL>().ToTable("SYS_ROL");
            modelBuilder.Entity<FIN_USERS>().ToTable("FIN_USERS");
            modelBuilder.Entity<DailyAssignments>().ToTable("DailyAssignments");
            modelBuilder.Entity<MaintenanceRequests>().ToTable("MaintenanceRequests");
            modelBuilder.Entity<Rooms>().ToTable("Rooms");
            modelBuilder.Entity<SystemLogs>().ToTable("SystemLogs");
            modelBuilder.Entity<Hotels>().ToTable("Hotels");
            modelBuilder.Entity<Departments>().ToTable("Departments");
            modelBuilder.Entity<GuestComplaints>().ToTable("GuestComplaints");
            modelBuilder.Entity<POS_Transactions>().ToTable("POS_Transactions");
            modelBuilder.Entity<HR_ATT>().ToTable("HR_ATT");
            modelBuilder.Entity<AttendanceLog>().ToTable("AttendanceLog");
            modelBuilder.Entity<ConfirmedAbsenceView>().ToTable("ConfirmedAbsenceView");
            modelBuilder.Entity<HR_DailyAttendanceGap>().ToTable("HR_DailyAttendanceGap");
            modelBuilder.Entity<DailySalesSummary>().ToTable("DailySalesSummary");
            modelBuilder.Entity<v_AttendanceSummary>().ToTable("v_AttendanceSummary");
            modelBuilder.Entity<v_ShiftSummary>().ToTable("v_ShiftSummary");
            modelBuilder.Entity<v_WorkPoliciesReport>().ToTable("v_WorkPoliciesReport");
            modelBuilder.Entity<HR_SAN>().ToTable("HR_SAN");
            modelBuilder.Entity<HR_FingerprintDevices>().ToTable("HR_FingerprintDevices");

            // ✅ مفتاح أساسي للبصمة
            modelBuilder.Entity<HR_FingerprintUsers>(entity =>
            {
                entity.HasKey(e => e.FingerUserID);
            });

            // ✅ كيانات بدون مفتاح (Views / Logs)
            modelBuilder.Entity<AttendanceLog>().HasNoKey();
            modelBuilder.Entity<ConfirmedAbsenceView>().HasNoKey();
            modelBuilder.Entity<HR_LatestLogPerEmp>().HasNoKey();
            modelBuilder.Entity<HR_EmployeeStatusToday>().HasNoKey();
            modelBuilder.Entity<v_AttendanceSummary>().HasNoKey();
            modelBuilder.Entity<v_ShiftSummary>().HasNoKey();
            modelBuilder.Entity<v_WorkPoliciesReport>().HasNoKey();

            base.OnModelCreating(modelBuilder);
        }
    }
}
