using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Configurations;

public class ChatSessionConfiguration
    : IEntityTypeConfiguration<ChatSession>
{
    public void Configure(EntityTypeBuilder<ChatSession> builder)
    {
        builder.ToTable("ChatSessions");

        builder.HasKey(cs => cs.ChatSessionId);

        builder.Property(cs => cs.StartedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(cs => cs.Status)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("Active");

        builder.Property(cs => cs.Summary)
            .HasMaxLength(4000);

        builder.HasIndex(cs => new
        {
            cs.PatientId,
            cs.StartedAt
        });

        builder.HasOne(cs => cs.Patient)
            .WithMany(p => p.ChatSessions)
            .HasForeignKey(cs => cs.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(cs => cs.Messages)
            .WithOne(m => m.ChatSession)
            .HasForeignKey(m => m.ChatSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}