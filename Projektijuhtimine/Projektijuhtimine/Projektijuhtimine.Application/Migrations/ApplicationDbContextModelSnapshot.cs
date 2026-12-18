using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Projektijuhtimine.Application.Data;
namespace Projektijuhtimine.Application.Migrations;
[DbContext(typeof(ApplicationDbContext))]
public class ApplicationDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11").HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);
        modelBuilder.Entity("Projektijuhtimine.Application.Data.User", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Username").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.Property<string>("Email").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<string>("Password").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<bool>("IsAdmin").HasColumnType("bit");
            b.HasKey("Id");
            b.ToTable("Users");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.Project", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<DateTime>("StartDate").HasColumnType("datetime2");
            b.Property<DateTime>("Deadline").HasColumnType("datetime2");
            b.Property<decimal>("Budget").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            b.Property<decimal>("HourlyRate").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            b.HasKey("Id");
            b.ToTable("Projects");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.ProjectMember", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("ProjectId").HasColumnType("int");
            b.Property<int>("UserId").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("ProjectId");
            b.HasIndex("UserId");
            b.ToTable("ProjectMembers");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.ProjectTask", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("ProjectId").HasColumnType("int");
            b.Property<string>("Title").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<DateTime>("StartDate").HasColumnType("datetime2");
            b.Property<decimal>("EstimatedHours").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            b.Property<decimal?>("FixedPrice").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            b.Property<int>("ResponsibleUserId").HasColumnType("int");
            b.Property<string>("Description").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<bool>("IsCompleted").HasColumnType("bit");
            b.HasKey("Id");
            b.HasIndex("ProjectId");
            b.HasIndex("ResponsibleUserId");
            b.ToTable("Tasks");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.WorkLog", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("TaskId").HasColumnType("int");
            b.Property<DateTime>("Date").HasColumnType("datetime2");
            b.Property<decimal>("Hours").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            b.Property<int>("UserId").HasColumnType("int");
            b.Property<string>("Description").IsRequired().HasColumnType("nvarchar(max)");
            b.HasKey("Id");
            b.HasIndex("TaskId");
            b.HasIndex("UserId");
            b.ToTable("WorkLogs");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.Attachment", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("TaskId").HasColumnType("int");
            b.Property<string>("FileName").IsRequired().HasMaxLength(255).HasColumnType("nvarchar(255)");
            b.Property<string>("FilePath").IsRequired().HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            b.Property<DateTime>("UploadedAt").HasColumnType("datetime2");
            b.Property<int>("UserId").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("TaskId");
            b.HasIndex("UserId");
            b.ToTable("Attachments");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.ProjectMember", b =>
        {
            b.HasOne("Projektijuhtimine.Application.Data.Project", "Project").WithMany("ProjectMembers").HasForeignKey("ProjectId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Project");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.ProjectMember", b =>
        {
            b.HasOne("Projektijuhtimine.Application.Data.User", "User").WithMany("ProjectMembers").HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("User");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.ProjectTask", b =>
        {
            b.HasOne("Projektijuhtimine.Application.Data.Project", "Project").WithMany("Tasks").HasForeignKey("ProjectId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Project");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.ProjectTask", b =>
        {
            b.HasOne("Projektijuhtimine.Application.Data.User", "ResponsibleUser").WithMany().HasForeignKey("ResponsibleUserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("ResponsibleUser");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.WorkLog", b =>
        {
            b.HasOne("Projektijuhtimine.Application.Data.ProjectTask", "Task").WithMany("WorkLogs").HasForeignKey("TaskId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Task");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.WorkLog", b =>
        {
            b.HasOne("Projektijuhtimine.Application.Data.User", "User").WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("User");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.Attachment", b =>
        {
            b.HasOne("Projektijuhtimine.Application.Data.ProjectTask", "Task").WithMany("Attachments").HasForeignKey("TaskId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Task");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.Attachment", b =>
        {
            b.HasOne("Projektijuhtimine.Application.Data.User", "User").WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("User");
        });
        modelBuilder.Entity("Projektijuhtimine.Application.Data.Project", b => b.Navigation("ProjectMembers"));
        modelBuilder.Entity("Projektijuhtimine.Application.Data.User", b => b.Navigation("ProjectMembers"));
        modelBuilder.Entity("Projektijuhtimine.Application.Data.Project", b => b.Navigation("Tasks"));
        modelBuilder.Entity("Projektijuhtimine.Application.Data.ProjectTask", b => b.Navigation("WorkLogs"));
        modelBuilder.Entity("Projektijuhtimine.Application.Data.ProjectTask", b => b.Navigation("Attachments"));
    }
}
