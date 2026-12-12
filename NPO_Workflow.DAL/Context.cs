using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NPO_Workflow.DAL.Models;
//using NPO_Workflow.DAL.Services;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
namespace NPO_Workflow.DAL
{
    public class NPOContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<ArchivedOrder> ArchivedOrders { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
        public DbSet<WorkingDay> WorkingDays { get; set; }
        public NPOContext(DbContextOptions<NPOContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();
            modelBuilder.Entity<User>()
                .HasOne<Role>(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            modelBuilder.Entity<Role>()
                .HasKey(r => r.Id);
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.Name)
                .IsUnique();

            modelBuilder.Entity<AuditLog>()
                .HasKey(al => al.Id);
            modelBuilder.Entity<AuditLog>()
                .HasOne<User>(al => al.User)
                .WithMany(u  => u.AuditLogs)
                .HasForeignKey(al => al.UserId);
            modelBuilder.Entity<AuditLog>()
                .Property(e => e.Changes)
                .HasColumnType("jsonb");
            
            modelBuilder.Entity<WorkingDay>()
                .HasKey(wd => wd.Id);
            modelBuilder.Entity<WorkingDay>()
                .HasIndex(wd => wd.Date)
                .IsUnique();
            modelBuilder.Entity<WorkingDay>()
                .Property(wd => wd.Hours)
                .HasPrecision(4, 2);
            modelBuilder.Entity<WorkingDay>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint("CK_WorkingDays_Hours", "\"Hours\" BETWEEN 0 AND 24");
                });
            
            
            modelBuilder.Entity<Holiday>()
                .HasKey(h => h.Id);
            modelBuilder.Entity<Holiday>()
                .HasIndex(h => new { h.Day, h.Month })
                .IsUnique();
            modelBuilder.Entity<Holiday>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Holidays_ValidDate",
                        """
                        ("Month" IN (1, 3, 5, 7, 8, 10, 12) AND "Day" BETWEEN 1 AND 31)
                        OR
                        ("Month" IN (4, 6, 9, 11) AND "Day" BETWEEN 1 AND 30)
                        OR
                        ("Month" = 2 AND "Day" BETWEEN 1 AND 29)
                        """);
                    t.HasCheckConstraint("CK_Holidays_Name", "BTRIM(\"Name\") <> ''");
                });
            
            
            var utcConverter = new ValueConverter<DateTime, DateTime>(
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
            );

            var nullableUtcConverter = new ValueConverter<DateTime?, DateTime?>(
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v,
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v
            );

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime))
                    {
                        property.SetValueConverter(utcConverter);
                    }
                    else if (property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(nullableUtcConverter);
                    }
                }
            }
        }
        // public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        // {
        //     var changedEntries = ChangeTracker.Entries()
        // .Where(e => e.State == EntityState.Modified)
        // .ToList();
        //
        //     var deletedOrderIds = changedEntries
        //         .Where(e => e.Entity is Order order && order.IsDeleted)
        //         .Select(e => ((Order)e.Entity).Id)
        //         .ToList();
        //
        //     var deletedDetailIds = changedEntries
        //         .Where(e => e.Entity is Detail detail && detail.IsDeleted)
        //         .Select(e => ((Detail)e.Entity).Id)
        //         .ToList();
        //
        //     var deletedTechIds = changedEntries
        //         .Where(e => e.Entity is Technology tech && tech.IsDeleted)
        //         .Select(e => ((Technology)e.Entity).Id)
        //         .ToList();
        //
        //     if (deletedOrderIds.Any())
        //     {
        //         var detailIdsFromOrders = await Details
        //             .Where(d => deletedOrderIds.Contains(d.OrderId) && !d.IsDeleted)
        //             .Select(d => d.Id)
        //             .ToListAsync(cancellationToken);
        //
        //         if (detailIdsFromOrders.Any())
        //         {
        //             await Details.Where(d => detailIdsFromOrders.Contains(d.Id)).ExecuteUpdateAsync(s => s.SetProperty(x => x.IsDeleted, true), cancellationToken);
        //             deletedDetailIds.AddRange(detailIdsFromOrders);
        //         }
        //     }
        //
        //     if (deletedDetailIds.Any())
        //     {
        //         var techIdsFromDetails = await Technologies
        //             .Where(t => deletedDetailIds.Contains(t.DetailId) && !t.IsDeleted)
        //             .Select(t => t.Id)
        //             .ToListAsync(cancellationToken);
        //
        //         if (techIdsFromDetails.Any())
        //         {
        //             await Technologies.Where(t => techIdsFromDetails.Contains(t.Id)).ExecuteUpdateAsync(s => s.SetProperty(x => x.IsDeleted, true), cancellationToken);
        //             deletedTechIds.AddRange(techIdsFromDetails); 
        //         }
        //     }
        //     if (deletedTechIds.Any())
        //     {
        //         await TechnologyOperations
        //             .Where(to => deletedTechIds.Contains(to.TechnologyId) && !to.IsDeleted)
        //             .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsDeleted, true), cancellationToken);
        //     }
        //     var auditEntries = OnBeforeSaveChanges();
        //     var result = await base.SaveChangesAsync(cancellationToken);
        //     if (auditEntries.Any())
        //     {
        //         AuditLogs.AddRange(auditEntries);
        //         await base.SaveChangesAsync(cancellationToken);
        //     }
        //     return result;
        // }
        // private List<AuditLog> OnBeforeSaveChanges()
        // {
        //     ChangeTracker.DetectChanges();
        //     var auditEntries = new List<AuditLog>();
        //
        //     foreach (var entry in ChangeTracker.Entries())
        //     {
        //         if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
        //             continue;
        //
        //         var auditLog = new AuditLog
        //         {
        //             User = _currentUserService.UserName ?? "System",
        //             RequestPath = _currentUserService.RequestPath ?? string.Empty,
        //             TableName = entry.Entity.GetType().Name,
        //             CreatedAt = DateTime.UtcNow,
        //             Action = string.Empty,
        //             Changes = string.Empty
        //         };
        //         var oldValues = new Dictionary<string, object?>();
        //         var newValues = new Dictionary<string, object?>();
        //         
        //         var options = new JsonSerializerOptions
        //         {
        //             Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        //             WriteIndented = false 
        //         };
        //
        //         switch (entry.State)
        //         {
        //             case EntityState.Added:
        //                 auditLog.Action = "Create";
        //                 foreach (var prop in entry.CurrentValues.Properties)
        //                 {
        //                     newValues[prop.Name] = entry.CurrentValues[prop.Name];
        //                 }
        //                 auditLog.Changes = System.Text.Json.JsonSerializer.Serialize(new { New = newValues }, options);
        //                 break;
        //
        //             case EntityState.Deleted:
        //                 auditLog.Action = "Delete";
        //                 foreach (var prop in entry.OriginalValues.Properties)
        //                 {
        //                     oldValues[prop.Name] = entry.OriginalValues[prop.Name];
        //                 }
        //                 auditLog.Changes = System.Text.Json.JsonSerializer.Serialize(new { Old = oldValues }, options);
        //                 break;
        //
        //             case EntityState.Modified:
        //                 auditLog.Action = "Update";
        //                 foreach (var prop in entry.OriginalValues.Properties)
        //                 {
        //                     var original = entry.OriginalValues[prop.Name];
        //                     var current = entry.CurrentValues[prop.Name];
        //
        //                     if (Equals(original, current)) continue;
        //                     oldValues[prop.Name] = original;
        //                     newValues[prop.Name] = current;
        //                 }
        //                 auditLog.Changes = System.Text.Json.JsonSerializer.Serialize(new { Old = oldValues, New = newValues }, options);
        //                 break;
        //         }
        //
        //         auditEntries.Add(auditLog);
        //     }
        //
        //     return auditEntries;
        // }
    }
}
