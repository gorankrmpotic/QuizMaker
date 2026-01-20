using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;

namespace Repository.Configurations
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasKey(q => q.ID);

            builder.Property(q => q.Text)
                   .IsRequired()
                   .HasMaxLength(1024);

            builder.Property(q => q.Answer)
                   .IsRequired()
                   .HasMaxLength(1024);
        }
    }
}
