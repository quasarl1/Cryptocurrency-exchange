# Notes 
[x] is NOT
[v] is YES



# Changelog

## [0.1.0] - [11/10/2026 - 19/10.2026] 
### Added
- `Email`, `PublicName`, `UserTag` value object with validation 
- `User`, `Account`, `AuthUser`, entities with private setters
- EF core(`Email isunique`) [Infrastructure/Persistence/Configurations/UserConfigurations.cs ]
    -- `DataBase` with `DbSet`(Users,Accounts)

## [0.1.1] -[20/10/2026 - 18/11/2026]
### Added 
- `UserDto`, `AuditsLogs`, `AuthUser` entities
- `OutboxService`, `Register + recordRegister =>[incomplete]`
- UserConfiguration => `IsUnique for tag/email` + connections 

## [0.1.2] - [19/11/2026 - 18/12/2026]
### Added
- `ProccessOutBoxJob`, `Publisher`, ... ~and more~ for JOB
- `Audit` - entity
- `Full Register` + `BeginTransactionAsync` = `full Controller`
- `ConfigurationsDataBase`
- `Docker` not local as was
- `Test for Register`
## [0.1.3] [19/12/2026 - now ]
###
# Было Убрано token из await ContexTransaction.RollbackAsync(token); - [src/Crypto/Application/Features/User/Login/Login.cs] т.к после token после rollback может не выполнится, замена на CancellationToken.None
##  IN FUTURE: 
- `Polly` = [now] => [x]
- `Full Register` = [now] => [V] - `complete`
- `OutboxJob` = [now] => [V] - `complete`
- `Aspire Dashboard` = [now] => [x]

