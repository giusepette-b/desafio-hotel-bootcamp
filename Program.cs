using System;
using System.Collections.Generic;
using System.Text;
using Hotels.Models;

Console.OutputEncoding = Encoding.UTF8;

bool executar = true;

while (executar)
{
    Console.Clear();
    Console.WriteLine("🏨 SISTEMA DE RESERVAS DE HOTEL 🏨");
    Console.WriteLine("===================================");
    Console.WriteLine();

    try
    {
        // ==========================================================
        // CAPTURA DOS DADOS DA SUÍTE
        // ==========================================================
        Console.WriteLine("📋 CADASTRO DA SUÍTE");
        Console.WriteLine("-------------------");
        
        Console.Write("Tipo da suíte (Ex: Premium, Standard, Luxo): ");
        string tipoSuite = Console.ReadLine();
        
        Console.Write("Capacidade da suíte: ");
        int capacidade = int.Parse(Console.ReadLine());
        
        Console.Write("Valor da diária: ");
        decimal valorDiaria = decimal.Parse(Console.ReadLine());
        
        // Cria a suíte
        Suite suite = new Suite(tipoSuite, capacidade, valorDiaria);
        Console.WriteLine($"✅ Suíte {tipoSuite} cadastrada com sucesso!");
        Console.WriteLine();

        // ==========================================================
        // CAPTURA DOS DADOS DOS HÓSPEDES
        // ==========================================================
        Console.WriteLine("👥 CADASTRO DOS HÓSPEDES");
        Console.WriteLine("-----------------------");
        
        List<Pessoa> hospedes = new List<Pessoa>();
        bool adicionarHospedes = true;
        
        while (adicionarHospedes)
        {
            Console.Write("Nome do hóspede (ou 'sair' para finalizar): ");
            string nomeHospede = Console.ReadLine();
            
            if (nomeHospede.ToLower() == "sair")
            {
                if (hospedes.Count == 0)
                {
                    Console.WriteLine("❌ É necessário pelo menos 1 hóspede.");
                    continue;
                }
                adicionarHospedes = false;
                break;
            }
            
            if (!string.IsNullOrWhiteSpace(nomeHospede))
            {
                hospedes.Add(new Pessoa(nome: nomeHospede));
                Console.WriteLine($"✅ Hóspede '{nomeHospede}' adicionado.");
                
                // Verifica se atingiu a capacidade máxima
                if (hospedes.Count >= capacidade)
                {
                    Console.WriteLine($"⚠️  Capacidade máxima ({capacidade}) atingida.");
                    adicionarHospedes = false;
                }
            }
        }
        Console.WriteLine();

        // ==========================================================
        // CAPTURA DOS DIAS RESERVADOS
        // ==========================================================
        Console.WriteLine("📅 PERÍODO DA RESERVA");
        Console.WriteLine("--------------------");
        
        Console.Write("Quantidade de dias reservados: ");
        int diasReservados = int.Parse(Console.ReadLine());
        
        // ==========================================================
        // CRIAÇÃO DA RESERVA
        // ==========================================================
        Reserva reserva = new Reserva(diasReservados);
        reserva.CadastrarSuite(suite);
        reserva.CadastrarHospedes(hospedes);

        // ==========================================================
        // EXIBIÇÃO DOS RESULTADOS
        // ==========================================================
        Console.WriteLine();
        Console.WriteLine("🎯 RESUMO DA RESERVA");
        Console.WriteLine("====================");
        Console.WriteLine($"Suíte: {suite.TipoSuite}");
        Console.WriteLine($"Capacidade: {suite.Capacidade} hóspedes");
        Console.WriteLine($"Valor da diária: R$ {suite.ValorDiaria:F2}");
        Console.WriteLine($"Dias reservados: {reserva.DiasReservados}");
        Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
        
        // Exibe lista de hóspedes
        Console.WriteLine("Lista de hóspedes:");
        foreach (var hospede in hospedes)
        {
            Console.WriteLine($"  - {hospede.Nome}");
        }
        
        Console.WriteLine($"💵 Valor total: R$ {reserva.CalcularValorDiaria():F2}");
        
        // Verifica se tem desconto
        if (diasReservados >= 10)
        {
            decimal valorSemDesconto = suite.ValorDiaria * diasReservados;
            decimal desconto = valorSemDesconto * 0.1m;
            Console.WriteLine($"🎉 Desconto de 10% aplicado: -R$ {desconto:F2}");
        }
        Console.WriteLine();

    }
    catch (FormatException)
    {
        Console.WriteLine();
        Console.WriteLine("❌ Erro: Valor numérico inválido. Digite apenas números.");
        Console.WriteLine("Pressione qualquer tecla para tentar novamente...");
        Console.ReadKey();
        continue;
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine();
        Console.WriteLine($"❌ Erro: {ex.Message}");
        Console.WriteLine("Pressione qualquer tecla para tentar novamente...");
        Console.ReadKey();
        continue;
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"❌ Erro inesperado: {ex.Message}");
        Console.WriteLine("Pressione qualquer tecla para tentar novamente...");
        Console.ReadKey();
        continue;
    }

    // ==========================================================
    // OPÇÃO PARA NOVA RESERVA
    // ==========================================================
    Console.WriteLine("Deseja fazer uma nova reserva? (s/n)");
    var opcao = Console.ReadLine();
    
    if (opcao?.ToLower() != "s")
    {
        executar = false;
        Console.WriteLine("Obrigado por usar o sistema! 👋");
    }
}

Console.WriteLine("Pressione qualquer tecla para sair...");
Console.ReadKey();