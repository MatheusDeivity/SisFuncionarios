# 💼 SisFuncionarios

Sistema desktop em **C# (.NET Windows Forms)** com **Entity Framework** e **SQL Server**, desenvolvido para o **gerenciamento de profissionais** e **cálculo de horas extras**.

---

## ⚙️ Tecnologias Utilizadas
- .NET 9.0 (Windows Forms)
- Entity Framework Core 9
- SQL Server

---

## 🧩 Funcionalidades
- CRUD completo de profissionais  
- Validação de campos obrigatórios  
- Cálculo de hora extra (5% do salário por hora)  
- Interface simples e funcional  

🧮 **Fórmula:**  
`Total = Salário + (Salário × 0.05 × HorasExtras)`

---

## 🚀 Como Executar o Projeto

### 1️ Pré-requisitos
- Visual Studio 2019 ou 2022  
- SQL Server (Developer ou Express)  
- SQL Server Management Studio (SSMS)

### 2️ Banco de Dados
Execute o script SQL que está em:  
📂 `ScriptBancoDeDados\create_database.sql`

### 3️ Configuração do Projeto
1. Abra o arquivo `SisFuncionarios.sln` no **Visual Studio**  
2. **Restaure os pacotes NuGet**  
   - Clique com o botão direito na **Solução** → **Restaurar Pacotes NuGet**
3. No arquivo **App.config**, atualize a conexão:
   ```xml
   <connectionStrings>
       <add name="DefaultConnection"
            connectionString="Server=SEU_SERVIDOR_SQL;Database=SisFuncionariosDB;Trusted_Connection=True;TrustServerCertificate=True"
            providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
4. Pressione **F5** para executar o projeto

---

## 👨‍💻 Autor
Desenvolvido por **Matheus Gomes**  

