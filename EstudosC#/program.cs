using System;

// Definindo a classe principal
class Program
{
    // Método principal (ponto de entrada do programa)
    static void Main()
    {
      
        string nome = "Emanuel";     
        int idade = 25;                
        float altura = 1.76f;          
        double salario = 35800.13;      
        bool isDevPauzudo = true;      
        char sexo = 'M';               


        if (isDevPauzudo)
        {
            Console.WriteLine("Eu sou um dev pauzudo!\n");
        }
        else
        {
            Console.WriteLine("Sou dev, mas não sou pauzudo.");
        }

        Console.WriteLine("--------------");

        // -------------------------
        // Interpolação de strings
        // -------------------------
        Console.WriteLine($"Meu nome é {nome}, tenho {idade} anos de idade.");
        Console.WriteLine($"Meu salário atualmente é de {salario} reais.");
        Console.WriteLine("Vamos concatenar então meu nome " + nome +
                          ", eu tenho de altura o valor de " + altura +
                          " e sou do sexo " + sexo + " (Masculino)");

        int a = 5;
        int b = 13;
        int soma = a + b;
        Console.WriteLine("Soma: " + soma);

        if (a < 8)
        {
            Console.WriteLine($"O número {a} é menor que 8");
        }
		
		//lembrando como funciona arrays
		Console.WriteLine("\nLista de celulares");
		string [] celulares = {"xiomi", "iphone", "samsungo"};
		
		for(int i = 0; i<celulares.Length; i++) {
			
			Console.WriteLine($"celulares {i + 1}: {celulares[i]}");
		}

       
        string cor = "vermelho";

        switch (cor)
        {
            case "vermelho":
                Console.WriteLine("A cor é vermelho");
                break;

            case "azul":
                Console.WriteLine("A cor é azul");
                break;

            case "verde":
                Console.WriteLine("A cor é verde");
                break;

            default:
                Console.WriteLine("Cor não encontrada");
                break;
        }

      
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Número: " + i);
        }
		
		//treinando mais arrays 
		string[] tenis = {"nike", "adidas", "umbro", "element", "dc"};
		Console.WriteLine("\nLista de tenis");
		for(int i=0; i<tenis.Length; i++){
		Console.WriteLine($"Tenis {i+1}: {tenis[i]} ");
		}
		

  
        while (idade <= 30)
        {
            Console.WriteLine("Idade: " + idade);
            idade++;
        }

        // -------------------------
        // Arrays e iteração
        // -------------------------
     string[] frutas = {"maça", "banana" ,"uva", "laranja", "goiaba", "mamao"};
		Console.WriteLine("\n Lista de Frutas meu amigo");
		for(int i=0; i<frutas.Length; i++) {
			
			Console.WriteLine($"Fruta {i+1}: {frutas[i]}");
							  
		}
 
  

        // -------------------------
        // Funções / Métodos
        // -------------------------
        Saudacao(nome); // Chamada da função

        string texto = "Estou aprendendo C# e está muito legal!";
        Console.WriteLine(Mensagem(texto)); // Chamada da função que retorna texto

        // -------------------------
        // Exemplos de operadores lógicos
        // -------------------------
        int idade2 = 18;
        bool podeDirigir = (idade2 >= 18 && isDevPauzudo); // && = E, || = OU

        if (podeDirigir)
        {
            Console.WriteLine("Pode dirigir porque é maior de idade e dev pauzudo!");
        }
        else
        {
            Console.WriteLine("Não pode dirigir.");
        }

        // -------------------------
        // Exemplo de incremento e decremento
        // -------------------------
        int contador = 0;
        contador++; // Soma 1
        Console.WriteLine("Contador incrementado: " + contador);
        contador--; // Subtrai 1
        Console.WriteLine("Contador decrementado: " + contador);

        // -------------------------
        // Fim do programa
        // -------------------------
        Console.WriteLine("\nFim do programa. Obrigado por estudar C#!");
		
			Console.WriteLine("\n Lista de Hardwares");
		string[] hardwares = {"gabinete", "monitor", "mouse", "teclado", "mousepad", "limpador_de_parabrisa", "sua mae"};
		
		for(int i = 0;  i<hardwares.Length; i++){
			Console.WriteLine($"Hardwares {i+1}: {hardwares[i]} ");
		}
    }
	

    // Função que não retorna nada (void)
    static void Saudacao(string nome)
    {
        Console.WriteLine($"\nOlá, {nome}! Seja bem-vindo(a)!\n");
    }

    // Função que retorna uma string
    static string Mensagem(string texto)
    {
        if (texto.Length == 0)
        {
            return "Texto vazio!";
        }
        return "Mensagem recebida: " + texto;
    }
	

}
