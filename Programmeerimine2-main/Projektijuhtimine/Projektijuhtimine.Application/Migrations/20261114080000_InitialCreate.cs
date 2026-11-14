using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Projektijuhtimine.Application.Data;
namespace Projektijuhtimine.Application.Migrations;
[DbContext(typeof(ApplicationDbContext))]
[Migration("20261114080000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""CREATE TABLE [Users] ([Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY, [Username] nvarchar(100) NOT NULL, [Email] nvarchar(200) NOT NULL, [Password] nvarchar(200) NOT NULL)""");
        migrationBuilder.Sql("""CREATE TABLE [Projects] ([Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY, [Name] nvarchar(200) NOT NULL, [StartDate] datetime2 NOT NULL, [Deadline] datetime2 NOT NULL, [Budget] decimal(18,2) NOT NULL, [HourlyRate] decimal(18,2) NOT NULL)""");
        migrationBuilder.Sql("""CREATE TABLE [ProjectMembers] ([Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY, [ProjectId] int NOT NULL, [UserId] int NOT NULL, CONSTRAINT [FK_ProjectMembers_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects]([Id]) ON DELETE CASCADE, CONSTRAINT [FK_ProjectMembers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]))""");
        migrationBuilder.Sql("""CREATE TABLE [Tasks] ([Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY, [ProjectId] int NOT NULL, [Title] nvarchar(200) NOT NULL, [StartDate] datetime2 NOT NULL, [EstimatedHours] decimal(18,2) NOT NULL, [FixedPrice] decimal(18,2) NULL, [ResponsibleUserId] int NOT NULL, [Description] nvarchar(max) NOT NULL, [IsCompleted] bit NOT NULL, CONSTRAINT [FK_Tasks_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects]([Id]) ON DELETE CASCADE, CONSTRAINT [FK_Tasks_Users_ResponsibleUserId] FOREIGN KEY ([ResponsibleUserId]) REFERENCES [Users]([Id]))""");
        migrationBuilder.Sql("""CREATE TABLE [WorkLogs] ([Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY, [TaskId] int NOT NULL, [Date] datetime2 NOT NULL, [Hours] decimal(18,2) NOT NULL, [UserId] int NOT NULL, [Description] nvarchar(max) NOT NULL, CONSTRAINT [FK_WorkLogs_Tasks_TaskId] FOREIGN KEY ([TaskId]) REFERENCES [Tasks]([Id]) ON DELETE CASCADE, CONSTRAINT [FK_WorkLogs_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]))""");
        migrationBuilder.Sql("""CREATE TABLE [Attachments] ([Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY, [TaskId] int NOT NULL, [FileName] nvarchar(255) NOT NULL, [FilePath] nvarchar(1000) NOT NULL, [UploadedAt] datetime2 NOT NULL, [UserId] int NOT NULL, CONSTRAINT [FK_Attachments_Tasks_TaskId] FOREIGN KEY ([TaskId]) REFERENCES [Tasks]([Id]) ON DELETE CASCADE, CONSTRAINT [FK_Attachments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]))""");
        migrationBuilder.Sql("""CREATE INDEX [IX_ProjectMembers_ProjectId] ON [ProjectMembers]([ProjectId])""");
        migrationBuilder.Sql("""CREATE INDEX [IX_ProjectMembers_UserId] ON [ProjectMembers]([UserId])""");
        migrationBuilder.Sql("""CREATE INDEX [IX_Tasks_ProjectId] ON [Tasks]([ProjectId])""");
        migrationBuilder.Sql("""CREATE INDEX [IX_Tasks_ResponsibleUserId] ON [Tasks]([ResponsibleUserId])""");
        migrationBuilder.Sql("""CREATE INDEX [IX_WorkLogs_TaskId] ON [WorkLogs]([TaskId])""");
        migrationBuilder.Sql("""CREATE INDEX [IX_WorkLogs_UserId] ON [WorkLogs]([UserId])""");
        migrationBuilder.Sql("""CREATE INDEX [IX_Attachments_TaskId] ON [Attachments]([TaskId])""");
        migrationBuilder.Sql("""CREATE INDEX [IX_Attachments_UserId] ON [Attachments]([UserId])""");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Attachments");
        migrationBuilder.DropTable("WorkLogs");
        migrationBuilder.DropTable("ProjectMembers");
        migrationBuilder.DropTable("Tasks");
        migrationBuilder.DropTable("Projects");
        migrationBuilder.DropTable("Users");
    }
}
