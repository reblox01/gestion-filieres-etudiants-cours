using DESKTOP_KYCGNOQA.Models;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_KYCGNOQA.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            if (await db.Filieres.AnyAsync()) return;

            var iir = new Filiere { Code = "IIR", Nom = "Ingenierie Informatique et Reseaux", Description = "Filiere informatique, reseaux et systemes." };
            var data = new Filiere { Code = "DATA", Nom = "Data Science et Intelligence Artificielle", Description = "Filiere donnees, statistiques et IA." };
            var res = new Filiere { Code = "RES", Nom = "Reseaux et Systemes", Description = "Filiere reseaux, systemes et securite." };

            db.Filieres.AddRange(iir, data, res);
            await db.SaveChangesAsync();

            var etudiants = new List<Etudiant>
            {
                new Etudiant { Matricule = "ETU-001", Nom = "Bennis", Prenom = "Sara", Email = "sara.bennis@exemple.ma", DateInscription = new DateTime(2025, 9, 15), Moyenne = 15.50m, FiliereId = iir.Id },
                new Etudiant { Matricule = "ETU-002", Nom = "El Fassi", Prenom = "Yassine", Email = "yassine.elfassi@exemple.ma", DateInscription = new DateTime(2025, 9, 15), Moyenne = 13.75m, FiliereId = iir.Id },
                new Etudiant { Matricule = "ETU-003", Nom = "Chraibi", Prenom = "Lina", Email = "lina.chraibi@exemple.ma", DateInscription = new DateTime(2025, 10, 2), Moyenne = 16.25m, FiliereId = data.Id },
                new Etudiant { Matricule = "ETU-004", Nom = "Tazi", Prenom = "Omar", Email = "omar.tazi@exemple.ma", DateInscription = new DateTime(2025, 10, 2), Moyenne = 12.00m, FiliereId = data.Id },
                new Etudiant { Matricule = "ETU-005", Nom = "Idrissi", Prenom = "Nour", Email = "nour.idrissi@exemple.ma", DateInscription = new DateTime(2026, 1, 12), Moyenne = 14.50m, FiliereId = res.Id },
                new Etudiant { Matricule = "ETU-006", Nom = "Alaoui", Prenom = "Mehdi", Email = "mehdi.alaoui@exemple.ma", DateInscription = new DateTime(2026, 1, 12), Moyenne = 11.25m, FiliereId = res.Id }
            };

            db.Etudiants.AddRange(etudiants);
            await db.SaveChangesAsync();

            var cours = new List<Cours>
            {
                new Cours { Code = "CRS-001", Intitule = "Programmation orientee objet", DateDebut = new DateTime(2026, 2, 2), DateFin = new DateTime(2026, 5, 29), VolumeHoraire = 60, Statut = "En cours", Description = "Bases de la programmation orientee objet en C#.", FiliereId = iir.Id },
                new Cours { Code = "CRS-002", Intitule = "Bases de donnees et SQL", DateDebut = new DateTime(2026, 2, 2), DateFin = new DateTime(2026, 5, 29), VolumeHoraire = 45, Statut = "En cours", Description = "Modelisation relationnelle et langage SQL.", FiliereId = iir.Id },
                new Cours { Code = "CRS-003", Intitule = "Introduction au machine learning", DateDebut = new DateTime(2026, 3, 2), DateFin = new DateTime(2026, 6, 26), VolumeHoraire = 50, Statut = "En cours", Description = "Apprentissage supervise et regression.", FiliereId = data.Id },
                new Cours { Code = "CRS-004", Intitule = "Administration des reseaux", DateDebut = new DateTime(2025, 9, 15), DateFin = new DateTime(2026, 1, 30), VolumeHoraire = 40, Statut = "Termine", Description = "Configuration et administration reseau.", FiliereId = res.Id },
                new Cours { Code = "CRS-005", Intitule = "Securite des systemes", DateDebut = new DateTime(2026, 2, 9), DateFin = null, VolumeHoraire = 35, Statut = "Suspendu", Description = "Principes de securite et durcissement.", FiliereId = res.Id }
            };

            db.Cours.AddRange(cours);
            await db.SaveChangesAsync();
        }
    }
}
