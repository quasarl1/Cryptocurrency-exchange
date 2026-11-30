# Notes 
[x] is NOT
[v] is YES


# Changelog


## [0.1.0] - [11/5/2026 - 19/11.2026] 
### Added
- `Email`, `PublicName`, `UserTag` value object with validation 
- `User`, `Account`, `AuthUser`, entities with private setters
- EF core(`Email isunique`) [Infrastructure/Persistence/Configurations/UserConfigurations.cs ]
    -- `DataBase` with `DbSet`(Users,Accounts)

## [0.1.1] -[20/5/2026 - 18/5/2026]
### Added 
- `UserDto`, `AuditsLogs`, `AuthUser` entities
- `OutboxService`, `Register + recordRegister =>[incomplete]`
- UserConfiguration => `IsUnique for tag/email` + connections 

## [0.1.2] - [19/5/2026 - now]
### Added
- `ProccessOutBoxJob`, `Publisher`, ... ~and more~ for JOB
- `Audit` - entity
- `Full Register` + `BeginTransactionAsync` = `full Controller`
- `ConfigurationsDataBase`
- `Docker` not local as was
- `Test for Register`

##  IN FUTURE: 
- `Polly` = [now] => [x]
- `Full Register` = [now] => [x] - `complete`
- `OutboxJob` = [now] => [V] - `complete`
- `Aspire Dashboard` = [now] => [x]

