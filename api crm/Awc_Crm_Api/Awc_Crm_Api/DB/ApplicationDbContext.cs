using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Model;
using Awc_Crm_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Awc_Crm_Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<LeadDetail> LeadDetails { get; set; }
        public DbSet<ProductMaster> ProductMasters { get; set; }
        public DbSet<SubProduct> SubProducts { get; set; }
        public DbSet<Industry> Industries { get; set; }
        public DbSet<TechPersonAwc> TechPersons { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<OpportunityStatus> OpportunityStatuses { get; set; }
        public DbSet<LeadSource> LeadSources { get; set; }
        public DbSet<GetLeadResponseDto> LeadDtos { get; set; }
        public DbSet<QualifyLeadBant> QualifyLeadBants { get; set; }
        public DbSet<PendingQualificationResponseDto> PendingQualificationResponses { get; set; }
        public DbSet<LeadStageHistory> LeadStageHistories { get; set; }
        public DbSet<QualifiedOpportunity> QualifiedOpportunities { get; set; }
        public DbSet<QoutationStage> QoutationStages { get; set; }
       // public DbSet<SaveLeadBantRequest> SaveLeadBantRequests { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LeadStageHistory>(entity =>
            {
                entity.ToTable("TBL_LEAD_STAGE_HISTORY");
                entity.HasKey(e => e.HistoryId);
                entity.Property(e => e.HistoryId).HasColumnName("HISTORY_ID").ValueGeneratedOnAdd();
                entity.Property(e => e.LeadId).HasColumnName("LEAD_ID");
                entity.Property(e => e.FromStageId).HasColumnName("FROM_STAGE_ID");
                entity.Property(e => e.ToStageId).HasColumnName("TO_STAGE_ID");
                entity.Property(e => e.Remarks).HasColumnName("REMARKS").HasMaxLength(500);
                entity.Property(e => e.MovedById).HasColumnName("MOVED_BY_ID");
                entity.Property(e => e.MovedAt).HasColumnName("MOVED_AT").HasDefaultValueSql("getdate()");
            });

            modelBuilder.Entity<LeadDetail>(entity =>
            {
                entity.ToTable("TBL_LEADDETAILS");
                entity.HasKey(e => e.LeadId);

                entity.Property(e => e.LeadId)
                    .HasColumnName("LEAD_ID")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.CompanyName)
                    .HasColumnName("COMPANY_NAME")
                    .HasMaxLength(200)
                    .IsRequired(false);

                entity.Property(e => e.ContactPersonName)
                    .HasColumnName("CONTACT_PERSON_NAME")
                    .HasMaxLength(200)
                    .IsRequired(false);

                entity.Property(e => e.LeadSourceEmail)
                    .HasColumnName("LEAD_SOURCE_EMAIL")
                    .HasMaxLength(100)
                    .IsRequired(false);

                entity.Property(e => e.LeadSourceMobileNo)
                    .HasColumnName("LEAD_SOURCE_MOBILE_NO")
                    .HasMaxLength(20)
                    .IsRequired(false);

                entity.Property(e => e.ProjectName)
                    .HasColumnName("PROJECT_NAME")
                    .HasMaxLength(200)
                    .IsRequired(false);

                entity.Property(e => e.TotalOpportunitySizeInr)
                    .HasColumnName("TOTAL_OPPORTUNITY_SIZE_INR")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired(false);

                entity.Property(e => e.ProductTypeId)
                    .HasColumnName("PRODUCT_TYPE_ID")
                    .IsRequired(false);

                entity.Property(e => e.SubProductId)
                    .HasColumnName("SUB_PRODUCT_ID")
                    .IsRequired(false);

                entity.Property(e => e.OpportunityStatusId)
                    .HasColumnName("OPPORTUNITY_STATUS_ID")
                    .IsRequired(false);

                entity.Property(e => e.LeadSourceId)
                    .HasColumnName("LEAD_SOURCE_ID")
                    .IsRequired(false);

                entity.Property(e => e.IndustryId)
                    .HasColumnName("INDUSTRY_ID")
                    .IsRequired(false);

                entity.Property(e => e.TechPersonAwcId)
                    .HasColumnName("TECH_PERSON_AWC_ID")
                    .IsRequired(false);

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .IsRequired(false);

                entity.Property(e => e.CreatedById)
                    .HasColumnName("CREATED_BY_ID")
                    .IsRequired(false);

                entity.Property(e => e.UpdatedById)
                    .HasColumnName("UPDATED_BY_ID")
                    .IsRequired(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("CREATED_AT")
                    .HasColumnType("datetime2")
                    .IsRequired(false);

                entity.Property(e => e.UpdatedAt)
                    .HasColumnName("UPDATED_AT")
                    .HasColumnType("datetime2")
                    .IsRequired(false);

                entity.Property(e => e.IsActive)
                    .HasColumnName("IS_ACTIVE")
                    .HasDefaultValue(true)
                    .IsRequired(false);

                modelBuilder.Entity<ServiceCategory>()
               .ToTable("tbl_ProjectType")
               .HasKey(x => x.Id);

                modelBuilder.Entity<ServiceType>()
               .ToTable("TBL_ServiceType")
               .HasKey(x => x.Id);

                modelBuilder.Entity<TechPersonAwc>()
               .ToTable("TBL_TECHPERSONAWC")
               .HasKey(x => x.TechpId);


                modelBuilder.Entity<LeadSource>().ToTable("TBL_LEADSOURCE");
                modelBuilder.Entity<LeadSource>().HasKey(ls => ls.LS_ID);

                modelBuilder.Entity<GetLeadResponseDto>().HasNoKey();
                modelBuilder.Entity<PendingQualificationResponseDto>().HasNoKey();

                modelBuilder.Entity<QualifyLeadBant>()
                    .ToTable("TBL_QUALIFY_LEAD_BANT")
                    .HasKey(q => q.Id);



                modelBuilder.Entity<DecisionStatusMaster>(entity =>
                {
                    entity.ToTable("Decision_STATUS_MASTER");

                    entity.HasKey(e => e.DStatusId);

                    entity.Property(e => e.DStatusId)
                          .HasColumnName("D_STATUS_ID");

                    entity.Property(e => e.DStatusName)
                          .HasColumnName("D_STATUS_NAME")
                          .HasMaxLength(20);
                });

                modelBuilder.Entity<QualifyLeadBant>(entity =>
                {
                    entity.ToTable("TBL_QUALIFY_LEAD_BANT");

                    entity.HasKey(e => e.Id);

                    entity.Property(e => e.TechStatusId)
                          .HasColumnName("TECH_STATUS_ID");

                   
                    entity.HasOne(e => e.TechStatus)
                          .WithMany(d => d.QualifyLeadBants)
                          .HasForeignKey(e => e.TechStatusId)
                          .HasConstraintName("FK_D_STATUS_ID_Decision_STATUS_MASTER");
                });
            });
        }
    }
}