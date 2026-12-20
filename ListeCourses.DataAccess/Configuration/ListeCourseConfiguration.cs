using ListeCourses.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListeCourses.DataAccess.Configuration
{
    public class ListeCourseConfiguration : IEntityTypeConfiguration<ListeCourse>
    {
        public void Configure(EntityTypeBuilder<ListeCourse> builder)
        {
            // Nom de la table
            builder.ToTable("LISTECOURSES", t =>
            {
                t.HasCheckConstraint("CK_LISTECOURSES_QUANTITE_POSITIVE", "[QUANTITE > 0]");
            });

            // Clé primaire
            builder.HasKey(e => e.IdObjet);

            // Identifiant
            builder.Property(e => e.IdObjet)
                .HasColumnName("IDOBJET")
                .ValueGeneratedOnAdd();

            // Libellé
            builder.Property(e => e.Libelle)
                .HasColumnName("LIBELLE")
                .IsRequired()
                .HasMaxLength(50);

            // Quantité
            builder.Property(e => e.Quantite)
                .HasColumnName("QUANTITE")
                .IsRequired();
        }
    }
}
