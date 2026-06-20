using Microsoft.EntityFrameworkCore;
using PlacementAI.API.Models;

namespace PlacementAI.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Resume> Resumes { get; set; } = null!;
        public DbSet<ATSScan> ATSScans { get; set; } = null!;
        public DbSet<SkillAnalysis> SkillAnalyses { get; set; } = null!;
        public DbSet<InterviewSession> InterviewSessions { get; set; } = null!;
        public DbSet<JobPosting> JobPostings { get; set; } = null!;
        public DbSet<Application> Applications { get; set; } = null!;
        public DbSet<Placement> Placements { get; set; } = null!;
        public DbSet<ChatMessage> ChatMessages { get; set; } = null!;
        public DbSet<RoleRequirement> RoleRequirements { get; set; } = null!;
        public DbSet<CompanyRequirement> CompanyRequirements { get; set; } = null!;
        public DbSet<ResumeTemplate> ResumeTemplates { get; set; } = null!;
        public DbSet<ResumeProfile> ResumeProfiles { get; set; } = null!;
        public DbSet<ResumeSkill> ResumeSkills { get; set; } = null!;
        public DbSet<ResumeProject> ResumeProjects { get; set; } = null!;
        public DbSet<ResumeExperience> ResumeExperiences { get; set; } = null!;
        public DbSet<ResumeCertification> ResumeCertifications { get; set; } = null!;
        public DbSet<ResumeScanHistory> ResumeScanHistories { get; set; } = null!;
        public DbSet<StudentSkillProfile> StudentSkillProfiles { get; set; } = null!;
        public DbSet<StudyMaterial> StudyMaterials { get; set; } = null!;
        public DbSet<VideoPlaylist> VideoPlaylists { get; set; } = null!;
        public DbSet<AICareerInsight> AICareerInsights { get; set; } = null!;
        public DbSet<AIPlacementPrediction> AIPlacementPredictions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Student>().HasOne(s => s.User).WithMany().HasForeignKey(s => s.UserId);
        }
    }
}
