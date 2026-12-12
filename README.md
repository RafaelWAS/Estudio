# ProjetoEstudio — Gerenciamento de Estúdio de Gravação e Ensaio

Aplicação Windows Forms (.NET 10) adaptada do ProjetoCinema. Mantém as mesmas 5 camadas:

| Projeto | Papel |
|---|---|
| `EstudioDomain` | Entidades (Cliente, Banda, EstiloMusical, SalaEstudio, Equipamento, Reserva, ReservaEquipamento) + diagrama de classes (`Diagrama/`) |
| `EstudioRepository` | EF Core + PostgreSQL (`MyDBContext`, `Mapping/`, `BaseRepository`) |
| `EstudioService` | `BaseService` genérico + validações com FluentValidation (`Validators/`) |
| `EstudioApp` | Interface (ReaLTaiizor / Windows Forms), ViewModels e AutoMapper |
| `EstudioTest` | Testes MSTest (domínio, serviço e repositório) |

## Como executar

1. Ter o PostgreSQL rodando e ajustar a string de conexão em `EstudioApp/Config/ConfigDB.txt`
   (padrão: `Host=localhost;Port=5432;Database=EstudioDB;Username=postgres;Password=ifsp`).
2. Abrir `Estudio.slnx` no Visual Studio e definir `EstudioApp` como projeto de inicialização.
3. Executar. O banco e as tabelas são criados automaticamente na primeira execução (`Database.EnsureCreated`).
   O script `EstudioTest/EstudioDB.sql` é opcional (criação manual / documentação).

## Fluxo sugerido de cadastro

`Estilo Musical` → `Cliente` → `Banda` → `Sala de Estúdio` → `Equipamento` → `Reserva`.
