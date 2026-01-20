using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;

namespace Repository.Configurations
{
    public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
    {
        public void Configure(EntityTypeBuilder<Quiz> builder)
        {
            builder.HasKey(q => q.ID);

            builder.Property(q => q.Title)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasMany(q => q.Questions)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                "QuizQuestion",
                r => r.HasOne<Question>().WithMany().HasForeignKey("QuestionID"),
                l => l.HasOne<Quiz>().WithMany().HasForeignKey("QuizID"));

        }
    }
}
