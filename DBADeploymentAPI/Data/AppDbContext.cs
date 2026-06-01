using Microsoft.EntityFrameworkCore;
using DBADeploymentAPI.Models;

namespace DBADeploymentAPI.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Deployment> Deployments { get; set; }

        public DbSet<DeploymentVersion> DeploymentVersions { get; set; }

        public DbSet<DeploymentFile> DeploymentFiles { get; set; }

        public DbSet<DeploymentComment> DeploymentComments { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<DeploymentSharedUser> DeploymentSharedUsers { get; set; }
        public DbSet<DatabaseDto> Databases { get; set; }
        public DbSet<WorkflowAction> WorkflowActions { get; set; }
       public DbSet<VwDeploymentFullDetails> VwDeploymentFullDetails { get; set; }
        public DbSet<VwDeploymentAuditsComments> VwDeploymentAuditsComments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<WorkflowAction>().HasNoKey().ToView("vw_deployment_available_actions");
            modelBuilder.Entity<VwDeploymentFullDetails>().HasNoKey().ToView("vw_deployment_full_details");
            modelBuilder.Entity<User>().ToTable("tb_users");
            modelBuilder.Entity<Team>().ToTable("tb_teams");
            modelBuilder.Entity<DatabaseDto>().HasNoKey().ToView("vw_databases");
            modelBuilder.Entity<VwDeploymentAuditsComments>().HasNoKey().ToView("vw_deployment_audits_comments");
        }
    }
}