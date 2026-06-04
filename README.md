# ⚙️ AutoPartsStore - Sistema de Gestão e E-commerce de Autopeças

O **AutoPartsStore** é um ecossistema completo para gerenciamento de estoque e venda de autopeças. O projeto combina um ecossistema robusto de backend desenvolvido com práticas arquiteturais modernas e uma interface de frontend dinâmica e responsiva para o cliente final e administradores.

O sistema foi concebido com foco em escalabilidade, separação estrita de conceitos e alta testabilidade, simulando um ambiente de produção real utilizando containers para o banco de dados.

---

## 🚀 Funcionalidades Principais

### 🛍️ Visão do Cliente (E-commerce)
* **Vitrine Dinâmica:** Listagem de peças consumida em tempo real da API com suporte a imagens.
* **Busca Inteligente:** Filtragem instantânea na memória (client-side) por Nome, Marca ou Modelo do Veículo.
* **Carrinho de Compras integrado:** Adição, remoção de itens e cálculo automático do total geral.
* **Baixa de Estoque Real-time:** Validação rígida no backend ao finalizar a compra, prevenindo a venda de itens esgotados.

### 🛡️ Visão Administrativa (Painel de Controle)
* **Autenticação de Segurança:** Acesso restrito protegido por tokens criptográficos **JWT (JSON Web Tokens)**.
* **Operações CRUD Completas:** Cadastro, edição, leitura e exclusão de peças de reposição diretamente pela interface gráfica.
* **Controle de Estoque Inteligente:** Alertas visuais para produtos com baixo estoque (menos de 5 unidades).
* **Vinculação de Mídia:** Suporte para inserção de URLs de imagens externas para exibição na vitrine.

---

## 🛠️ Tecnologias e Ferramentas Utilizadas

### Backend (API)
* **Plataforma:** .NET 8 (C#) Web API
* **Mapeamento Objeto-Relacional (ORM):** Entity Framework Core 8
* **Banco de Dados:** PostgreSQL (Npgsql)
* **Segurança:** Autenticação e Autorização baseadas em Bearer JWT
* **Documentação Interactiva:** Swagger (OpenAPI)

### Frontend (Web)
* **Estrutura:** HTML5 Moderno e CSS3
* **Framework Visual:** Bootstrap 5 (Layout responsivo)
* **Ícones:** Bootstrap Icons
* **Lógica e Consumo:** JavaScript Moderno (Vanilla JS) usando a `Fetch API` para comunicação assíncronas (AJAX)

### Infraestrutura, Testes e Qualidade
* **Ambiente de Banco de Dados:** Docker & Docker Compose
* **Framework de Testes:** xUnit
* **Biblioteca de Asserções:** FluentAssertions
* **Padrão Arquitetural:** Clean Architecture (Arquitetura Limpa)

---

## 🏛️ Arquitetura do Sistema (Clean Architecture)

A solução foi dividida em camadas lógicas em conformidade com os princípios da Clean Architecture, garantindo o desacoplamento do código e independência de frameworks externos:

1. **`AutoParts.Domain`**: O coração do sistema. Contém as entidades de negócio (`Peca`, `Categoria`, `Usuario`) e as regras de domínio autônomas com validações estritas (impedindo preços ou estoques negativos).
2. **`AutoParts.Application`**: Contém os serviços de aplicação, lógica de negócios do e-commerce e geração de tokens de segurança.
3. **`AutoParts.Infrastructure`**: Camada de persistência. Contém o `AppDbContext`, configurações do Entity Framework, as migrações (`Migrations`) e o mapeamento com o PostgreSQL.
4. **`AutoParts.API`**: Camada de apresentação/exposição. Controladores REST que interceptam as requisições HTTP e entregam as respostas JSON aos frontends.

---

## 🧪 Estratégia de Testes Automatizados

O projeto conta com uma suíte completa de **Testes de Unidade** na camada de Domínio utilizando as bibliotecas `xUnit` e `FluentAssertions`. Os cenários validados cobrem:
* Bloqueio contra criação de produtos com campos obrigatórios nulos ou vazios.
* Garantia de integridade financeira (rejeição de preços menores ou iguais a zero).
* Blindagem de estoque (rejeição de quantidades de estoque negativas).
* Regras de validação de e-mail e criação de usuários admin.

---

## 📦 Como Executar o Projeto Localmente

### Pré-requisitos
* [.NET 8 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0) instalado.
* [Docker Desktop](https://www.docker.com/products/docker-desktop/) rodando na máquina.
* Extensão de servidor local (como *Live Server* no VS Code) para abrir as telas HTML.

### Passo 1: Subir o Banco de Dados no Docker
Abra o terminal na raiz do projeto (onde fica o arquivo `docker-compose.yml`) e execute:
```bash
docker-compose up -d
``` 
Isso fará o download e iniciará o container isolado do PostgreSQL mapeando a porta local 5432.

### Passo 2: Executar as Migrations e Iniciar o Backend
Navegue até a pasta da API do projeto:

```bash
cd AutoParts.API
```

Rode o comando para atualizar a estrutura do banco de dados (inclusive a coluna de imagens):

```bash
dotnet ef database update --project ../AutoParts.Infrastructure --startup-project .
```

Inicie o servidor da API:
```bash
dotnet run
```

A API estará escutando no endereço local: **`http://localhost:5068**`. Você pode verificar e testar os endpoints acessando a documentação interativa em **`http://localhost:5068/swagger`**.

### Passo 3: Executar as Telas Frontend

1. Abra a pasta do projeto no seu editor de código (VS Code).

2. Localize os arquivos **`index.html`** (Loja pública) e **`admin.html`** (Painel).

3. Use a extensão Live Server (ou clique duas vezes nos arquivos se a API já aceitar conexões diretas) para iniciar as interfaces em seu navegador.

## 🔐 Dados de Acesso Padrão (Seed Admin)

Para acessar o Painel Administrativo (**`admin.html`**), utilize as credenciais padrão pré-configuradas no banco de dados:

*  **E-mail**: **`admin@email.com`** 

*  **Senha:** **`123456`**
