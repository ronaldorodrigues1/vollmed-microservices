using Medicos.ServiceAPI.Domain;
using Microsoft.EntityFrameworkCore;

namespace Medicos.ServiceAPI.Data
{
    public class SeedMedicos
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Medico>().HasData(
                new Medico {Id = 1, Nome = "Dr. João Silva", Email = "jsilva@email.com", Telefone = "(11)12345-6781", Crm = "12345-SP", Especialidade = Especialidade.Cardiologia },
                new Medico {Id = 2, Nome = "Dra. Maria Souza", Email = "msouza@email.com", Telefone = "(11)12345-6782", Crm = "54321-SP", Especialidade = Especialidade.Neurocirurgia },
                new Medico {Id = 3, Nome = "Dr. Pedro Santos", Email = "psantos@email.com", Telefone = "(11)12345-6783", Crm = "98765-SP", Especialidade = Especialidade.CirurgiaGeral },
                new Medico {Id = 4, Nome = "Dra. Ana Lima", Email = "alima@email.com", Telefone = "(11)12345-6784", Crm = "67890-SP", Especialidade = Especialidade.Pediatria },
                new Medico {Id = 5, Nome = "Dr. Marco Alves", Email = "malves@email.com", Telefone = "(11)12345-6785", Crm = "12222-SP", Especialidade = Especialidade.Oncologia },
                new Medico {Id = 6, Nome = "Dra. Larissa Souza", Email = "lsouza@email.com", Telefone = "(11)12345-6786", Crm = "98765-SP", Especialidade = Especialidade.Diagnostico },
                new Medico {Id = 7, Nome = "Dr. Pedro Romano", Email = "promano@email.com", Telefone = "(11)12345-6787", Crm = "77765-SP", Especialidade = Especialidade.Cardiologia },
                new Medico {Id = 8, Nome = "Dra. Ana Maria Clara", Email = "amclara@email.com", Telefone = "(11)12345-6788", Crm = "67999-SP", Especialidade = Especialidade.CirurgiaGeral }
            );
        }
    }
}
