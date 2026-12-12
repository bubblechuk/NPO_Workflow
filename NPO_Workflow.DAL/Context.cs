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
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<PartType> PartTypes { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Operation> Operations { get; set; }
        public DbSet<TechnologyOperation> TechnologyOperations { get; set; }
        public DbSet<Technology> Technologies { get; set; }
        public DbSet <ProductTechnology> ProductTechnologies { get; set; }
        public NPOContext(DbContextOptions<NPOContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            #region Users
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
            #endregion
            #region AuditLogs
            modelBuilder.Entity<AuditLog>()
                .HasKey(al => al.Id);
            modelBuilder.Entity<AuditLog>()
                .HasOne<User>(al => al.User)
                .WithMany(u  => u.AuditLogs)
                .HasForeignKey(al => al.UserId);
            modelBuilder.Entity<AuditLog>()
                .Property(e => e.Changes)
                .HasColumnType("jsonb");
            #endregion
            #region WorkingDays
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
            #endregion
            #region Holidays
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
            #endregion
            #region OrderStatuses
            modelBuilder.Entity<OrderStatus>()
                .HasKey(os => os.Id);
            modelBuilder.Entity<OrderStatus>()
                .Property(os => os.Name)
                .HasMaxLength(50);
            modelBuilder.Entity<OrderStatus>()
                .HasIndex(os => os.Name)
                .IsUnique();
            modelBuilder.Entity<OrderStatus>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_OrderStatuses_Name",
                        "BTRIM(\"Name\") <> ''");
                });
            #endregion
            #region ProductTypes
            modelBuilder.Entity<ProductType>()
                .HasKey(pt => pt.Id);
            modelBuilder.Entity<ProductType>()
                .Property(pt => pt.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<ProductType>()
                .HasIndex(pt => pt.Name)
                .IsUnique();
            modelBuilder.Entity<ProductType>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_ProductTypes_Name",
                        "BTRIM(\"Name\") <> ''");
                });
            #endregion
            #region PartTypes
            modelBuilder.Entity<PartType>()
                .HasKey(pty => pty.Id);
            modelBuilder.Entity<PartType>()
                .Property(pty => pty.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<PartType>()
                .HasIndex(os => os.Name)
                .IsUnique();
            modelBuilder.Entity<PartType>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_PartTypes_Name",
                        "BTRIM(\"Name\") <> ''");
                });
            #endregion
            #region Units
            modelBuilder.Entity<Unit>()
                .HasKey(u => u.Id);
            modelBuilder.Entity<Unit>()
                .Property(u => u.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<Unit>()
                .Property(u => u.Symbol)
                .HasMaxLength(20);
            modelBuilder.Entity<Unit>()
                .HasIndex(u => u.Name)
                .IsUnique();
            modelBuilder.Entity<Unit>()
                .HasIndex(u => u.Symbol)
                .IsUnique();
            modelBuilder.Entity<Unit>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Units_Name",
                        "BTRIM(\"Name\") <> ''");
                    t.HasCheckConstraint(
                        "CK_Units_Symbol",
                        "BTRIM(\"Symbol\") <> ''");
                });
            #endregion
            #region Operations
            modelBuilder.Entity<Operation>()
                .HasKey(op => op.Id);
            modelBuilder.Entity<Operation>()
                .Property(op => op.Name)
                .HasMaxLength(150);
            modelBuilder.Entity<Operation>()
                .Property(op => op.PreparationDuration)
                .HasPrecision(5, 2);
            modelBuilder.Entity<Operation>()
                .Property(op => op.NominalDuration)
                .HasPrecision(5, 2);
            modelBuilder.Entity<Operation>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Operations_Name",
                        "BTRIM(\"Name\") <> ''");
                    t.HasCheckConstraint(
                        "CK_Operations_PreparationDuration", "\"PreparationDuration\" >= 0");
                    t.HasCheckConstraint(
                        "CK_Operations_NominalDuration", "\"NominalDuration\" > 0");
                });
            #endregion
            #region TechnologyOperations
            modelBuilder.Entity<TechnologyOperation>()
                .HasKey(op => op.Id);
            modelBuilder.Entity<TechnologyOperation>()
                .Property(op => op.PreparationDuration)
                .HasPrecision(5, 2);
            modelBuilder.Entity<TechnologyOperation>()
                .Property(op => op.Duration)
                .HasPrecision(5, 2);
            modelBuilder.Entity<TechnologyOperation>()
                .HasIndex(op => new { op.TechnologyId, op.SequenceNumber })
                .IsUnique();
            modelBuilder.Entity<TechnologyOperation>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_TechnologyOperations_PreparationDuration", "\"PreparationDuration\" >= 0");
                    t.HasCheckConstraint(
                        "CK_TechnologyOperations_Duration", "\"Duration\" > 0");
                    t.HasCheckConstraint("CK_TechnologyOperations_SequenceNumber", "\"SequenceNumber\" > 0");
                });
            modelBuilder.Entity<TechnologyOperation>()
                .HasOne(to => to.Operation)
                .WithMany(to => to.TechnologyOperations)
                .HasForeignKey(to => to.OperationId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TechnologyOperation>()
                .HasOne(to => to.Technology)
                .WithMany(to => to.TechnologyOperations)
                .HasForeignKey(to => to.TechnologyId)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion
            #region Technologies
            modelBuilder.Entity<Technology>()
                .HasKey(t => t.Id);
            modelBuilder.Entity<Technology>()
                .Property(t => t.Name)
                .HasMaxLength(150);
            modelBuilder.Entity<Technology>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Technologies_Name",
                        "BTRIM(\"Name\") <> ''");
                });
            modelBuilder.Entity<Technology>()
                .HasIndex(t => t.Name)
                .IsUnique();

            #endregion
            #region ProductTechnologies
            modelBuilder.Entity<ProductTechnology>()
                .HasKey(pt => pt.Id);
            modelBuilder.Entity<ProductTechnology>()
                .HasIndex(pt => new { pt.ProductId, pt.TechnologyId })
                .IsUnique();
            modelBuilder.Entity<ProductTechnology>()
                .HasOne(p => p.Technology)
                .WithMany(t => t.ProductTechnologies)
                .HasForeignKey(p => p.TechnologyId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductTechnology>()
                .HasOne(p => p.Product)
                .WithMany(p => p.ProductTechnologies)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductTechnology>()
                .HasAlternateKey(pt => new { pt.ProductId, pt.TechnologyId });
            #endregion
            #region Products
            modelBuilder.Entity<Product>()
                .HasKey(p => p.Id);
            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .HasMaxLength(150);
            modelBuilder.Entity<Product>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Products_Name",
                        "BTRIM(\"Name\") <> ''");
                });
            modelBuilder.Entity<Product>()
                .HasOne(p => p.ProductType)
                .WithMany(t => t.Products)
                .HasForeignKey(p => p.ProductTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Unit)
                .WithMany(t => t.Products)
                .HasForeignKey(p => p.UnitId)
                .OnDelete(DeleteBehavior.Restrict);
            
            #endregion
            #region ProductComponents
            modelBuilder.Entity<ProductComponent>()
                .HasKey(pc => pc.Id);
            modelBuilder.Entity<ProductComponent>()
                .HasOne(pc => pc.Product)
                .WithMany(pc => pc.Components)
                .HasForeignKey(pc => pc.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductComponent>()
                .HasOne(pc => pc.ChildProduct)
                .WithMany(pc => pc.UsedInProducts)
                .HasForeignKey(pc => pc.ChildProductId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<ProductComponent>()
                .HasIndex(pc => new { pc.ProductId, pc.ChildProductId })
                .IsUnique();

            modelBuilder.Entity<ProductComponent>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_ProductComponents_Quantity",
                        "\"Quantity\" > 0");

                    t.HasCheckConstraint(
                        "CK_ProductComponents_ProductId_ChildProductId",
                        "\"ProductId\" <> \"ChildProductId\"");
                });
            #endregion
            #region TechnologyMaterials
            modelBuilder.Entity<TechnologyMaterial>()
                .HasKey(t => t.Id);
            modelBuilder.Entity<TechnologyMaterial>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_TechnologyMaterials_Quantity",
                        "\"Quantity\" > 0");
                });
            modelBuilder.Entity<TechnologyMaterial>()
                .HasOne(tm => tm.ProductTechnology)
                .WithMany(pt => pt.TechnologyMaterials)
                .HasForeignKey(tm => tm.ProductTechnologyId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TechnologyMaterial>()
                .HasOne(tm => tm.Part)
                .WithMany(p => p.TechnologyMaterials)
                .HasForeignKey(tm => tm.PartId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TechnologyMaterial>()
                .HasIndex(tm => new { tm.ProductTechnologyId, tm.PartId })
                .IsUnique();
            modelBuilder.Entity<TechnologyMaterial>()
                .Property(tm => tm.Quantity)
                .HasPrecision(10, 3);
            #endregion
            #region Parts

            modelBuilder.Entity<Part>()
                .HasKey(p => p.Id);
            modelBuilder.Entity<Part>()
                .HasIndex(p => p.Name)
                .IsUnique();
            modelBuilder.Entity<Part>()
                .Property(p => p.Name)
                .HasMaxLength(150);
            modelBuilder.Entity<Part>()
                .Property(p => p.Material)
                .HasMaxLength(150);
            modelBuilder.Entity<Part>()
                .Property(p => p.Dimensions)
                .HasMaxLength(150);
            modelBuilder.Entity<Part>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Parts_Name",
                        "BTRIM(\"Name\") <> ''");
                });
            modelBuilder.Entity<Part>()
                .HasOne(p => p.PartType)
                .WithMany(t => t.Parts)
                .HasForeignKey(p => p.PartTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Part>()
                .HasOne(p => p.Unit)
                .WithMany(t => t.Parts)
                .HasForeignKey(p => p.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion
            #region OrderDetails

            modelBuilder.Entity<OrderDetail>()
                .HasKey(od => od.Id);
            modelBuilder.Entity<OrderDetail>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_OrderDetail_Quantity",
                        "\"Quantity\" > 0");
                });
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.ProductTechnology)
                .WithMany(pt => pt.OrderDetails)
                .HasForeignKey(od => new { od.ProductTechnologyId, od.ProductId })
                .HasPrincipalKey(pt => new { pt.Id, pt.ProductId })
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
            #region Order
            modelBuilder.Entity<Order>()
                .HasKey(o => o.Id);
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.Name)
                .IsUnique();
            modelBuilder.Entity<Order>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Orders_Name",
                        "BTRIM(\"Name\") <> ''");
                });
            modelBuilder.Entity<Order>()
                .HasOne(o => o.OrderStatus)
                .WithMany(o => o.Orders)
                .HasForeignKey(o => o.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion

            // var utcConverter = new ValueConverter<DateTime, DateTime>(
            //     v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
            //     v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
            // );
            //
            // var nullableUtcConverter = new ValueConverter<DateTime?, DateTime?>(
            //     v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v,
            //     v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v
            // );
            //
            // foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            // {
            //     foreach (var property in entityType.GetProperties())
            //     {
            //         if (property.ClrType == typeof(DateTime))
            //         {
            //             property.SetValueConverter(utcConverter);
            //         }
            //         else if (property.ClrType == typeof(DateTime?))
            //         {
            //             property.SetValueConverter(nullableUtcConverter);
            //         }
            //     }
            // }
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
