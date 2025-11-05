using System; // Corrigido o erro
using MySql.Data.MySqlClient; // Necessário para MySqlConnection

namespace conexãoABanco
{
    internal class Program
    {
        // A string de conexão foi mantida
        static string conexaoString = "server=localhost;uid=root;pwd=root;database=escola;";

        static void Main(string[] args)
        {
            // Cria a conexão usando a sintaxe antiga do 'using' para compatibilidade 
            using (MySqlConnection conexao = new MySqlConnection(conexaoString))
            {
                try
                {
                    conexao.Open();
                    Console.WriteLine("Conexão com o banco de dados estabelecida com sucesso!");

                    int opcao = -1;
                    // Menu de opções
                    while (opcao != 0)
                    {
                        Console.WriteLine("\n--- Menu ---");
                        Console.WriteLine("1 - Cadastrar Alunos");
                        Console.WriteLine("2 - Listar Aluno");
                        Console.WriteLine("3 - Buscar Aluno");
                        Console.WriteLine("4 - Atualizar Aluno");
                        Console.WriteLine("5 - Deletar Aluno");
                        Console.WriteLine("6 - Contar Alunos");
                        Console.WriteLine("0 - Sair");
                        Console.Write("Escolha uma opção: ");

                        // Tenta ler a opção e parsear para int. Adicionado tratamento de erro.
                        if (!int.TryParse(Console.ReadLine(), out opcao))
                        {
                            Console.WriteLine("Entrada inválida. Por favor, digite um número.");
                            continue;
                        }

                        // condicionais para cada opção - ERROS DO PONTO E VÍRGULA CORRIGIDOS
                        if (opcao == 1)
                            CadastrarAluno(conexao);

                        else if (opcao == 2)
                            ListarAlunos(conexao);

                        else if (opcao == 3)
                            BuscarAluno(conexao);

                        else if (opcao == 4)
                            AtualizarAluno(conexao);

                        else if (opcao == 5)
                            DeletarAluno(conexao);

                        else if (opcao == 6)
                            ContarAlunos(conexao);

                        else if (opcao == 0)
                            Console.WriteLine("Saindo...");
                        else
                            Console.WriteLine("Opção inválida. Tente novamente.");
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"\n Erro ao conectar ou executar comando SQL: {ex.Message}");
                    Console.WriteLine("Verifique sua string de conexão e se o servidor MySQL está rodando.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n Ocorreu um erro inesperado: {ex.Message}");
                }
            } // A conexão é fechada e descartada automaticamente aqui
        }

        // Método para cadastrar aluno
        static void CadastrarAluno(MySqlConnection conexao)
        {
            Console.WriteLine("\n--- Cadastrar Aluno ---");
            try
            {
                Console.Write("Digite o nome do aluno: ");
                string nome = Console.ReadLine();

                Console.Write("Digite a idade do aluno: ");
                if (!int.TryParse(Console.ReadLine(), out int idade))
                {
                    Console.WriteLine("Idade inválida. Cadastro cancelado.");
                    return;
                }

                Console.Write("Digite seu curso: ");
                string curso = Console.ReadLine();

                string sql = "INSERT INTO alunos (nome, idade, curso) VALUES (@nome, @idade, @curso)";

                // Sintaxe antiga de using
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@idade", idade);
                    comando.Parameters.AddWithValue("@curso", curso);

                    int linhas = comando.ExecuteNonQuery();
                    Console.WriteLine($"\n {linhas} aluno(s) cadastrado(s) com sucesso!");
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"\n Erro ao cadastrar aluno: {ex.Message}");
            }
        }

        // Método para listar alunos
        static void ListarAlunos(MySqlConnection conexao)
        {
            Console.WriteLine("\n Listar Alunos ");
            try
            {
                string sql = "SELECT id, nome, idade, curso FROM alunos";

                // Sintaxe antiga de using
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    // Sintaxe antiga de using
                    using (MySqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (!leitor.HasRows)
                        {
                            Console.WriteLine("Nenhum aluno cadastrado.");
                            return;
                        }

                        Console.WriteLine("----------------------");
                        while (leitor.Read())
                        {
                            int id = leitor.GetInt32("id");
                            string nome = leitor.GetString("nome");
                            int idade = leitor.GetInt32("idade");
                            string curso = leitor.GetString("curso");
                            Console.WriteLine($"ID: {id,-4} | Nome: {nome,-20} | Idade: {idade,-3} | Curso: {curso}");
                        }
                        Console.WriteLine("------------------------------------------");
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"\n❌ Erro ao listar alunos: {ex.Message}");
            }
        }

