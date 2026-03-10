using System;

namespace ex_robson_sala
{
    internal class Program
    {
        static void Main(string[] args)
        {

            aluno a = new aluno();

            Console.Write("Digite o nome do aluno: ");
            a.nome = Console.ReadLine();



            professor p = new professor();
            Console.Write("Digite o nome do professor: ");
            p.nome = Console.ReadLine();


            disciplina d = new disciplina();

            Console.Write("Digite o nome da disciplina: ");
            d.nome = Console.ReadLine();



            notas n = new notas();
            Console.Write("Digite a nota 1: ");
            n.nota1 = double.Parse(Console.ReadLine());

            Console.Write("Digite a nota 2: ");
            n.nota2 = double.Parse(Console.ReadLine());

            Console.Write("Digite a nota 3: ");
            n.nota3 = double.Parse(Console.ReadLine());


            boletim b = new boletim();
            b.aluno = a;
            b.professor = p;
            b.disciplina = d;
            b.notas = n;

            double media = (n.nota1 + n.nota2 + n.nota3) / 3;

            string situacao;

            if (media >= 7)
            {
                situacao = "Aprovado";
            }
            else
            {
                situacao = "Reprovado";
            }


            Console.WriteLine("\n--- BOLETIM ---");
            Console.WriteLine("Aluno: " + b.aluno.nome);
            Console.WriteLine("Disciplina: " + b.disciplina.nome);
            Console.WriteLine("Professor: " + b.professor.nome);
            Console.WriteLine("Nota 1: " + b.notas.nota1);
            Console.WriteLine("Nota 2: " + b.notas.nota2);
            Console.WriteLine("Nota 3: " + b.notas.nota3);
            Console.WriteLine("Média: " + media);
            Console.WriteLine("Situação: " + situacao);
        }
    }
}