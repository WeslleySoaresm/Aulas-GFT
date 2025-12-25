using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeuAppConsole.models
{
    public class Course
    {
        public string Name { get; set; }
        public List<Man> students { get; set; }

        public decimal ValorMonetario { get; private set; } = 1500.30M; // Valor monetário do curso

        // Método para adicionar aluno
        public void AddStudent(Man aluno)
        {
            students.Add(aluno);
        }

        // Método para obter o número de alunos matriculados
        public int GetNumberOfEnrolledStudents()
        {
            int quantidade = students.Count;
            return quantidade;
        }

        // método remover aluno

        public void RemoveStudent(Man aluno)
        {
            students.Remove(aluno);

        }


        // método listar alunos
        public void ListStudents()
        {   //mostrar nome do curso e os alunos matriculados
            Console.WriteLine($"Alunos matriculados no curso {Name}:");

            for (int Count = 0; Count < students.Count; Count++)
            {
                Console.WriteLine($"Aluno {Count + 1}: {students[Count].NomeCompleto}");
            }

            // Percorrer a lista de alunos e exibir os nomes completos
            // foreach (Man aluno in students)
            // {
            //     Console.WriteLine(aluno.NomeCompleto);
            // }
        }

    }
}