        // Método para buscar aluno por nome
        static void BuscarAluno(MySqlConnection conexao)
        {
            Console.WriteLine("\n--- Buscar Aluno ---");
            try
            {
                Console.Write("Digite parte do Nome do Aluno: ");
                string parteNome = Console.ReadLine();

                string sql = "SELECT id, nome, idade, curso FROM alunos WHERE nome LIKE @parteNome";

                // Sintaxe antiga de using
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@parteNome", $"%{parteNome}%");

                    // Sintaxe antiga de using
                    using (MySqlDataReader leitor = comando.ExecuteReader())
                    {
                        bool encontrou = false;
                        Console.WriteLine("------------------------------------------");
                        while (leitor.Read())
                        {
                            encontrou = true;
                            int id = leitor.GetInt32("id");
                            string nome = leitor.GetString("nome");
                            int idade = leitor.GetInt32("idade");
                            string curso = leitor.GetString("curso");
                            Console.WriteLine($"ID: {id,-4} | Nome: {nome,-20} | Idade: {idade,-3} | Curso: {curso}");
                        }
                        Console.WriteLine("------------------------------------------");

                        if (!encontrou)
                        {
                            Console.WriteLine("Nenhum aluno encontrado com esse nome.");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"\n Erro ao buscar aluno: {ex.Message}");
            }
        }

        // Método para atualizar aluno
        static void AtualizarAluno(MySqlConnection conexao)
        {
            Console.WriteLine("\n--- Atualizar Aluno ---");
            try
            {
                Console.Write("Digite o ID do aluno que deseja atualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("ID inválido. Atualização cancelada.");
                    return;
                }

                Console.Write("Digite o novo nome do aluno: ");
                string nome = Console.ReadLine();

                Console.Write("Digite a nova idade do aluno: ");
                if (!int.TryParse(Console.ReadLine(), out int idade))
                {
                    Console.WriteLine("Idade inválida. Atualização cancelada.");
                    return;
                }

                Console.Write("Digite o novo curso do aluno: ");
                string curso = Console.ReadLine();

                string sql = "UPDATE alunos SET nome = @nome, idade = @idade, curso = @curso WHERE id = @id";

                // Sintaxe antiga de using
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@idade", idade);
                    comando.Parameters.AddWithValue("@curso", curso);
                    comando.Parameters.AddWithValue("@id", id);

                    int linhas = comando.ExecuteNonQuery();

                    if (linhas > 0)
                    {
                        Console.WriteLine($"\n {linhas} aluno(s) atualizado(s) com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("\n Nenhum aluno encontrado com o ID fornecido ou nenhum dado alterado.");
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"\n Erro ao atualizar aluno: {ex.Message}");
            }
        }

        // Método para deletar aluno
        static void DeletarAluno(MySqlConnection conexao)
        {
            Console.WriteLine("\n--- Deletar Aluno ---");
            try
            {
                Console.Write("Digite o ID do aluno que deseja deletar: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("ID inválido. Deleção cancelada.");
                    return;
                }

                string sql = "DELETE FROM alunos WHERE id = @id";

                // Sintaxe antiga de using
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    int linhas = comando.ExecuteNonQuery();

                    if (linhas > 0)
                    {
                        Console.WriteLine($"\n {linhas} aluno(s) deletado(s) com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("\n Nenhum aluno encontrado com o ID fornecido.");
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"\n Erro ao deletar aluno: {ex.Message}");
            }
        }

        // Método para contar alunos
        static void ContarAlunos(MySqlConnection conexao)
        {
            Console.WriteLine("\n--- Contar Alunos ---");
            try
            {
                string sql = "SELECT COUNT(*) FROM alunos";

                // Sintaxe antiga de using
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    // O ExecuteScalar geralmente retorna um long
                    long totalAlunos = (long)comando.ExecuteScalar();

                    Console.WriteLine($"\n Total de alunos cadastrados: {totalAlunos}");
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"\n Erro ao contar alunos: {ex.Message}");
            }
        }
    }
    // Achei os erros e os corrigi, senti bastante dificuldade na conexão com o MySQL, dadas as condições do meu notebook.
    // Mas no código senti dificuldade na hora de declarar os AddWithValue, eu estava colocando errado os parâmetros. e no string Sql de algumas funções. Ai consultei em meu caderno pra tentar ter uma direção melhor.
}