using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SkillSwapMVC.Models;

public partial class SkillSwapDbContext : DbContext
{
    public SkillSwapDbContext()
    {
    }

    public SkillSwapDbContext(DbContextOptions<SkillSwapDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Match> Matches { get; set; }

    public virtual DbSet<Offer> Offers { get; set; }

    public virtual DbSet<Rating> Ratings { get; set; }

    public virtual DbSet<Request> Requests { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-R68LUJKV\\SQLExpress;Initial Catalog=SkillSwapDB;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.MatchId).HasName("PK__Matches__4218C837A1E1CA4E");

            entity.Property(e => e.MatchId).HasColumnName("MatchID");
            entity.Property(e => e.MatchedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OfferId).HasColumnName("OfferID");
            entity.Property(e => e.RequestId).HasColumnName("RequestID");

            entity.HasOne(d => d.Offer).WithMany(p => p.Matches)
                .HasForeignKey(d => d.OfferId)
                .HasConstraintName("FK__Matches__OfferID__44FF419A");

            entity.HasOne(d => d.Request).WithMany(p => p.Matches)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("FK__Matches__Request__45F365D3");
        });

        modelBuilder.Entity<Offer>(entity =>
        {
            entity.HasKey(e => e.OfferId).HasName("PK__Offers__8EBCF0B139D2BF08");

            entity.Property(e => e.OfferId).HasColumnName("OfferID");
            entity.Property(e => e.ExperienceLevel).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SkillId).HasColumnName("SkillID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Skill).WithMany(p => p.Offers)
                .HasForeignKey(d => d.SkillId)
                .HasConstraintName("FK__Offers__SkillID__3D5E1FD2");

            entity.HasOne(d => d.User).WithMany(p => p.Offers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Offers__UserID__3C69FB99");
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.HasKey(e => e.RatingId).HasName("PK__Ratings__FCCDF85CBD443A30");

            entity.Property(e => e.RatingId).HasColumnName("RatingID");
            entity.Property(e => e.Feedback).HasMaxLength(500);
            entity.Property(e => e.MatchId).HasColumnName("MatchID");
            entity.Property(e => e.Rating1).HasColumnName("Rating");

            entity.HasOne(d => d.Match).WithMany(p => p.Ratings)
                .HasForeignKey(d => d.MatchId)
                .HasConstraintName("FK__Ratings__MatchID__49C3F6B7");

            entity.HasOne(d => d.RatedByNavigation).WithMany(p => p.Ratings)
                .HasForeignKey(d => d.RatedBy)
                .HasConstraintName("FK__Ratings__RatedBy__4AB81AF0");
        });

        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__Requests__33A8519A613FAC77");

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.DesiredLevel).HasMaxLength(50);
            entity.Property(e => e.SkillId).HasColumnName("SkillID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Skill).WithMany(p => p.Requests)
                .HasForeignKey(d => d.SkillId)
                .HasConstraintName("FK__Requests__SkillI__4222D4EF");

            entity.HasOne(d => d.User).WithMany(p => p.Requests)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Requests__UserID__412EB0B6");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.SkillId).HasName("PK__Skills__DFA091E77DA533B7");

            entity.Property(e => e.SkillId).HasColumnName("SkillID");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.SkillName).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC13DFEB24");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D1053491AEFA24").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Bio).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.ProfilePicturePath).HasMaxLength(255);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
